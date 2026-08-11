<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ds_ReportViewer_Redirect.aspx.cs" Inherits="DentaSoft.pg_ds_ReportViewer_Redirect" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>


    <script language="javaScript" type="text/javascript" src="crystalreportviewers13/js/crviewer/crv.js"></script>
    <script src="Scripts/jquery.min.js" type="text/javascript"></script>
    <script src="Scripts/jquery.dynDateTime.min.js" type="text/javascript"></script>
    <script src="Scripts/Script.js" type="text/javascript"></script>
    <script src="Scripts/Script_New.js" type="text/javascript"></script>
    <script src="Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="Scripts/GridFunctions.js" type="text/javascript"></script>
    <script src="Scripts/collapsible_div.js" type="text/javascript"></script>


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

        function OpenPage(varURL, varTransactionNumber) {
            debugger;
            // var oWnd = radopen(varURL + "?TransactionNumber=" + varTransactionNumber, "RadWindow1");
            var oWnd = GetRadWindow().get_windowManager().open(varURL + "?TransactionNumber=" + varTransactionNumber, "RadWindow1");
            //oWnd.Center();               
            ClientShow(oWnd);
            // var oWindow = GetRadWindow();
            // oWindow.get_windowManager().getActiveWindow().Close();
        }

        function Print() {
            debugger;
            var dvReport = document.getElementById("dvReport");
            var frame1 = dvReport.getElementsByTagName("iframe")[0];
            if (navigator.appName.indexOf("Internet Explorer") != -1) {
                frame1.name = frame1.id;
                window.frames[frame1.id].focus();
                window.frames[frame1.id].print();
                //var e = jQuery.Event("keypress");
                //e.which = 13; //choose the one you want
                //e.keyCode = 13;
                //$("#btnPrint").trigger(e);
                // $(".PrintArea").printArea();
            }
            else {
                // alert("else");
                var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
                frameDoc.print();
                //var e = jQuery.Event("keypress");
                //e.which = 13; //choose the one you want
                //e.keyCode = 13;
                //$("#btnPrint").trigger(e);
                //  $(".PrintArea").printArea();
            }
        }

        function PrintPartOfPage(dvprintid) {
            var prtContent = document.getElementById(dvprintid);
            var WinPrint = window.open('', '', 'letf=100,top=100,width=600,height=600');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
        }

        function PrintMe(strData)
        {
            var newWindow = window.open();
            var strData = strData;
            newWindow.document.write('<iframe src="data:application/pdf;base64,' + (strData) + '" frameborder="0" allowfullscreen></iframe>');
            newWindow.document.title = "Hello Labguru";
           // newWindow.close();
            //const contentType = "application/pdf",
            //b64Data = strData,//Replace this with your base64String
            //blob = this.b64toBlob(b64Data, contentType),
            //blobUrl = URL.createObjectURL(blob);
            //const iframeEle = document.getElementById("Iframe");
            //document.getElementById('Iframe').setAttribute('src', blobUrl);
            //if (iframeEle) {
            //    iframeEle.contentWindow.print();
            //}
        }

    </script>

    <style type="text/css">
        #printBtn {
            cursor: pointer;
            border-color: Transparent;
            font-weight: bold;
            border-radius: 5px;
            top: 18px;
            left: 24px;
            position: absolute;
            z-index: 1000;
            width: 22px;
            height: 20px;
            background-image: url(crystalreportviewers13/js/crviewer/images/allInOne.gif);
            background-position: -3px -25px;
            background-color: transparent;
        }

        #btnClose {
            cursor: pointer;
            position: absolute;
            z-index: 1000;
            right: 70px;
            top: 15px;
            background-color: transparent;
            background-image: url(Image/Cancel.gif);
            background-repeat: no-repeat;
            width: 22px;
            height: 22px;
            background-position: 3px;
        }

        /* unvisited link */
        .HL a:link {
            color: red !important;
        }

        /* visited link */
        .HL a:visited {
            color: green !important;
        }

        /* mouse over link */
        .HL a:hover {
            color: hotpink !important;
        }

        /* selected link */
        .HL a:active {
            color: blue !important;
        }
    </style>
</head>
<body onkeydown="CloseWin()">
    <form id="frmReportViewer" runat="server">

        <table border="0">
            <tr>
                <td align="right" valign="bottom" style="text-align: center">
                    <asp:Button runat="server" ID="btnPrint" Text="Print" OnClientClick="Print();" ForeColor="Red" Font-Bold="true" BorderColor="Transparent" Style="border-radius: 5px" Visible="false" />
                    <asp:Button runat="server" ID="printBtn" Text="" OnClick="Button2_Click" ToolTip="Print the Report." />
                    <asp:Button runat="server" ID="btnClose" OnClick="btnClose_Click" Text="" ToolTip="Cancel" />
                </td>
            </tr>
            <tr>

                <td style="width: 100%">
                    <div id="dvReport" class="PrintArea" style="">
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
        <asp:Button runat="server" ID="Button1" OnClick="btnClose_Click" Style="display: none" />
    </form>
</body>
</html>
