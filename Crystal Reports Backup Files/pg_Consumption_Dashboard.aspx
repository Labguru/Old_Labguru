<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Consumption_Dashboard.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_Consumption_Dashboard" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%--<meta http-equiv="refresh" content="150" />--%>
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>
    <script src="../Scripts/Script_New.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnExport") != -1) ||
                    (eventArgs.EventTarget.indexOf("btnExportPDF") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            var Speed = 10;
            var gridCount;
            var setAndClearIntervarl = setInterval(ResetGridPosition, 1000);
            setInterval(resetPage, 2000);

            function GridCount(NoOfGrids) {
                if (NoOfGrids != undefined)
                    gridCount = NoOfGrids;
                else
                    gridCount = undefined
            }

            function ResetGridPosition() {

                if (gridCount != undefined) {

                    var i = 0;
                    if (gridCount > 0) {
                        while (i < gridCount) {

                            var grdViewID = "GridView" + i;

                            var grd1 = $find(grdViewID);
                            var master = grd1.get_masterTableView().get_element().parentNode;
                            master.scrollLeft = 0;
                            if (master.scrollTop + master.offsetHeight >= master.scrollHeight) {
                                master.scrollTop = 0;
                            }
                            else {
                                master.scrollTop = master.scrollTop + Speed;
                            }
                            grd1.updateClientState();

                            i++;
                        }
                        //resetPage();
                    }
                    else {
                        clearInterval(setAndClearIntervarl)
                    }
                }
                else {
                    clearInterval(setAndClearIntervarl)
                }
            }

            var varScrollY = 0;
            var varScrollBy = 50;

            var pageSpeed = 10;
            var varExtraHeight = 0
            function resetPage() {

                var body = document.body,
                    html = document.documentElement;

                if (gridCount > 2)
                    varExtraHeight = (gridCount - 2) * 170

                if (body.scrollTop + body.offsetHeight >= body.scrollHeight + varExtraHeight) {
                    body.scrollTop = 0;
                }
                else {
                    body.scrollTop = body.scrollTop + pageSpeed;
                }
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
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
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
                <telerik:AjaxSetting AjaxControlID="grdQuery_Open">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQuery_Open" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="pnlJobCartInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnExport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CONSUMPTION TREND" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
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
                                <asp:Button ID="btnExport" CommandName="ExportToExcel" CssClass="btn_LightBlue" runat="server"
                                    Text="Export to Excel" OnClick="btnExport_Click" />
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
