<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_General_Help.aspx.cs"
    Inherits="DentaSoft.General.pg_General_Help" %>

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
<body onkeydown="CloseWin()">
    <form id="frmHelp" runat="server">
    <div>
        <table class="PanelTable" border="0" width="100%" style="height: 100%">
            <tr>
                <td align="center">
                    <ASPNetFlashVideo:FlashVideo ID="FlashVideo1" runat="server" Height="390%" Width="100%"
                        AllowFullScreen="true" >
                    </ASPNetFlashVideo:FlashVideo>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
