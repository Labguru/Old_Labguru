<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DBOnline.aspx.cs" Inherits="DentaSoft.DBOnline" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <style>
        .Grid {
            background-color: #fff;
            margin: 5px 0 10px 0;
            border: solid 1px #525252;
            border-collapse: collapse;
            font-family: Calibri;
            color: #474747;
        }

            .Grid td {
                padding: 2px;
                border: solid 1px #c1c1c1;
            }

            .Grid th {
                padding: 4px 2px;
                color: #fff;
                background: #363670 url(Images/grid-header.png) repeat-x top;
                border-left: solid 1px #525252;
                font-size: 0.9em;
            }

            .Grid .alt {
                background: #fcfcfc url(Images/grid-alt.png) repeat-x top;
            }

            .Grid .pgr {
                background: #363670 url(Images/grid-pgr.png) repeat-x top;
            }

                .Grid .pgr table {
                    margin: 3px 0;
                }

                .Grid .pgr td {
                    border-width: 0;
                    padding: 0 6px;
                    border-left: solid 1px #666;
                    font-weight: bold;
                    color: #fff;
                    line-height: 12px;
                }

                .Grid .pgr a {
                    color: Gray;
                    text-decoration: none;
                }

                    .Grid .pgr a:hover {
                        color: #000;
                        text-decoration: none;
                    }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <asp:Button ID="Exprot" runat="server" OnClick="ExportToExcel" Text="Export" Visible="false" />
        <asp:GridView ID="grdTest" runat="server" AutoGenerateColumns="true" CssClass="Grid" Width="100%" AllowSorting="false"></asp:GridView>
        <asp:DropDownList ID="ddlAppPool" runat="server" Visible="false" OnSelectedIndexChanged="ddlAppPool_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>

    </form>
</body>
</html>
