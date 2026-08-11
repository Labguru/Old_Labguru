<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Help.aspx.cs" Inherits="DentaSoft.pg_Help"
    Theme="MetaCubeSkin" StylesheetTheme="MetaCubeSkin" %>

<%@ Register Assembly="ASPNetVideo.NET3" Namespace="ASPNetVideo" TagPrefix="ASPNetVideo" %>
<%@ Register Assembly="ASPNetFlashVideo.NET3" Namespace="ASPNetFlashVideo" TagPrefix="ASPNetFlashVideo" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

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
    </script>

</head>
<body style="background-color: White" onkeydown="CloseWin()">
    <form id="frmHelp" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false">
        </telerik:RadAjaxManager>
        <table class="PanelTable" border="0" width="100%" style="height: 100%">
            <tr>
                <td align="center">
                    <%--<ASPNetFlashVideo:FlashVideo ID="FlashVideo1" runat="server" Height="300%" Width="90%"
                        AllowFullScreen="true" >
                    </ASPNetFlashVideo:FlashVideo>--%>
                    <ASPNetFlashVideo:FlashVideo ID="FlashVideo1" runat="server" Height="550px" Width="100%"
                        AllowFullScreen="true">
                    </ASPNetFlashVideo:FlashVideo>
                    
                 <audio controls>
  <source src="C:\Applications\LabguruAttachments\VoiceMail\2015\November\TeraMujhse.mp3"  type="mp3">
  Your browser does not support the audio element.
</audio>
                </td>
            </tr>
        </table>
        <table id="Table1" style="table-layout: fixed; width: 100%" border="0" runat="server"
            visible="true">
            <tr>
                <td style="width: 100%" align="center">
                    <telerik:RadTextBox ID="txtHelp" runat="server" Text=""
                        Width="250px" CssClass="Test" EnableEmbeddedSkins="false" ReadOnly="true">
                    </telerik:RadTextBox>
                </td>
            </tr>

        </table>
    </form>
</body>
</html>
