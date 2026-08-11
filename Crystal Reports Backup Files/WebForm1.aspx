<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="DentaSoft.WebForm1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" type="text/javascript">

        function closewindow() {
            // code from IE
            if (navigator.appName == "Microsoft Internet Explorer") {
                window.open("", "_top", "maximized");
                window.top.opener = "_self";
                window.top.close();
                window.open('pg_ds_StartUp.aspx', '', 'fullscreen=yes,statusbar=no');
            }
            // code for Chrome
            else if (navigator.appName == "Netscape") {
                window.open('', '_self', '');
               // window.close(); 
                window.open('pg_ds_StartUp.aspx');
            }
        }
    </script>

</head>
<body onload="closewindow()">
    <form id="form1" runat="server">    
    <asp:HiddenField ID="hdfLoginType" runat="server" />
    </form>
</body>
</html>
