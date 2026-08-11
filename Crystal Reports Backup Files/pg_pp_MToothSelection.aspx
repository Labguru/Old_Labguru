<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MToothSelection.aspx.cs" Inherits="DentaSoft.ProductionPlanning.pg_pp_MToothSelection" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin"%>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
</head>
<body>
    <form id="frmToothSelection" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <%--<td class="Screen_Image">
                    <img src="../Image/Pages_Screen_Image.gif" />
                </td>--%>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="TOOTH SELECTION></asp:Label>
                </td>
                <td class="Screen_Help" align="center" valign="middle">
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <br />
        <%--<div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader4" runat="server" Text="Tooth Selection " SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">--%>
                <table style="width: 100%; height: 100%; float: left" border="0" cellpadding="0"
                    cellspacing="0">
                    <tr>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL1" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL2" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL3" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL4" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL5" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL6" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL7" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL8" runat="server" />
                        </td>
                        <%--<img src="../Image/Page_Left_Border.gif" />--%>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR1" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR2" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR3" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR4" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR5" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR6" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR7" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR8" runat="server" />
                        </td>
                    </tr>
                    <tr>
                       <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL1" runat="server" SkinID="Pages_Tiny_Label" ></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <%--</table>
                    <table style="width:400px">--%>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR1" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%">
                    <tr>
                        <td style="height:5px;"></td>
                    </tr>
                </table>
                <table style="width: 100%">
                    <tr>
                        <td height="19" style="background: url(../Image/Page_Top_Border.gif) repeat-x top;">
                        </td>
                    </tr>
                </table>
                <table style="width: 100%; height: 100%; float: left" border="0" cellpadding="0"
                    cellspacing="0">
                    <tr>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL1" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL2" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL3" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL4" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL5" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL6" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL7" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL8" runat="server" />
                        </td>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR1" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR2" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR3" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR4" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR5" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR6" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR7" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR8" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL1" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR1" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                    <%--<asp:Button ID="btnOK" runat="server" Text="OK" CssClass="Button"  />
                    <asp:Button ID="Button2" runat="server" Text="Cancel" CssClass="Button"  />--%>
                </table>
                <table style="width: 100%">
                    <tr>
                        <td ><asp:Button ID="btnSelectAll" runat="server" Text="Select All" CssClass="Button"  /></td>
                    </tr>
                </table>
                
            <%--</div>
        </div>--%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Data History" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td align="right" style="width: 20%">
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                        </td>
                        <td align="right" style="width: 35%">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Min_TextBox" DataType="System.Int32"><NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false" AllowRounding="true" DecimalSeparator=" " GroupSeparator=" "/></telerik:RadNumericTextBox>
                        <%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="40px" CommandName="Print" />
                        <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button"
                            Width="85px" CommandName="SaveAndPrint" ValidationGroup="SavingValidation" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button"
                            Width="70px" CommandName="Authorize" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndAuthorize" />
                        <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button"
                            Width="55px" CommandName="Reverse" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="Operation_Button"
                            Width="45px" OnClick="btnCancel_Click" CommandName="Cancel" />
                        <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px"
                            CommandName="Exit" OnClick="btnExit_Click" />
                        <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
        </div>
    </telerik:RadAjaxPanel>
    </form>
</body>
</html>
