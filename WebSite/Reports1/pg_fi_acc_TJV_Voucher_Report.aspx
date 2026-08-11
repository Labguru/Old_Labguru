<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_TJV_Voucher_Report.aspx.cs"
    Inherits="DentaSoft.Reports1.pg_fi_acc_TJV_Voucher_Report" Theme="DentaSoftSkin"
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
                if (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_HSN_Page(varImpression) {
                debugger;
                var oWnd = radopen("../Finance/pg_fi_acc_TJVProvision.aspx?TransactionNumber=" + varImpression, "RadWindow1");
                oWnd.Center();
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
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="JV PROVISION REPORT" SkinID="ScreenInformation"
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
                            <td class="TD1_4"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_4"></td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblTransactionType" runat="server" Text="Transaction Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmdTransactionType" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    TabIndex="6" DropDownWidth="300px" Filter="Contains" MarkFirstMatch="true">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblGeneralLedgerAccount" runat="server" Text="Ledger Account"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbGeneralLedgerAccount" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    TabIndex="6" DropDownWidth="300px" Filter="Contains" MarkFirstMatch="true">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail" ValidationGroup="SavingValidationGetDetail"
                                    TabIndex="7" OnClick="btnGetDetail_Click" />
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>

        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <telerik:RadGrid ID="grdFinanceReport" runat="server" Width="100%"
                        Height="500px" SkinID="Pages_Grid_Without_Height_Export" GridLines="Both"
                        TabIndex="-1" HeaderStyle-BorderStyle="Solid" AllowMultiRowEdit="true"
                        AllowSorting="false" AllowCustomPaging="false" PageSize="15"
                        AllowPaging="true" AutoGenerateColumns="false"
                        ShowFooter="false" ExportSettings-ExportOnlyData="true"
                        OnNeedDataSource="grdFinanceReport_NeedDataSource" OnItemCreated="grdFinanceReport_ItemCreated"
                        OnPreRender="grdFinanceReport_PreRender"
                        OnPageIndexChanged="grdFinanceReport_PageIndexChanged">
                        <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="JV Provision Report" IgnorePaging="true">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found." GridLines="Both"
                            GroupLoadMode="Client" ShowGroupFooter="true">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel" OnClick="btnExport_Click" />
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit" ReadOnly="true"
                                    HeaderText="Organization Unit" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridBoundColumn DataField="TransactionType" UniqueName="TransactionType" ReadOnly="true"
                                    HeaderText="Transaction Type" HeaderStyle-Width="230px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridTemplateColumn UniqueName="JournalVoucherNo" DataField="JournalVoucherNo" HeaderStyle-Width="100px" HeaderText="Note Number"
                                    HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnJournalVoucherNo" runat="server" Text='<%# Eval("JournalVoucherNo")%>'
                                            OnClick="lnkbtnTransactionNumber_Click" ForeColor="Blue"></asp:LinkButton>
                                        <asp:HiddenField ID="JournalVoucherNo" runat="server" Value='<%# Eval("JournalVoucherNo")%>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn DataField="JournalVoucherDate" UniqueName="JournalVoucherDate" ReadOnly="true"
                                    HeaderText="JV Date" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" DataFormatString="{0:dd-MM-yyyy}" />
                                <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount" ReadOnly="true"
                                    HeaderText="General Ledger Account" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true" ItemStyle-HorizontalAlign="Center"
                                    DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="false" DataFormatString="{0:#####0.00}" Visible="true" />
                                <telerik:GridBoundColumn DataField="Dr/Cr" UniqueName="Dr/Cr" HeaderText="Dr/Cr" HeaderStyle-Width="80px" DataType="System.DateTime"
                                    DataFormatString="{0:dd-MM-yyyy}" ReadOnly="true" />

                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true">
                                </telerik:GridBoundColumn>

                            </Columns>
                        </MasterTableView>

                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="false" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0" style="display: none;">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Print" TabIndex="11"
                            Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="15" OnClick="btnClear_Click   " />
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
