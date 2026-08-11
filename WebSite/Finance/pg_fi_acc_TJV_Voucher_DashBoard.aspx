<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_TJV_Voucher_DashBoard.aspx.cs"
    Inherits="DentaSoft.Finance.pg_fi_acc_TJV_Voucher_DashBoard" Theme="DentaSoftSkin"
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
                var oWnd = radopen("../Account/pg_rm_acc_TCustomerCreditNote_HSN.aspx?TransactionNumber=" + varImpression, "RadWindow1");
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
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DASHBOARD" SkinID="ScreenInformation"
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

                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" TabIndex="1"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnit_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblMonth" runat="server" Text="Month"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbMonth" runat="server" TabIndex="4"
                                    HighlightTemplatedItems="true" AutoPostBack="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSelectMonth" runat="server" AutoPostBack="false" Text='<%# Eval("Name")%>' Visible="false" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Month")%>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblYear" runat="server" Text='<%# Eval("Year")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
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
                        Height="500px" SkinID="Pages_Grid_ForExport_AutoColumn" GridLines="Both"
                        TabIndex="-1" HeaderStyle-BorderStyle="Solid" AllowMultiRowEdit="true"
                        AllowSorting="false" AllowCustomPaging="false" PageSize="10"
                        AllowPaging="true" AutoGenerateColumns="false" OnItemDataBound="grdFinanceReport_ItemDataBound"
                        ShowFooter="false" ExportSettings-ExportOnlyData="true"
                        OnNeedDataSource="grdFinanceReport_NeedDataSource"
                        OnPreRender="grdFinanceReport_PreRender" OnItemCreated="grdFinanceReport_ItemCreated"
                        OnPageIndexChanged="grdFinanceReport_PageIndexChanged">
                        <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="DashBoard" IgnorePaging="true">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found." GridLines="Both"
                            GroupLoadMode="Client" ShowGroupFooter="true">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel"  />
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridNumericColumn DataField="NumberingsystemDetailID" UniqueName="NumberingsystemDetailID"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="ExchangeRate" UniqueName="ExchangeRate" Visible="false"
                                    ReadOnly="true" HeaderStyle-Width="80px" DataType="System.Decimal" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="PayableledgerID" UniqueName="PayableledgerID"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="ExpenseledgerID" UniqueName="ExpenseledgerID"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode" ReadOnly="true"
                                    HeaderText="Organization Unit" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="ExpenseledgerCode" UniqueName="ExpenseledgerCode" ReadOnly="true"
                                    HeaderText="Code" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Expenseledger" UniqueName="Expenseledger" ReadOnly="true"
                                    HeaderText="Expense Ledger" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="PayableledgerCode" UniqueName="PayableledgerCode" ReadOnly="true"
                                    HeaderText="Code" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Payableledger" UniqueName="Payableledger" ReadOnly="true"
                                    HeaderText="Payable Ledger" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true" DataFormatString="{0:#####0.00}"
                                    DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="false" ItemStyle-HorizontalAlign="Center" />
                                <telerik:GridBoundColumn DataField="AccrualAmount" UniqueName="AccrualAmount" HeaderText="Accrual Amount" ReadOnly="true" ItemStyle-HorizontalAlign="Center"
                                    DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="false" DataFormatString="{0:#####0.00}" Visible="false" />
                                <telerik:GridBoundColumn DataField="BalanceAmount" UniqueName="BalanceAmount" HeaderText="Balance Amount" ReadOnly="true" Visible="false"
                                    DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="false" DataFormatString="{0:#####0.00}" ItemStyle-HorizontalAlign="Center" />
                                <telerik:GridNumericColumn DataField="ReverseAmount" UniqueName="ReverseAmount" HeaderText="Reverse Amount" 
                                    HeaderStyle-Width="60px" DataType="System.Decimal" DataFormatString="{0:#####0.00}" HeaderStyle-Font-Bold="true" />
                                <telerik:GridDateTimeColumn DataField="ReverseDate" UniqueName="ReverseDate" HeaderStyle-Font-Bold="true"
                                            HeaderText="Reverse Date" HeaderStyle-Width="115px" DataType="System.DateTime"
                                            DataFormatString="{0:dd-MM-yyyy}" />
                                <telerik:GridTemplateColumn UniqueName="Reverse" HeaderStyle-Width="60px" HeaderText="Reverse"
                                    HeaderStyle-Font-Bold="false" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnReverce" runat="server" OnClick="lnkbtnReverce_Click" Text=""
                                            OnClientClick="return confirm('Are you sure you want to Reverse this Record');">
                                            <img src="../Image/NotAccept.png" alt="Verify" too="Click to Reverce Entry" runat="server"
                                                id="dd" />
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridNumericColumn DataField="IsReverse" UniqueName="IsReverse"
                                    HeaderStyle-Width="95px" Visible="false"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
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
