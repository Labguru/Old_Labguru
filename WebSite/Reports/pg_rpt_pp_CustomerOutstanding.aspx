<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_CustomerOutstanding.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_CustomerOutstanding" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

   <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <%--<script src="../Scripts/GridFunctions.js" type="text/javascript"></script>--%>

    <script type="text/javascript" src="../scripts/KeyDownEvent.js"></script>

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
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpShippingDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShippingDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpCallHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Label1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpCallHistory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpCallHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCallHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCallHistory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCallHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpCallHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCallHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />                        
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER OUTSTANDING" SkinID="ScreenInformation"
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
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtCustomerCode_TextChanged"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerCode_click" Enabled="false" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td align="right">
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="8" OnClick="btnGetDetail_Click"  />
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlInvoiceDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdInvoiceDetail" runat="server" Skin="Simple" AutoGenerateColumns="false"
                                    AlternatingItemStyle-BackColor="WhiteSmoke" GridLines="Both" SkinID="Pages_Grid_Without_Height_Export"
                                    OnPreRender="grdInvoiceDetail_PreRender" AllowMultiRowEdit="true" Height="510px"
                                    OnNeedDataSource="grdInvoiceDetail_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdInvoiceDetail_PageIndexChanged" TabIndex="22" ItemStyle-BorderStyle="Solid"
                                    OnItemDataBound="grdInvoiceDetail_ItemDataBound" HeaderStyle-BorderStyle="Solid"
                                    OnItemCreated="grdInvoiceDetail_ItemCreated"
                                    ShowFooter="true">
                                    <ExportSettings ExportOnlyData="true">
                                        <Excel Format="Html" FileExtension=".xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" Width="100%">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="gridBtnExcel_Click"  />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Code" HeaderText="Code" HeaderStyle-Width="50px"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Italic="true">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnCode" runat="server" Text='<%# Eval("Customer Code")%>'
                                                        OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To View Financial Statement"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="Name" UniqueName="Name" HeaderText="Name" DataType="System.String"
                                                HeaderStyle-Width="200px" ReadOnly="true" HeaderStyle-Font-Italic="true" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="OpeningBalance" UniqueName="OpeningBalance" HeaderText="Opening Balance"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridTemplateColumn UniqueName="InvoiceNo" HeaderText="Statement No." HeaderStyle-Width="120px"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Italic="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInvoiceNo" runat="server" Text='<%# Eval("InvoiceNo")%>'></asp:Label>
                                                    <asp:ImageButton ID="imgInvoice" runat="server" ImageUrl="~/Image/Ship.jpeg" Height="20px"
                                                        ImageAlign="Top" ToolTip="Click to view Statement" OnClick="imgInvoice_Click" />
                                                    <asp:HiddenField ID="hdfCustomerID" runat="server" Value='<%# Eval("CustomerID")%>' />
                                                    <asp:HiddenField ID="hdfCustomerBranchID" runat="server" Value='<%# Eval("CustomerBranchID")%>' />
                                                    <asp:HiddenField ID="hdfCustomerInvoiceID" runat="server" Value='<%# Eval("CustomerInvoiceID")%>' />
                                                    <asp:HiddenField ID="hdfReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                                    <asp:HiddenField ID="hdfInvoiceDate" runat="server" Value='<%# Eval("InvoiceDate")%>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="InvoiceDate" UniqueName="InvoiceDate" HeaderText="Statement Date"
                                                DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:dd-MM-yyyy}" />
                                            <telerik:GridBoundColumn DataField="Base Amount" UniqueName="Base Amount" HeaderText="Base Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="80px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="TCD Amount" UniqueName="TCD Amount" HeaderText="TCD Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="75px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="DisCount Amount" UniqueName="DisCount Amount"
                                                HeaderText="Discount Amount" DataType="System.Decimal" HeaderStyle-Width="75px"
                                                ReadOnly="true" HeaderStyle-Font-Italic="true" HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}"
                                                ItemStyle-HorizontalAlign="Right" Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridTemplateColumn UniqueName="CreditCasesAmount" HeaderText="Credit Cases Amount"
                                                DataField="CreditCasesAmount" FooterStyle-HorizontalAlign="Right" DataType="System.Decimal"
                                                HeaderStyle-Width="90px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCreditCasesAmount" runat="server" Text='<%# Eval("CreditCasesAmount", "{0:n}") %>'></asp:Label>
                                                    <asp:ImageButton ID="imgCreditCasesAmount" runat="server" ImageUrl="~/Image/Ship.jpeg"
                                                        Height="20px" ImageAlign="Top" ToolTip="Click to view Credit Cases" OnClick="imgCreditCasesAmount_Click" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="Late Fee Amount" UniqueName="Late Fee Amount"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" HeaderText="Late Fee Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="75px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridTemplateColumn UniqueName="ConvenienceAmount" HeaderText="Convenience Amount"
                                                FooterStyle-HorizontalAlign="Right" DataType="System.Decimal" HeaderStyle-Width="90px"
                                                HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblConvenienceAmount" runat="server" Text='<%# Eval("ConvenienceAmount", "{0:n}") %>'></asp:Label>
                                                    <asp:ImageButton ID="imgConvenienceAmount" runat="server" ImageUrl="~/Image/Ship.jpeg"
                                                        Height="20px" ImageAlign="Top" ToolTip="Click to view Convenience Amount" OnClick="imgConvenienceAmount_Click" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="InboundShippingAmount" HeaderText="Inbound Shipping Amount"
                                                FooterStyle-HorizontalAlign="Right" HeaderStyle-Width="90px" HeaderStyle-Font-Bold="true"
                                                ItemStyle-HorizontalAlign="Right" DataType="System.Decimal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInboundShippingAmount" runat="server" Text='<%# Eval("InboundShippingAmount", "{0:n}") %>'></asp:Label>
                                                    <asp:ImageButton ID="imgInboundShippingAmount" runat="server" ImageUrl="~/Image/Ship.jpeg"
                                                        Height="20px" ImageAlign="Top" ToolTip="Click to view Inbound Shipping Amount"
                                                        OnClick="imgInboundShippingAmount_Click" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="OutboundShippingAmount" UniqueName="OutboundShippingAmount"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" HeaderText="Outbound Shipping Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="75px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" Visible="true" ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="Shiiping Charges" UniqueName="Shiiping Charges"
                                                Visible="false" DataFormatString="{0:f2}" HeaderText="Shipping Charges" DataType="System.Decimal"
                                                HeaderStyle-Width="90px" ReadOnly="true" HeaderStyle-Font-Italic="true" HeaderStyle-Font-Bold="true"
                                                ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="NetAmount" UniqueName="NetAmount" HeaderText="Net Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="90px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="BalanceAmount" UniqueName="BalanceAmount" HeaderText="Balance Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="90px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="Receipt CR" UniqueName="Receipt CR" HeaderText="Receipt CR"
                                                DataType="System.Decimal" HeaderStyle-Width="90px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="Receipt DR" UniqueName="Receipt DR" HeaderText="Receipt DR"
                                                DataType="System.Decimal" HeaderStyle-Width="90px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="Closing Balance" UniqueName="Closing Balance"
                                                HeaderStyle-Font-Bold="true" HeaderText="Closing Balance" DataType="System.Decimal"
                                                HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true" DataFormatString="{0:f2}"
                                                ItemStyle-HorizontalAlign="Right" Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="UnbilledAmount" UniqueName="UnbilledAmount" HeaderText="Unbilled Amount"
                                                HeaderStyle-Font-Bold="true" DataType="System.Decimal" HeaderStyle-Width="82px"
                                                ReadOnly="true" HeaderStyle-Font-Italic="true" DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right"
                                                Aggregate="Sum" FooterStyle-HorizontalAlign="Right" />
                                            <telerik:GridTemplateColumn UniqueName="CallHistory" HeaderText="Call History" FooterStyle-HorizontalAlign="Right"
                                                HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center"
                                                DataType="System.String">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="imgCallHistory" runat="server" ImageUrl="~/Image/Ship.jpeg"
                                                        Height="20px" ImageAlign="Top" ToolTip="Click to add Call History for Payment"
                                                        OnClick="imgCallHistory_Click" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="LastFollowUpDate" UniqueName="LastFollowUpDate" HeaderText="Last Follow Up Date"
                                                HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="155px" DataFormatString="{0:dd-MM-yyyy}"
                                                DataType="System.String" ReadOnly="true" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" FrozenColumnsCount="2" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                    <telerik:RadComboBox ID="cmbContact" runat="server" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false"
                        HighlightTemplatedItems="true" DropDownWidth="700px" TabIndex="12" Visible="false">
                        <HeaderTemplate>
                            <table>
                                <tr>
                                    <td style="width: 60px; text-align: center;">
                                        <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                    </td>
                                    <td style="width: 100px; text-align: left;">
                                        <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                    </td>
                                    <td style="width: 250px; text-align: left;">
                                        <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <table>
                                <tr>
                                    <td style="width: 60px; text-align: center;">
                                        <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                    </td>
                                    <td style="width: 100px; text-align: left;">
                                        <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                    </td>
                                    <td style="width: 250px; text-align: left;">
                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                        <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                                    </td>
                                </tr>
                            </table>
                        </ItemTemplate>
                    </telerik:RadComboBox>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="12" Visible="false" />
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
        <telerik:RadToolTip ID="tltpShippingDetails" Position="Center" Animation="Resize"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="430px"
            Height="200px" ShowEvent="FromCode" ContentScrolling="Auto">
            <telerik:RadGrid ID="grdShippingDetails" runat="server" AutoGenerateColumns="true"
                TabIndex="-1" AllowMultiRowEdit="true" GridLines="Both" Skin="Simple" ItemStyle-BorderStyle="Solid"
                 OnItemCreated="grdShippingDetails_ItemCreated"
                HeaderStyle-BorderStyle="Solid">
                <ExportSettings>
                    <Excel Format="Html" FileExtension=".xls" />
                    <Pdf PageTitle="Report" Title="Report" />
                </ExportSettings>
                <MasterTableView ShowHeader="true" CommandItemDisplay="None" Width="100%">
                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                            Text="Export to Excel" />
                    </CommandItemTemplate>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpCallHistory" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="750px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text="CONTACT DETAILS OF THE OFFICE : "></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdContactInformation" runat="server" AutoGenerateColumns="false"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <MasterTableView ShowHeader="true">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Charvalue" UniqueName="Charvalue" HeaderText="Description"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" SkinID="lblMessage" Text="PAYMENT CALL HISTORY"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdCallHistory" runat="server" SkinID="Pages_Grid_Without_Height"
                            OnNeedDataSource="grdCallHistory_NeedDataSource" OnPreRender="grdCallHistory_PreRender"
                            OnItemCommand="grdCallHistory_ItemCommand" OnItemDataBound="grdCallHistory_ItemDataBound"
                            OnItemCreated="grdCallHistory_ItemCreated" Height="300px">
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="110%" CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                        TabIndex="-1">
                                    </asp:LinkButton>
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                        ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                        EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                        HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                    </telerik:GridButtonColumn>
                                    <telerik:GridDateTimeColumn DataField="Date" UniqueName="Date#" HeaderText="Date"
                                        DataType="System.DateTime" HeaderStyle-Width="110px" HeaderStyle-Font-Bold="true"
                                        DataFormatString="{0:dd-MM-yyyy}">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridNumericColumn DataField="CallID" UniqueName="CallID" Visible="false"
                                        ReadOnly="true" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="Comments" UniqueName="Comments#" HeaderText="Comments"
                                        DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true"
                                        Visible="true" ItemStyle-Wrap="true" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        Visible="false" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime"
                                        HeaderStyle-Width="100px" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                                <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="1" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" SkinID="lblMessage"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
