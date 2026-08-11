<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Live_Query_Dashboard.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_Live_Query_Dashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%--<meta http-equiv="refresh" content="150" />--%>
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            var Speed = 10;
            setInterval(ResetGridPosition_Open, 1000);
            setInterval(ResetGridPosition_Pending, 1000);
            setInterval(ResetGridPosition_Closed, 1000);
            setInterval(ResetGridPosition_ReOpen, 1000);

            function ResetGridPosition_Open() {
                debugger;
                var grd = document.getElementById('grdQuery_Open');
                var grd1 = $find("<%= grdQuery_Open.ClientID%>");
                var master = grd1.get_masterTableView().get_element().parentNode;
                master.scrollLeft = 0;
                if (master.scrollTop + master.offsetHeight >= master.scrollHeight) {
                    master.scrollTop = 0;
                }
                else {
                    master.scrollTop = master.scrollTop + Speed;
                }
                grd1.updateClientState();
            }
            function ResetGridPosition_Closed() {
                debugger;
                var grd = document.getElementById('grdQuery_Closed');
                var grd1 = $find("<%= grdQuery_Closed.ClientID%>");
                var master = grd1.get_masterTableView().get_element().parentNode;
                master.scrollLeft = 0;
                if (master.scrollTop + master.offsetHeight >= master.scrollHeight) {
                    master.scrollTop = 0;
                }
                else {
                    master.scrollTop = master.scrollTop + Speed;
                }
                grd1.updateClientState();
            }
            function ResetGridPosition_Pending() {
                debugger;
                var grd = document.getElementById('grdQuery_Pending');
                var grd1 = $find("<%= grdQuery_Pending.ClientID%>");
                var master = grd1.get_masterTableView().get_element().parentNode;
                master.scrollLeft = 0;
                if (master.scrollTop + master.offsetHeight >= master.scrollHeight) {
                    master.scrollTop = 0;
                }
                else {
                    master.scrollTop = master.scrollTop + Speed;
                }
                grd1.updateClientState();
            }
            function ResetGridPosition_ReOpen() {
                debugger;
                var grd = document.getElementById('grdQuery_ReOpen');
                var grd1 = $find("<%= grdQuery_ReOpen.ClientID%>");
                var master = grd1.get_masterTableView().get_element().parentNode;
                master.scrollLeft = 0;
                if (master.scrollTop + master.offsetHeight >= master.scrollHeight) {
                    master.scrollTop = 0;
                }
                else {
                    master.scrollTop = master.scrollTop + Speed;
                }
                grd1.updateClientState();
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
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="RadButton1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Open" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbJobEntryLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Open" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Pending" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Closed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_ReOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_OpenAndClose" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbJobTypeSoftwareSubComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobTypeSoftwareSubComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Open" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Pending" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Closed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_ReOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_OpenAndClose" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Open" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Pending" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Closed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_ReOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_OpenAndClose" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCaseTypeJobEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseTypeJobEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Open" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Pending" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Closed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_ReOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_OpenAndClose" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                   <telerik:AjaxSetting AjaxControlID="cmdUnitsIDs">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmdUnitsIDs" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Open" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Pending" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Closed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_ReOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_OpenAndClose" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnFix">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbJobTypeSoftwareSubComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseTypeJobEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmdUnitsIDs" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>


            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thick">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="LIVE QUERY" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thick">
            <tr>
                <td>&nbsp;&nbsp;&nbsp;</td>
                <td>
                    <asp:Label ID="lblLocation" runat="server" Text="Location" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo_Mid" TabIndex="1"
                        runat="server" OnSelectedIndexChanged="cmbJobEntryLocation_SelectedIndexChanged" AutoPostBack="true">
                    </telerik:RadComboBox>
                </td>
                <td>
                    <asp:Label ID="lblJobType" runat="server" Text="Job type" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmbJobTypeSoftwareSubComponent" SkinID="Pages_Combo_Mid" TabIndex="2"
                        runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbJobTypeSoftwareSubComponent_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
                <td>
                    <asp:Label ID="lblCaseType" runat="server" Text="Case Type" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6"></asp:Label>
                </td>
                <td>

                    <telerik:RadComboBox ID="cmbCaseTypeJobEntry" SkinID="Pages_Combo_Mid" TabIndex="6" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbCaseTypeJobEntry_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Units" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6" Visible="true"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmdUnitsIDs" runat="server" DropDownWidth="200px" Height="190px" SkinID="Pages_Combo"
                        TabIndex="4" HighlightTemplatedItems="true" MarkFirstMatch="true" OnSelectedIndexChanged="cmdUnitsIDs_SelectedIndexChanged" AutoPostBack="true"  Visible="true">
                        <ItemTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chkcmdUnitIDs" runat="server" Text='<%# Eval("Description")%>' />
                                    </td>
                                    <td>
                                        <asp:Label ID="lblcmdUnitIDs" runat="server" Text='<%# Eval("UnitsID")%>' Visible="false"></asp:Label>
                                    </td>

                                </tr>
                            </table>
                        </ItemTemplate>
                    </telerik:RadComboBox>
                </td>
                 <td>
                    <asp:Label ID="Label3" runat="server" Text="Pre-Rx" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmbCaseType" SkinID="Pages_Combo_Mid" TabIndex="3" runat="server" OnSelectedIndexChanged="cmbCaseType_SelectedIndexChanged" AutoPostBack="true"></telerik:RadComboBox>
                    <asp:Button ID="btnFix" runat="server" Text="Fix" class="btn_TurGreen"
                        CommandName="Refresh" OnClick="btnFix_Click" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6" />
                </td>
            </tr>
        </table>
        <asp:Button ID="RadButton1" runat="server" Text="Reset Grid Position" OnClientClick="ResetGridPosition();" Visible="false" />
        <div class="Control_Holder_Head">

            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <table class="PanelTable">

                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdQuery_Open" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_Open_PreRender"
                                    OnNeedDataSource="grdQuery_Open_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_Open_PageIndexChanged"
                                    OnItemDataBound="grdQuery_Open_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="12" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Re-Open" runat="server" SkinID="No_Skin" Font-Size="Large"></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblHigh" Text="High :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblMedium" Text="Medium :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblLow" Text="Low :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblHold" Text="Hold :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Case No"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="62px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="220px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="TotalUnits" UniqueName="TotalUnits" HeaderText="Units"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="40px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Priority" UniqueName="Priority" HeaderText="Priority"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="55px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="JobTypeSoftwareSubComponentID" UniqueName="JobTypeSoftwareSubComponentID" HeaderText="JobTypeSoftwareSubComponentID"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="62px" DataType="System.String" Visible="false" />
                                            
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="false" EnableVirtualScrollPaging="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>

                                </telerik:RadGrid>
                            </td>
                            <td>
                                <telerik:RadGrid ID="grdQuery_Pending" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_Pending_PreRender"
                                    OnNeedDataSource="grdQuery_Pending_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_Pending_PageIndexChanged"
                                    OnItemDataBound="grdQuery_Pending_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="12" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Re-Open" runat="server" SkinID="No_Skin" Font-Size="Large"></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblHigh" Text="High :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblMedium" Text="Medium :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblLow" Text="Low :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblHold" Text="Hold :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Case No"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="70px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="220px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="TotalUnits" UniqueName="TotalUnits" HeaderText="Units"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="40px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="StageAgeing" UniqueName="StageAgeing" HeaderText="Stage Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Over All Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />


                                            <telerik:GridBoundColumn DataField="Priority" UniqueName="Priority" HeaderText="Priority"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="55px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="JobTypeSoftwareSubComponentID" UniqueName="JobTypeSoftwareSubComponentID" HeaderText="JobTypeSoftwareSubComponentID"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="62px" DataType="System.String" Visible="false" />
                                            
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
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdQuery_Closed" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_Closed_PreRender"
                                    OnNeedDataSource="grdQuery_Closed_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_Closed_PageIndexChanged"
                                    OnItemDataBound="grdQuery_Closed_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="12" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Re-Open" runat="server" SkinID="No_Skin" Font-Size="Large"></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblHigh" Text="High :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblMedium" Text="Medium :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblLow" Text="Low :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblHold" Text="Hold :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Case No"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="70px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="220px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="TotalUnits" UniqueName="TotalUnits" HeaderText="Units"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="40px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="StageAgeing" UniqueName="StageAgeing" HeaderText="Stage Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Over All Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />

                                            <telerik:GridBoundColumn DataField="Priority" UniqueName="Priority" HeaderText="Priority"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="55px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="JobTypeSoftwareSubComponentID" UniqueName="JobTypeSoftwareSubComponentID" HeaderText="JobTypeSoftwareSubComponentID"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="62px" DataType="System.String" Visible="false" />
                                            
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                            <td>
                                <telerik:RadGrid ID="grdQuery_ReOpen" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_ReOpen_PreRender"
                                    OnNeedDataSource="grdQuery_ReOpen_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_ReOpen_PageIndexChanged"
                                    OnItemDataBound="grdQuery_ReOpen_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="12" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Re-Open" runat="server" SkinID="No_Skin" Font-Size="Large"></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblHigh" Text="High :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblMedium" Text="Medium :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblLow" Text="Low :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblHold" Text="Hold :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Case No"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="70px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="220px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="TotalUnits" UniqueName="TotalUnits" HeaderText="Units"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="40px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="StageAgeing" UniqueName="StageAgeing" HeaderText="Stage Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Over All Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />

                                            <telerik:GridBoundColumn DataField="Priority" UniqueName="Priority" HeaderText="Priority"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="55px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="JobTypeSoftwareSubComponentID" UniqueName="JobTypeSoftwareSubComponentID" HeaderText="JobTypeSoftwareSubComponentID"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="62px" DataType="System.String" Visible="false" />
                                            
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                        <td>&nbsp;</td>
                        <%-- //  rupesh--%>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdQuery_OpenAndClose" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_OpenAndClose_PreRender"
                                    OnNeedDataSource="grdQuery_OpenAndClose_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_OpenAndClose_PageIndexChanged"
                                    OnItemDataBound="grdQuery_OpenAndClose_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="12" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Close and Hold" runat="server" SkinID="No_Skin" Font-Size="Large"></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblHigh" Text="High :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblMedium" Text="Medium :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblLow" Text="Low :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                        <asp:Label ID="lblHold" Text="Hold :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Case No"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="70px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="220px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="TotalUnits" UniqueName="TotalUnits" HeaderText="Units"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="40px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="StageAgeing" UniqueName="StageAgeing" HeaderText="Stage Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Over All Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="110px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />

                                            <telerik:GridBoundColumn DataField="Priority" UniqueName="Priority" HeaderText="Priority"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="55px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="JobTypeSoftwareSubComponentID" UniqueName="JobTypeSoftwareSubComponentID" HeaderText="JobTypeSoftwareSubComponentID"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="62px" DataType="System.String" Visible="false" />
                                            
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
                                        
                                      This page will not be available from 11th April. 2022 please login into new labguru updated version on below URL :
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
                                          If you have any question please contact Labguru Team - 8087465527  <h4><span><span>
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


        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
