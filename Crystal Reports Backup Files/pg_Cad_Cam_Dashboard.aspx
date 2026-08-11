<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Cad_Cam_Dashboard.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_Cad_Cam_Dashboard" Theme="DentaSoftSkin"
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
            .intro { 
            color:blue;
            }
        </style>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmCadCamDashboard" runat="server" defaultbutton="btnrdwinClose">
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
                <telerik:AjaxSetting AjaxControlID="grdCadCamDashboard">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboardOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboardInProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblgrdCadCamDashboardDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboardOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboardInProcess" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboardOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboardInProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblgrdCadCamDashboardDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDashboardType">
                     <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboardOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCadCamDashboardInProcess" UpdatePanelRenderMode="Inline" />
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
                                <asp:Label ID="lblDashboardType" runat="server" Text="Dashboard Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDashboardType" runat="server" TabIndex="1" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbDashboardType_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="1" Text="Design" Selected="true"/>
                                        <telerik:RadComboBoxItem Value="2" Text="Milling" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" CssClass="Button" Text="Get Detail"
                                    TabIndex="7" OnClick="btnGetDetails_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCadCamDashboard" runat="server">
                    <table class="PanelTable"  border="0">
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
                            <td colspan="8">
                                <asp:Label ID="lblgrdCadCamDashboard" Visible="true" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="Statuswise Cases Count"></asp:Label>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <telerik:RadGrid ID="grdCadCamDashboard" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow" 
                                    OnPreRender="grdCadCamDashboard_PreRender" AllowMultiRowEdit="true" Height="200px" OnItemCommand="grdCadCamDashboard_ItemCommand"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdCadCamDashboard_NeedDataSource" 
                                    OnPageIndexChanged="grdCadCamDashboard_PageIndexChanged" OnItemDataBound="grdCadCamDashboard_ItemDataBound" ShowFooter="true"
                                    TabIndex="0" AutoGenerateColumns="false">
                                    <MasterTableView EditMode="InPlace">
                                        <Columns>
                                             <telerik:GridBoundColumn DataField="hrs" UniqueName="hrs" HeaderText="Product Hours" ReadOnly="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"  FooterStyle-HorizontalAlign="Center" FooterStyle-Font-Bold="true"
                                                DataType="System.Int32" Visible="true" ></telerik:GridBoundColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="TodaysCases" UniqueName="TodaysCases" HeaderText="Today's Cases" 
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Center"   FooterStyle-Font-Bold="true"
                                                DataType="System.String" Visible="true" NavigateUrl="pg_CaseEntry_Dashboard.aspx?Status=0" />

                                            <telerik:GridHyperLinkColumn DataTextField="1000" UniqueName="1000" HeaderText="Open" Display="true" 
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Center"  FooterStyle-Font-Bold="true"
                                                DataType="System.String" Visible="true" NavigateUrl="pg_CaseEntry_Dashboard.aspx?Status=1000">
                                            </telerik:GridHyperLinkColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="1005" UniqueName="1005" HeaderText="In Process" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Center"  FooterStyle-Font-Bold="true"
                                                DataType="System.String" Visible="true" NavigateUrl="pg_CaseEntry_Dashboard.aspx?Status=1005" >
                                            </telerik:GridHyperLinkColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="1006" UniqueName="1006" HeaderText="Completed" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Center"  FooterStyle-Font-Bold="true"
                                                DataType="System.String" Visible="true" NavigateUrl="pg_CaseEntry_Dashboard.aspx?Status=1006">
                                            </telerik:GridHyperLinkColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="1007" UniqueName="1007" HeaderText="Cancelled" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Center"  FooterStyle-Font-Bold="true"
                                                DataType="System.String" Visible="true" NavigateUrl="pg_CaseEntry_Dashboard.aspx?Status=1007">
                                            </telerik:GridHyperLinkColumn>

                                            <telerik:GridHyperLinkColumn DataTextField="Delivered" UniqueName="Delivered" HeaderText="Delivered" Display="true"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Center"  FooterStyle-Font-Bold="true"
                                                DataType="System.String" Visible="false" NavigateUrl="pg_CaseEntry_Dashboard.aspx?Status=1006">
                                            </telerik:GridHyperLinkColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true"  EnablePostBackOnRowClick="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">&nbsp;&nbsp;&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <asp:Label ID="lblgrdCadCamDashboardDetails" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="Ageing Hourwise Cases Count"></asp:Label>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <telerik:RadGrid ID="grdCadCamDashboardOpen" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    AllowMultiRowEdit="true" Height="400px" AllowPaging="false" AllowCustomPaging="false"
                                    OnItemDataBound="grdCadCamDashboardOpen_ItemDataBound" OnPreRender="grdCadCamDashboardOpen_PreRender"
                                    TabIndex="0" AutoGenerateColumns="false" Visible="false">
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
                                                                <asp:Label ID="lblOpenHours" runat="server" Text="Hours" Style="color: white"></asp:Label>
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
                                                                <asp:Label ID="lblOpenHoursVal" runat="server"
                                                                    Text='<%# Eval("HRS", "{0:n}") %>' Width="20px"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center;">                                                               
                                                                <asp:HyperLink runat="server" ID="lblOpenCountVal" Width="20px" Text='<%# Eval("COUNT") %>' NavigateUrl='<%# string.Format("pg_CaseEntry_Dashboard.aspx?Status={0}&Hours={1}","1000", HttpUtility.UrlEncode(Eval("HRS").ToString())) %>' Style="color: blue">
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
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                            <td colspan="4">
                                <telerik:RadGrid ID="grdCadCamDashboardInProcess" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    AllowMultiRowEdit="true" Height="400px" AllowPaging="false" AllowCustomPaging="false"
                                    OnItemDataBound="grdCadCamDashboardInProcess_ItemDataBound" OnPreRender="grdCadCamDashboardInProcess_PreRender"
                                    TabIndex="0" AutoGenerateColumns="false" Visible="false">
                                    <MasterTableView EditMode="InPlace" ShowFooter="true">
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderStyle-Width="80px" DataType="System.Int32" HeaderText="In Process"
                                                UniqueName="InProcess">
                                                <HeaderTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center; font-weight: bold;" colspan="3">
                                                                <asp:Label ID="lblHeaderInProcess" runat="server" Text="In Process" Style="color: white"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblInProcessHours" runat="server" Text="Hours" Style="color: white"></asp:Label>
                                                            </td>
                                                            <td style="width: 70px; text-align: center;">
                                                                <asp:Label ID="lblInProcessCount" runat="server" Text="Count" Style="color: white"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table border="1" style="width: 100%;">
                                                        <tr>
                                                            <td style="text-align: center;">
                                                                <asp:Label ID="lblInProcessHoursVal" runat="server"
                                                                    Text='<%# Eval("HRS", "{0:n}") %>' Width="20px"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center;">
                                                                <asp:HyperLink runat="server" Width="20px" ID="lblInProcessCountVal" Text='<%# Eval("COUNT") %>' NavigateUrl='<%# string.Format("pg_CaseEntry_Dashboard.aspx?Status={0}&Hours={1}","1005", HttpUtility.UrlEncode(Eval("HRS").ToString())) %>' Style="color: blue">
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
                                                                <asp:Label ID="lblInProcessTotalCountVal" runat="server" Text=""></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </FooterTemplate>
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

