<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Cad_Cam_Dashboard_Local.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_Cad_Cam_Dashboard_Local" Theme="DentaSoftSkin"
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
            setInterval(ResetGridPosition_RadSubmitted, 1000);
            setInterval(ResetGridPosition_grdQuery_OpenAndClose, 1000);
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

            function ResetGridPosition_RadSubmitted() {
                debugger;
                var grd = document.getElementById('RadSubmitted');
                var grd1 = $find("<%= RadSubmitted.ClientID%>");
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

            function ResetGridPosition_grdQuery_OpenAndClose() {
                debugger;
                var grd = document.getElementById('grdQuery_OpenAndClose');
                var grd1 = $find("<%= grdQuery_OpenAndClose.ClientID%>");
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
                    </UpdatedControls>
                </telerik:AjaxSetting>



            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DESIGN CENTER LOCAL" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Button ID="RadButton1" runat="server" Text="Reset Grid Position" OnClientClick="ResetGridPosition();" Visible="false" />
        <div class="Control_Holder_Head">

            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdQuery_Open" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_Open_PreRender"
                                    OnNeedDataSource="grdQuery_Open_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_Open_PageIndexChanged"
                                    OnItemDataBound="grdQuery_Open_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="8" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Open" runat="server" SkinID="No_Skin" Font-Size="10"></asp:Label>
                                                    </td>                                                    
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Case Number" UniqueName="Case Number" HeaderText="Case No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="90px" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Download User" UniqueName="Download User" HeaderText="User"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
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
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="8" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Job Entry Pending" runat="server" SkinID="No_Skin" Font-Size="10"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Case Number" UniqueName="Case Number" HeaderText="Case No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="90px" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Download User" UniqueName="Download User" HeaderText="User"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>

                            <td>
                                <telerik:RadGrid ID="grdQuery_Closed" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_Closed_PreRender"
                                    OnNeedDataSource="grdQuery_Closed_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_Closed_PageIndexChanged"
                                    OnItemDataBound="grdQuery_Closed_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="8" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Job Entry Done But FTP Pending" runat="server" SkinID="No_Skin" Font-Size="10"></asp:Label>
                                                    </td>

                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Case Number" UniqueName="Case Number" HeaderText="Case No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="90px" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Download User" UniqueName="Download User" HeaderText="User"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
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
                                <telerik:RadGrid ID="grdQuery_ReOpen" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_ReOpen_PreRender"
                                    OnNeedDataSource="grdQuery_ReOpen_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_ReOpen_PageIndexChanged"
                                    OnItemDataBound="grdQuery_ReOpen_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="8" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Reject and Query" runat="server" SkinID="No_Skin" Font-Size="10"></asp:Label>
                                                    </td>

                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Case Number" UniqueName="Case Number" HeaderText="Case No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="90px" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Download User" UniqueName="Download User" HeaderText="User"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>

                            <td>
                                <telerik:RadGrid ID="RadSubmitted" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="RadSubmitted_PreRender"
                                    OnNeedDataSource="RadSubmitted_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="RadSubmitted_PageIndexChanged"
                                    OnItemDataBound="RadSubmitted_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="8" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Re-Open/Re-Submitted" runat="server" SkinID="No_Skin" Font-Size="10"></asp:Label>
                                                    </td>

                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Case Number" UniqueName="Case Number" HeaderText="Case No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="90px" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Download User" UniqueName="Download User" HeaderText="User"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                                
                            </td>

                            <td>
                                <telerik:RadGrid ID="grdQuery_OpenAndClose" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="false" Height="330px" Width="50px"
                                    OnPreRender="grdQuery_OpenAndClose_PreRender"
                                    OnNeedDataSource="grdQuery_OpenAndClose_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdQuery_OpenAndClose_PageIndexChanged"
                                    OnItemDataBound="grdQuery_OpenAndClose_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" Font-Size="8" Font-Bold="true" Font-Names="Times New Roman">
                                        <CommandItemTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" Text="Approve and FPT upload" runat="server" SkinID="No_Skin" Font-Size="10"></asp:Label>
                                                    </td>

                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Case Number" UniqueName="Case Number" HeaderText="Case No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="90px" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                                DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                            <telerik:GridBoundColumn DataField="Download User" UniqueName="Download User" HeaderText="User"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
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


        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
