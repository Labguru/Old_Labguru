<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ds_ReportViewer_Print.aspx.cs" Inherits="DentaSoft.pg_ds_ReportViewer_Print" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>


    <script language="javaScript" type="text/javascript" src="crystalreportviewers13/js/crviewer/crv.js"></script> 
     <script src="Scripts/jquery.min.js" type="text/javascript"></script>
    <script src="Scripts/jquery.dynDateTime.min.js" type="text/javascript"></script>


    <%-- <script src="Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="Scripts/KeyDownEvent.js" type="text/javascript"></script>--%>
    <script type="text/javascript">
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }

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
        function Open_Report_Viewer_LinkReport(SoftwareSubComponentID) {
            var oWnd = GetRadWindow().get_windowManager().open("pg_ds_ReportViewer_LinkReport.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinLinkReport_Viewer");
            //ClientShow(oWnd);
            oWnd.maximize(true);
            //sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.None);
            oWnd.set_visibleStatusbar(false);
            oWnd.set_visibleTitlebar(false);
        }

        function Print() {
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
                //browser.actions().
                //sendKeys(protractor.Key.ESCAPE).
                perform();
              //print1();
            }
        }
        function print1() {
            if (document.all) {
                WebBrowser1.ExecWB(6, 6) //use 6, 1 to prompt the print dialog or 6, 6 to omit it; 
                WebBrowser1.outerHTML = "";
            }
            else {
                window.print();
            }
        }

    </script>
    <script type="text/javascript">
        $(document).ready(function () {
           // $("#btnPrint").click(function () {
                Print();
          //  });
             
        });

       
    </script>

</head>
<body onkeydown="CloseWin()">
    <form id="frmReportViewer" runat="server">

        <table border="0">
            <tr>
                <td align="right" valign="bottom" style="text-align:center">
                    <asp:Button runat="server" id="btnPrint" Text="Print" OnClientClick="Print();" ForeColor="Red" Font-Bold="true" BorderColor="Transparent"  Style="border-radius:5px" />
                    <asp:Button runat="server" ID="btnClose" OnClick="btnClose_Click" Text="X" ForeColor="Red" Font-Bold="true" BorderColor="Transparent"  Style="border-radius:5px"  />
                </td>
            </tr>
            <tr>

                <td style="width: 100%">
                    <div id="dvReport">
                    <CR:CrystalReportViewer
                        ID="crViewer" runat="server" ToolPanelView="None" 
                        EnableToolTips="false" HasExportButton="True" PrintMode="ActiveX"
                        ToolbarStyle-BackColor="AliceBlue" ToolbarStyle-BorderColor="AliceBlue"
                        GroupTreeStyle-BackColor="AliceBlue" GroupTreeStyle-BorderColor="AliceBlue"
                        AutoDataBind="true" HasCrystalLogo="False"
                        BestFitPage="True" Width="100%" Height="500px"
                        EnableDrillDown="false"
                        DisplayToolbar="True" OnDataBinding="crViewer_DataBinding"
                        OnNavigate="crViewer_Navigate" />
                        </div>
                </td>
            </tr>
        </table>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none" />
          <asp:Button runat="server" ID="Button1" OnClick="btnClose_Click"  style="display:none"   />
    </form>
</body>
</html>
