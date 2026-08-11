<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobDelivery_Impression.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TJobDelivery_Impression" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }

            function CloseWin() {
                if (event.keyCode == 27) {
                    var oWindow = GetRadWindow();
                    oWindow.Close();
                }
            }
            function SaveAndClose() {
                var oWindow = GetRadWindow();

                oWindow.Close();
            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmJobDeliveryImpressions" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="grdImpressions">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlImpressions" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="grdImpressions" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlImpressions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdImpressions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlImpressions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdImpressions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <asp:Panel ID="pnlImpression" runat="server">
        <telerik:RadGrid ID="grdImpressions" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
            AllowPaging="true" AllowMultiRowEdit="true" OnPreRender="grdImpressions_PreRender"
            OnNeedDataSource="grdImpressions_NeedDataSource" AutoGenerateColumns="false"
            AllowCustomPaging="false" TabIndex="1">
            <MasterTableView TableLayout="Fixed" Width="100%" HeaderStyle-HorizontalAlign="Center"
                HeaderStyle-VerticalAlign="Middle" EditMode="InPlace">
                <Columns>
                    <%--<telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="10px"
                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" DataField="Select">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdImpressions_ToggleRowSelection"
                            AutoPostBack="True" Checked='<%#Eval("Select") %>' />
                    </ItemTemplate>
                    <HeaderTemplate>
                        <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdImpressions_ToggleSelectedState"
                            AutoPostBack="True" />
                    </HeaderTemplate>
                </telerik:GridTemplateColumn>--%>
                    <telerik:GridCheckBoxColumn DataField="Select" UniqueName="Select" HeaderText="Select"
                        DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" Visible="true">
                    </telerik:GridCheckBoxColumn>
                    <telerik:GridBoundColumn DataField="JobDeliveryDetailID" HeaderText="JobDeliveryDetailID"
                        HeaderStyle-Width="100px" UniqueName="JobDeliveryDetailID" Visible="false" />
                    <telerik:GridBoundColumn DataField="ReferenceID" HeaderText="ReferenceID" HeaderStyle-Width="100px"
                        UniqueName="ReferenceID" Visible="false" />
                    <telerik:GridBoundColumn DataField="JobDeliveryID" HeaderText="JobDeliveryID" HeaderStyle-Width="100px"
                        UniqueName="JobDeliveryID" Visible="false" />
                    <telerik:GridBoundColumn DataField="JobEntryID" HeaderText="JobEntryID" HeaderStyle-Width="100px"
                        UniqueName="JobEntryID" Visible="false" />
                    <telerik:GridBoundColumn DataField="JobEntryReferenceID" HeaderText="JobEntryReferenceID"
                        HeaderStyle-Width="100px" UniqueName="JobEntryReferenceID" Visible="false" />
                    <telerik:GridBoundColumn DataField="JobEntryNo" HeaderText="Impression Number" DataType="System.String"
                        HeaderStyle-Width="150px" ReadOnly="true" UniqueName="JobEntryNo" HeaderStyle-Font-Italic="true"
                        ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Left" />
                    <telerik:GridBoundColumn DataField="JobEntryDate" HeaderText="Impression Date" DataType="System.String"
                        HeaderStyle-Width="150px" ReadOnly="true" UniqueName="JobEntryDate" HeaderStyle-Font-Italic="true"
                        ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Left" />
                    <telerik:GridBoundColumn DataField="JobEntryReferenceEntryNo" HeaderText="Reference Entry No."
                        DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" UniqueName="JobEntryReferenceEntryNo"
                        HeaderStyle-Font-Italic="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Left"
                        Visible="false" />
                </Columns>
            </MasterTableView>
            <ClientSettings>
                <Scrolling AllowScroll="true" UseStaticHeaders="true" EnableVirtualScrollPaging="true"
                    SaveScrollPosition="true" />
            </ClientSettings>
        </telerik:RadGrid>
    </asp:Panel>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="SaveAndClose()"
                        CssClass="Operation_Button" Width="55px" CommandName="Save" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                CssClass="SectionHeaderLabel"></asp:Label></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true" DestroyOnClose="true"
        VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
