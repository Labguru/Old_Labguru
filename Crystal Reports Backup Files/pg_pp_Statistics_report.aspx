<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Statistics_report.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_Statistics_report" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function OpenPage(varURL, varTransactionNumber) {
                debugger;
                var oWnd = GetRadWindow().get_windowManager().open(varURL + "?TransactionNumber=" + varTransactionNumber, "RadWindow1");
                ClientShow(oWnd);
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdFinanceReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFinanceReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optCustomRange">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExpandAll">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFinanceReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnExpandAll" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="STATISTICS REPORT" SkinID="ScreenInformation"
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
                <asp:Panel ID="PnlSearchCriteria" runat="server">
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
                                <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="120PX">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TextAlign="Right" TabIndex="1" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDuration" runat="server"
                                    OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true" Width="120PX"
                                    TabIndex="2">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="From" OnCheckedChanged="optCustomRange_CheckedChanged"
                                    TextAlign="Right" TabIndex="3" />
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPages" runat="server" Text="Page"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPages" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    TabIndex="6" DropDownWidth="300px">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkShowMismatchData" runat="server" Text="Show Mismatch Data"
                                    TabIndex="7" />
                            </td>
                            <td align="right">
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="8" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                            </td>
                            <td>
                                <asp:Button ID="btnExpandAll" CssClass="btn_TurGreen"  Text="Expand All" OnClick="btnExpandAll_Click"
                                    runat="server" TabIndex="9" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />
                    <table class="PanelTable_1" border="0">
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
                            <td colspan="8">

                                <telerik:RadGrid ID="grdFinanceReport" runat="server" HeaderStyle-Width="150px" OnPreRender="grdFinanceReport_PreRender"
                                    AllowMultiRowEdit="true" Height="455px" AutoGenerateColumns="false" Width="100%"
                                    OnNeedDataSource="grdFinanceReport_NeedDataSource" TabIndex="-1" GridLines="Both"
                                    SkinID="Pages_Grid_ForExport_AutoColumn" AllowFilteringByColumn="false"
                                    AllowPaging="false" PageSize="12" OnPageIndexChanged="grdFinanceReport_PageIndexChanged" ShowFooter="true"
                                    ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-FileName="FinanceReports" ExportSettings-IgnorePaging="true">
                                    <ExportSettings>
                                        <Excel FileExtension="xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <GroupingSettings CaseSensitive="false"></GroupingSettings>
                                    <MasterTableView TableLayout="Fixed" CommandItemDisplay="Top" Width="100%" GroupLoadMode="Client" ShowGroupFooter="true" HierarchyDefaultExpanded="false" GroupsDefaultExpanded="false">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                                 runat="server" OnClick="gridBtnExcel_Click" />
                                        </CommandItemTemplate>
                                        <GroupByExpressions>
                                            <telerik:GridGroupByExpression>
                                                <SelectFields>
                                                    <telerik:GridGroupByField FieldName="Page" HeaderText="Page" HeaderValueSeparator=" : "
                                                        FormatString="<strong>{0}</strong>" />
                                                </SelectFields>
                                                <GroupByFields>
                                                    <telerik:GridGroupByField FieldName="Page" />
                                                </GroupByFields>
                                            </telerik:GridGroupByExpression>
                                        </GroupByExpressions>
                                        <Columns>

                                            <telerik:GridTemplateColumn UniqueName="TransactionNumber" HeaderStyle-Width="250px" HeaderText="Transaction No."
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                DataType="System.Int32"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnviewJobDetail" runat="server" Text='<%# Eval("TransactionNumber")%>' ToolTip="Click here to Open Transaction"
                                                        OnClick="lnkbtnviewJobDetail_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                                <FooterTemplate />
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridDateTimeColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}"  UniqueName="PostingDate" HeaderText="Transaction Date"
                                                 Visible="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                ReadOnly="true">
                                            </telerik:GridDateTimeColumn>
                                            <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="Organization Unit"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="Entries" UniqueName="Entries" HeaderText="No. of Entry" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                                HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Int32" Aggregate="Count" FooterText=" " FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:.'.00'}" />
                                            <telerik:GridBoundColumn DataField="Debit Amount" UniqueName="Debit Amount" HeaderText="Debit Amount" DataFormatString="{0:n}" Aggregate="Sum" FooterText="Debit Total: " ItemStyle-HorizontalAlign="Right"
                                                FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:.'.00'}"
                                                DataType="System.Decimal" HeaderStyle-Width="80px" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Credit Amount" UniqueName="Credit Amount" DataFormatString="{0:n}" HeaderText="Credit Amount" DataType="System.Decimal" HeaderStyle-VerticalAlign="Top"
                                                FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:.'.00'}"
                                                HeaderStyle-Width="80px" ReadOnly="true" Aggregate="Sum" FooterText="Credit Total: " ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="Difference" UniqueName="Difference" DataFormatString="{0:n}" HeaderText="Balance Amount" DataType="System.Decimal" HeaderStyle-VerticalAlign="Top"
                                                FooterStyle-HorizontalAlign="Right" 
                                                HeaderStyle-Width="80px" ReadOnly="true" Aggregate="Sum" FooterText="Credit Total: " ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="Abbreviation" UniqueName="Abbreviation"
                                                DataType="System.String" HeaderStyle-Width="30px" ReadOnly="true"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="PageID" UniqueName="PageID" HeaderText="PageID"
                                                DataType="System.String" HeaderStyle-Width="30px" ReadOnly="true"
                                                Visible="false" />

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                    <GroupingSettings RetainGroupFootersVisibility="true"></GroupingSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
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
                            Width="45px" CommandName="Clear" TabIndex="15" Visible="true" OnClick="btnClear_Click   " />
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
