<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Dashboard.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_pp_Dashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%--<meta http-equiv="refresh" content="300" />--%>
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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            <%--function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }--%>

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmDashboard" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpToDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpFromDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdLabTechnician">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnFullArchImp">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnHalfArchImp">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnTripleTrayFullArchImp">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnTripleTrayHalfArchImp">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnTotal">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdLabTechnician">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DIE-CUTTING LAB TECH UNITS" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeAdance" runat="server">
                    <table class="PanelTable" border="0">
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
                            <td>
                                <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDepartment" runat="server" SkinID="Pages_Combo" TabIndex="1"
                                    AutoPostBack="false">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtEmployee" runat="server"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtEmployee_TextChanged"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmployee" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnEmployee_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployeeDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            </td>
                            <td align="right">
                                    <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                        ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="5" />
                                </td>

                                <td align="right">
                                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn_TurGreen"
                                        ValidationGroup="btnRefresh" OnClick="btnRefresh_Click" TabIndex="5" />
                                </td>
                             </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblFromDate" runat="server" Text="From Date" Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="3" Visible="false">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Label ID="lblToDate" runat="server" Text="To Date" Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="4" Visible="false">
                                    </telerik:RadDatePicker>
                                </td>
                                
                                <td align="right" valign="middle">
                                <asp:Panel ID="Panel1" runat="server" Style="padding-right: 30px;">
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlCustomerEntry" runat="server" Visible="false">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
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
                            <td colspan="2">
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <telerik:RadGrid ID="grdDashboard" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    EnableViewState="true" AllowMultiRowEdit="true" BorderStyle="Solid" GridLines="None"
                                    MasterTableView-GridLines="Both"
                                    AllowSorting="false" AllowPaging="false" ClientSettings-Scrolling-SaveScrollPosition="false">
                                    <ExportSettings>
                                        <Excel Format="Html" FileExtension=".xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" ShowGroupFooter="true">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                    </MasterTableView>
                                    <MasterTableView CommandItemDisplay="Top">
                                        <Columns>
                                            <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode" Visible="false" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridTemplateColumn UniqueName="FullArch" HeaderText="Full Arch Imp" HeaderStyle-Width="75px"
                                                SortExpression="FullArch" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnFullArchImp" runat="server" Text='<%# Eval("FullArch")%>'
                                                        OnClick="lnkbtnFullArchImp_Click" ForeColor="Blue" ToolTip="Click To View Full Arch Imp"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="HalfArch" HeaderText="Half Arch Imp" HeaderStyle-Width="75px"
                                                SortExpression="HalfArch" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnHalfArchImp" runat="server" Text='<%# Eval("HalfArch")%>'
                                                        OnClick="lnkbtnHalfArchImp_Click" ForeColor="Blue" ToolTip="Click To View Half Arch Imp"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="TTFullArch" HeaderText="Triple Tray Full Arch Imp" HeaderStyle-Width="75px"
                                                SortExpression="TTFullArch" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTripleTrayFullArchImp" runat="server" Text='<%# Eval("TTFullArch")%>'
                                                        OnClick="lnkbtnTripleTrayFullArchImp_Click" ForeColor="Blue" ToolTip="Click To View Tray Full Arch Imp"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="TTHalfArch" HeaderText="Triple Tray Half Arch Imp" HeaderStyle-Width="75px"
                                                SortExpression="TTHalfArch" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTripleTrayHalfArchImp" runat="server" Text='<%# Eval("TTHalfArch")%>'
                                                        OnClick="lnkbtnTripleTrayHalfArchImp_Click" ForeColor="Blue" ToolTip="Click To View Tray Half Arch Imp"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="Total" HeaderText="Total" HeaderStyle-Width="75px"
                                                SortExpression="Total" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTotal" runat="server" Text='<%# Eval("Total")%>'
                                                        OnClick="lnkbtnTotal_Click" ForeColor="Blue" ToolTip="Click To View Total"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridNumericColumn DataField="ProcessID" UniqueName="ProcessID" Visible="false" NumericType="Number" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <%--<Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true" />--%>
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlDetail" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdLabTechnician" runat="server" Visible="true" AllowMultiRowEdit="false"
                            Skin="Simple" AutoGenerateColumns="false" GridLines="Both" OnNeedDataSource="grdLabTechnician_NeedDataSource"
                            OnItemDataBound="grdLabTechnician_ItemDataBound" TabIndex="-1" ItemStyle-BorderStyle="Solid"
                            HeaderStyle-BorderStyle="Solid" ShowFooter="true" Height="530px">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server" Visible="true"
                                        Text="Export to Excel" />
                                    <asp:Button ID="gridBtnWord" CommandName="ExportToWord" CssClass="btn_Red" Text="Export to Word" Visible="false"
                                        runat="server" />
                                    <asp:Button ID="gridBtnPdf" CssClass="btn_Red" Text="Export to PDF" runat="server" Visible="false"
                                        OnClick="btnPdf_Click" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Employee" HeaderStyle-Width="30px" DataType="System.String"
                                        HeaderText="Employee">
                                        <HeaderTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">
                                                        <asp:Label ID="lblHeaderID" runat="server" Text="Employee"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">&nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblCode" runat="server" Text=' <%# Eval("Employee_1") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Process" HeaderStyle-Width="30px" DataType="System.String"
                                        HeaderText="Process">
                                        <HeaderTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">
                                                        <asp:Label ID="lblHeader1ID" runat="server" Text="Process"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">&nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblCode1" runat="server" Text=' <%# Eval("Process") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="100px" DataType="System.String" UniqueName="ATT" Visible="false">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblAttP1" runat="server" Text="Emplyee Attendance"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCMon_1" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCTue_1" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCWed_1" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCThu_1" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCFir_1" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCSat_1" runat="server" Text="Sat" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCSun_1" runat="server" Text="Sun" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttMon_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Six") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttTue_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Five") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttWed_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Four") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttThu_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Three") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttFri_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Two") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttSat_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Two") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <%--<td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttSun_1" runat="server" ForeColor="Red" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("One") %>' ToolTip=' <%# Eval("JobINOUTTime") %>'
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>--%>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataType="System.String" UniqueName="P1">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblP1" runat="server" Text="FULL ARCH"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCMon_1" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCTue_1" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCWed_1" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCThu_1" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCFir_1" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSat_1" runat="server" Text="Sat" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSun_1" runat="server" Text="Sun" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblMon_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblTue_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblWed_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblThu_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblFri_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSat_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSun_1" runat="server" ForeColor="Red" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTMon_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTTue_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTWed_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTThu_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTFir_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSat_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSun_1" runat="server" Text="" Style="color: Red; font-size: 10PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataType="System.String" UniqueName="P2">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblP2" runat="server" Text="HALF ARCH"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCMon_2" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCTue_2" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCWed_2" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCThu_2" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCFir_2" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSat_2" runat="server" Text="Sat" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSun_2" runat="server" Text="Sun" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblMon_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblTue_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblWed_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblThu_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblFri_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSat_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSun_2" runat="server" ForeColor="Red" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTMon_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTTue_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTWed_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTThu_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTFir_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSat_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSun_2" runat="server" Text="" Style="color: Red; font-size: 10PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataType="System.String" UniqueName="P3">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblP3" runat="server" Text="TT FULL ARCH"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCMon_3" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCTue_3" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCWed_3" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCThu_3" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCFir_3" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSat_3" runat="server" Text="Sat" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSun_3" runat="server" Text="Sun" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblMon_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblTue_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblWed_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblThu_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblFri_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSat_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSun_3" runat="server" ForeColor="Red" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTMon_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTTue_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTWed_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTThu_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTFir_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSat_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSun_3" runat="server" Text="" Style="color: Red; font-size: 10PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataType="System.String" UniqueName="P4">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblP4" runat="server" Text="TT HALF ARCH"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCMon_4" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCTue_4" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCWed_4" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCThu_4" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCFir_4" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSat_4" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSun_4" runat="server" Text="Sat" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblMon_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblTue_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblWed_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblThu_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblFri_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSat_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSun_4" runat="server" ForeColor="Red" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTMon_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTTue_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTWed_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTThu_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTFir_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSat_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSun_4" runat="server" Text="" Font-Bold="true" Style="color: Red; font-size: 10PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings />
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </asp:Panel>

        <telerik:RadToolTip ID="tltpQueryDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="400px" Height="230px"
            ShowEvent="FromCode" ContentScrolling="None">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text="" Font-Bold="true"></asp:Label>
                        <asp:Label ID="lblEmp" runat="server" SkinID="lblMessage" Text="" Font-Bold="true"></asp:Label>
                        <asp:Label ID="lblProcess" runat="server" SkinID="lblMessage" Text="" Font-Bold="true"></asp:Label>
                        <asp:Label ID="lblDate" runat="server" SkinID="lblMessage" Text="" Font-Bold="true"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdDetails" runat="server" AutoGenerateColumns="false" Skin="Simple" SkinID="Pages_Grid_ForExport_AutoColumn"
                            TabIndex="-1" AllowMultiRowEdit="true" GridLines="Both" BorderStyle="Solid">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Design Details" IgnorePaging="true">
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="60%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                   <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server" Visible="true"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="JobEntry No."
                                        HeaderStyle-Width="25px" ReadOnly="true" Visible="true"
                                        DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                        HeaderStyle-Width="25px" ReadOnly="true" Visible="false"
                                        DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                        HeaderStyle-Width="30px" ReadOnly="true" Visible="false"
                                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Count"
                                        HeaderStyle-Width="25px" ReadOnly="true" Visible="true"
                                        DataType="System.String" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="54" Visible="false" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>

