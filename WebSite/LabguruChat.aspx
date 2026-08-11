<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LabguruChat.aspx.cs" Inherits="DentaSoft.LabguruChat" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        iframe {
            position: fixed;
            border: none;
            top: 0;
            right: 0;
            bottom: 0;
            left: 0;
            width: 100%;
            height: 100%;
        }
    </style>
</head>
<body>

    <iframe id="ChatPath" runat="server"  frameborder="0" style="overflow: hidden; height: 100%; width: 100%" height="100%" width="100%"></iframe>

</body>
</html>
