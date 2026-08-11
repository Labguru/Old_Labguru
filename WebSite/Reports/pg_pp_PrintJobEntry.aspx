<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_PrintJobEntry.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_PrintJobEntry" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script type="text/javascript">

        function Print() {
            debugger;
            var dvReport = document.getElementById("dvReport");
            var frame1 = dvReport.getElementsByTagName("iframe")[0];
            if (navigator.appName.indexOf("Internet Explorer") != -1) {
                frame1.name = frame1.id;
                window.frames[frame1.id].focus();
                window.frames[frame1.id].print();
            }
            else {
                var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
                frameDoc.print();
            }
        }

        function OnClientModeChange(editor, args) {
            var mode = editor.get_mode();
            switch (mode) {
                case 1:
                    //alert( "We are in Design mode");
                    //do something
                    break;
                case 2:
                    //alert("We are in HTML mode");
                    break;
                case 4:
                    setTimeout(function () {
                        var tool = editor.getToolByName("Print");
                        tool.setState(0);
                    }, 0);
                    //alert( "We are in Preview mode");
                    //do something
                    break;
            }
        }

    </script>

</head>
<body>
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnrdwinClose" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="JOB CARD" SkinID="ScreenInformation"
                        class="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center"></td>
            </tr>
        </table>

        <table class="PanelTable" border="1">
            <tr style="width: 100%;">
                <td style="width: 43%" align="center">
                    <asp:Button ID="btnPrintBarcode" runat="server" Text="Print Barcode" CssClass="btn_Red" Style="border-radius: 5px; display: none;" OnClick="btnPrintBarcode_Click" />
                    <%--<asp:Button runat="server" ID="btnPrint" Text="Print" OnClientClick="Print();" ForeColor="Red" Font-Bold="true" 
                  BorderColor="Transparent" Style="border-radius: 5px;display: none;" Visible="true" />--%>
                    <asp:Button runat="server" ID="btnPrint" Text="Print Job Card" OnClientClick="Print();" CssClass="btn_Red"
                        Visible="true" />
                    <span style='font-size: 22px;'>&#8595;</span>

                </td>
                <td valign="bottom" style="width: 57%" align="center">
                    <asp:Button runat="server" ID="btnPrint1" Text="View Case Rx" Visible="false" CssClass="btn_Red" Enabled="false" />
                    <img alt="View Case Rx" width="25px" height="25px" src="../Image/Rx.png" />


                    <span style='font-size: 22px;'>&#8595;</span>
                    <a id="aRx" runat="server" href="../Image/RXNotFound.jpg">Download Rx</a>
                </td>

            </tr>
            <tr style="width: 100%;">
                <td valign="top" style="width: 43%">
                    <div id="dvReport" class="PrintArea" style="">
                        <telerik:RadEditor runat="server" OnClientModeChange="OnClientModeChange" ID="txtPrintContents" EditModes="All" Width="480px"
                            Height="1100px" Enabled="true">
                            <Tools>
                                <telerik:EditorToolGroup>
                                    <telerik:EditorTool Name="Print" Enabled="true" ShowIcon="true" ShortCut="P" ShowText="true" />
                                </telerik:EditorToolGroup>

                            </Tools>
                        </telerik:RadEditor>
                    </div>
                </td>

                <%-- <td valign="top" style="width: 57%">
                   

                </td>--%>
                <td valign="top" style="width: 57%">
                    <img alt="Rx" runat="server" visible="false" id="imgRx" style="width: 640px; height: 800px;" src="../Image/Rx.png" />
                    <telerik:RadBinaryImage ID="rbiScanDocument" runat="server" AutoAdjustImageControlSize="false"
                        ImageAlign="Right" ResizeMode="None" Width="100%" EnableViewState="true" />
                    <img id="img" runat="server" alt="" src="../Image/RXNotFound.jpg" width="730" height="710"
                        visible="false" />
                </td>
            </tr>

        </table>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" InitialBehaviors="Maximize"
            Behaviors="None" DestroyOnClose="true" Modal="true" VisibleStatusbar="false"
            Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    </form>
</body>
</html>
