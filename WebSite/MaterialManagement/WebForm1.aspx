<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="DentaSoft.MaterialManagement.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <td>
                                    <asp:FileUpload ID="FileUpload1" runat="server" Text="Browse" SkinID="Logistic_DTP"
                                    accept=".png,jpg,jpeg" />
                                </td>
                                <td>
                                    <asp:Button ID="Button1" runat="server" CssClass="btn_LightBlue" Text="Remove Image" 
                                    OnClick="Button1_Click" />
                                </td>
        </div>
    </form>
</body>
</html>
