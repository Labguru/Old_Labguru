<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ds_ReportViewer_LinkReport.aspx.cs" Inherits="DentaSoft.pg_ds_ReportViewer_LinkReport" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
      <script language="javaScript" type="text/javascript" src="crystalreportviewers13/js/crviewer/crv.js"></script> 
    <script type="text/javascript">
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }
        
//        function CloseWin() {
//            if (event.keyCode == 27) {
//                var oWindow = GetRadWindow();
//                oWindow.close();
////                alert(oWindow.get_windowManager().getActiveWindow().length);
////                oWindow.get_windowManager().getActiveWindow().Close();
                
//            }
//        }

        function CloseWin() {
            if (event.keyCode == 27) {
                document.getElementById("btnClose").click();
                // var oWindow = GetRadWindow();
                // oWindow.get_windowManager().getActiveWindow().Close();
            }
        }
        function Closeit() {
            var oWindow = GetRadWindow();
            oWindow.get_windowManager().getActiveWindow().Close();
        }

    </script>
</head>
<body onkeydown="CloseWin()">
    <form id="form1" runat="server">
    <table border="0">
         <tr>
                <td align="right" valign="bottom">

                    <asp:Button runat="server" ID="Button1" OnClick="btnClose_Click" Text="X" ForeColor="Red" Font-Bold="true" BorderColor="Transparent" Style="border-radius: 5px" />
                </td>
            </tr>
            <tr>
                <td style="width:100%">
                    <CR:CrystalReportViewer 
                        ID="crViewer" runat="server" 
                        EnableToolTips="false" 
                        ToolbarStyle-BackColor="AliceBlue" ToolbarStyle-BorderColor="AliceBlue" 
                        
                        AutoDataBind="true" HasCrystalLogo="False" 
                        BestFitPage="True" Width="100%" Height="500px"
                        EnableDrillDown="false"
                        DisplayToolbar="True" OnDataBinding="crViewer_DataBinding" />
                </td>
            </tr>
        </table>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
