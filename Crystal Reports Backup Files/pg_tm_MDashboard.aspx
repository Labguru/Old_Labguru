<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_tm_MDashboard.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_tm_MDashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_UpdateDueDate(varCaseNo) {
                var oWnd = radopen("../Production/pg_pp_TJobInquiry.aspx?JobEntry=" + varCaseNo, "RadWindow1");
                oWnd.Center();
            }

        </script>

        <style type="text/css">
            td.myClass a {
                color: red;
            }
        </style>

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
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOffice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CmbDoctor" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCaseDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCaseDetails" UpdatePanelRenderMode="Inline" />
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
                <asp:Panel ID="pnlCustomer" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_8"></td>
                            <td class="TD1_6"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFromCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnFromCustomerCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imbbtnFromCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdFCustomerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDiscription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    ReadOnly="true" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblOffice" runat="server" Text="Office"></asp:Label>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOffice" runat="server" TabIndex="2" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    OnSelectedIndexChanged="cmbOffice_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="Label2" runat="server" Text="Doctor"></asp:Label>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="CmbDoctor" runat="server" TabIndex="3" MarkFirstMatch="true" AllowCustomText="true"
                                    DropDownWidth="300px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDepartment" runat="server" SkinID="Pages_Combo" TabIndex="4"
                                    AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>



                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>

                            <td colspan="2">
                                <asp:Button ID="btnGetDetails" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="7" OnClick="btnGetDetails_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlTicketDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblgrdInvoiceDetail" Visible="true" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="Statuswise Query Count"></asp:Label>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdInvoiceDetail" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdInvoiceDetail_PreRender" AllowMultiRowEdit="true" Height="100px"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdInvoiceDetail_NeedDataSource"
                                    OnPageIndexChanged="grdInvoiceDetail_PageIndexChanged" OnItemDataBound="grdInvoiceDetail_ItemDataBound"
                                    TabIndex="0" AutoGenerateColumns="false">
                                    <MasterTableView EditMode="InPlace">
                                        <Columns>
                                            <telerik:GridHyperLinkColumn DataTextField="TodaysQuery" UniqueName="TodaysQuery" HeaderText="Today's Query" ItemStyle-BackColor="Blue"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ItemStyle-ForeColor="White"
                                                DataType="System.String" Visible="true" NavigateUrl="pg_tm_TTicketAnalyzer.aspx?Status=0" />

                                            <telerik:GridHyperLinkColumn DataTextField="Open" UniqueName="Open" HeaderText="Open" Display="true" ItemStyle-BackColor="Blue"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="true" ItemStyle-ForeColor="Red" NavigateUrl="pg_tm_TTicketAnalyzer.aspx?Status=1">
                                            </telerik:GridHyperLinkColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="Pending" UniqueName="Pending" HeaderText="Pending" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ItemStyle-BackColor="Blue"
                                                DataType="System.String" Visible="true" ItemStyle-ForeColor="Red" NavigateUrl="pg_tm_TTicketAnalyzer.aspx?Status=2">
                                            </telerik:GridHyperLinkColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="Closed" UniqueName="Closed" HeaderText="Closed" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ItemStyle-BackColor="Blue"
                                                DataType="System.String" Visible="true" ItemStyle-ForeColor="Red" NavigateUrl="pg_tm_TTicketAnalyzer.aspx?Status=3">
                                            </telerik:GridHyperLinkColumn>

                                               <telerik:GridHyperLinkColumn DataTextField="Closed" UniqueName="Closed" HeaderText="Closed" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ItemStyle-BackColor="Blue"
                                                DataType="System.String" Visible="true" ItemStyle-ForeColor="Red" NavigateUrl="pg_tm_TTicketAnalyzer.aspx?Status=3">
                                            </telerik:GridHyperLinkColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="CH" UniqueName="CH" HeaderText="Close and Hold" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ItemStyle-BackColor="Blue"
                                                DataType="System.String" Visible="true" ItemStyle-ForeColor="Red" NavigateUrl="pg_tm_TTicketAnalyzer.aspx?Status=7">
                                            </telerik:GridHyperLinkColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="Resolved" UniqueName="Resolved" HeaderText="Resolved" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ItemStyle-BackColor="Blue"
                                                DataType="System.String" Visible="true" ItemStyle-ForeColor="Red" NavigateUrl="pg_tm_TTicketAnalyzer.aspx?Status=5">
                                            </telerik:GridHyperLinkColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;&nbsp;&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblgrdCaseDetails" Visible="true" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="Daywise Query Count"></asp:Label>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdCaseDetails" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    AllowMultiRowEdit="true" Height="400px" AllowPaging="false" AllowCustomPaging="false"
                                    OnItemDataBound="grdCaseDetails_ItemDataBound"
                                    OnNeedDataSource="grdCaseDetails_NeedDataSource" OnPageIndexChanged="grdCaseDetails_PageIndexChanged"
                                    TabIndex="0" AutoGenerateColumns="false">
                                    <MasterTableView EditMode="InPlace" ShowFooter="true">
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderStyle-Width="80px" DataType="System.Int32" HeaderText="Open"
                                                UniqueName="Open">
                                                <HeaderTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center; font-weight: bold;" colspan="3">
                                                                <asp:Label ID="lblHeaderOpen" runat="server" Text="Open" Style="color: white"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblOpenDays" runat="server" Text="Days" Style="color: white"></asp:Label>
                                                            </td>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblOpenCount" runat="server" Text="Count" Style="color: white"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblOpenDaysVal" runat="server"
                                                                    Text='<%# Eval("Day_1", "{0:n}") %>' Width="20px"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center;">
                                                                <asp:HyperLink runat="server" Width="20px" Text='<%# Eval("Count_1") %>' NavigateUrl='<%# string.Format("pg_tm_TTicketAnalyzer.aspx?Status={0}&Days={1}","1", HttpUtility.UrlEncode(Eval("Day_1").ToString())) %>' Style="color: blue">
                                                                </asp:HyperLink>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="font-weight: bold;" colspan="2">
                                                                <asp:Label ID="lblOpenTotalCount" runat="server" Text="Total Count:"></asp:Label>
                                                            </td>
                                                            <td style="text-align: left; font-weight: bold;">
                                                                <asp:Label ID="lblOpenTotalCountVal" runat="server" Text=""></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </FooterTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderStyle-Width="80px" DataType="System.Int32" HeaderText="Pending"
                                                UniqueName="Pending">
                                                <HeaderTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center; font-weight: bold;" colspan="3">
                                                                <asp:Label ID="lblHeaderPending" runat="server" Text="Pending" Style="color: white"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblPendingDays" runat="server" Text="Days" Style="color: white"></asp:Label>
                                                            </td>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblPendingCount" runat="server" Text="Count" Style="color: white"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblPendingDaysVal" runat="server"
                                                                    Text='<%# Eval("Day_2", "{0:n}") %>' Width="20px"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center;">
                                                                <asp:HyperLink runat="server" Width="20px" Text='<%# Eval("Count_2") %>' NavigateUrl='<%# string.Format("pg_tm_TTicketAnalyzer.aspx?Status={0}&Days={1}","2", HttpUtility.UrlEncode(Eval("Day_2").ToString())) %>' Style="color: blue">
                                                                </asp:HyperLink>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="font-weight: bold;" colspan="2">
                                                                <asp:Label ID="lblPendingTotalCount" runat="server" Text="Total Count:"></asp:Label>
                                                            </td>
                                                            <td style="text-align: left; font-weight: bold;">
                                                                <asp:Label ID="lblPendingTotalCountVal" runat="server" Text=""></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </FooterTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderStyle-Width="80px" DataType="System.Int32" HeaderText="Closed"
                                                UniqueName="Closed" Visible="false">
                                                <HeaderTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center; font-weight: bold;" colspan="3">
                                                                <asp:Label ID="lblHeaderClosed" runat="server" Text="Closed"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: center;" colspan="3">&nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblClosedDays" runat="server" Text="Days"></asp:Label>
                                                            </td>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblClosedCount" runat="server" Text="Count"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblClosedDaysVal" runat="server"
                                                                    Text="0"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblClosedCountVal" runat="server" Text="0"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderStyle-Width="80px" DataType="System.Int32" HeaderText="Reopen"
                                                UniqueName="Reopen" Visible="false">
                                                <HeaderTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center; font-weight: bold;" colspan="3">
                                                                <asp:Label ID="lblHeaderReopen" runat="server" Text="Reopen"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: center;" colspan="3">&nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblReopenDays" runat="server" Text="Days"></asp:Label>
                                                            </td>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblReopenCount" runat="server" Text="Count"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblReopenDaysVal" runat="server"
                                                                    Text="0"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblReopenCountVal" runat="server" Text="0"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderStyle-Width="80px" DataType="System.Int32" HeaderText="Resolved"
                                                UniqueName="Resolved" Visible="false">
                                                <HeaderTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center; font-weight: bold;" colspan="3">
                                                                <asp:Label ID="lblHeaderResolved" runat="server" Text="Resolved"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: center;" colspan="3">&nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblResolvedDays" runat="server" Text="Days"></asp:Label>
                                                            </td>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblResolvedCount" runat="server" Text="Count"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblResolvedDaysVal" runat="server"
                                                                    Text="0"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblResolvedCountVal" runat="server" Text="0"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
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
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="55px" CausesValidation="false" CommandName="Print" TabIndex="11" Visible="false"
                            OnClick="btnPrint_Click" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CausesValidation="false" CommandName="Refresh" TabIndex="11" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="53" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        
<telerik:RadToolTip ID="tltpPageLoadMessage" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
           
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
            <table class="PanelTable" border="0">
               

             
                 <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color:red; font-weight: bold; font-size: 20px">&#9888; Warning!!! &#9888;</span></td>
                            </tr>

                           <%--  <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <span>
                                        <label  id="PageLoadMsg" runat="server"></label>
                                     </span>

                                </td>
                            </tr>--%>

                            <tr style="color:blue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;background-color: gold;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                      This page will not be available from 1st Jan. 2022 please login into new labguru updated version on below URL :
                                        <br />
                                       
                                        <asp:HyperLink id="HyperLiveUrl" 
                                             
                                              Target="_new"
                                              runat="server"
                                            style="color: blue;
                                                font-family: 'Arial, Helvetica, sans-serif';
                                                font-size: 20px;
                                                font-weight: bolder;"/>  

                                     </span></h4>
                                          <h4> <span>
                                       
                                           Your user credentials remain the same.<br />
                                              <br />
                                          If you have any question please contact Labguru Team - 9702844758  <h4><span><span>
                                          </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thanks for your kind support </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                
                
            </table>
        </telerik:RadToolTip>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel">
                    </asp:Label>
                    <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                        SkinID="DentaSoft_vSummary" />
                </a>
            </h3>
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
