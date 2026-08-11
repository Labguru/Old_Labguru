<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_ChangePassword.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_ChangePassword" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script type="text/javascript">

        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }
        function CloseForm() {
            var oWindow = GetRadWindow();
            oWindow.Close();
        }         

        
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnChangePassword">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlChangePassword" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlChangePassword" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="CHANGE PASSWORD" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlChangePassword" runat="server">
        <table class="PanelTable" border="0">
            <tr>
                <td class="TD1_1">
                </td>
                <td class="TD1_1">
                </td>
                <td class="TD1_2">
                </td>
                <td class="TD1_3">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblOldPassword" runat="server" Text="Old Password"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtOldPassword" runat="server" SkinID="Pages_Text_Mid" TabIndex="1"
                        MaxLength="20" TextMode="Password">
                    </telerik:RadTextBox>
                    <asp:RequiredFieldValidator ID="rqfvOldPassword" runat="server" ControlToValidate="txtOldPassword"
                        Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblNewPassword" runat="server" Text="New Password"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtNewPassword" runat="server" TextMode="Password" SkinID="Pages_Text_Mid"
                        TabIndex="2" MaxLength="20"  >
                    </telerik:RadTextBox>
                   <asp:RequiredFieldValidator ID="rqfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                        Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>                  
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="revNewPassword" runat="server" ControlToValidate="txtNewPassword"
                        ErrorMessage="*" ValidationExpression="^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"
                        ValidationGroup="SavingValidation"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblRetypePassword" runat="server" Text="Confirm Password"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtRetypePassword" runat="server" SkinID="Pages_Text_Mid"
                        TabIndex="3" TextMode="Password" MaxLength="20">
                    </telerik:RadTextBox>
                    <asp:RequiredFieldValidator ID="rqfvRetypePassword" runat="server" ControlToValidate="txtRetypePassword"
                        Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="comvRetypePassword" runat="server" ControlToCompare="txtNewPassword"
                        ControlToValidate="txtRetypePassword" SetFocusOnError="True" ValidationGroup="SavingValidation"
                        Display="None"></asp:CompareValidator>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                </td>
                <td colspan="2">
                    <asp:Button ID="btnClose" runat="server" Text="Close" TabIndex="5" CssClass="btn_TurGreen"
                        CausesValidation="false"  
                         OnClientClick="CloseForm()" />
                    <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" CssClass="btn_TurGreen"
                        ValidationGroup="SavingValidation" TabIndex="4" 
                       OnClick="btnChangePassword_Click" />
                </td>
            </tr>
            <tr>
            <td>
            <br />  <br />  </td>
            </tr>
            <tr>
            <td></td>
                <td colspan="2">
                    <asp:Label ID="lblPasswordTips" runat="server" Text="Your New Password Must be at least 8 Characters Long."
                        ForeColor="#208789" SkinID="NoSkin" Font-Size="Large"></asp:Label>
                   
                </td>
            </tr>
            <tr>
            <td></td>
                <td colspan="2">
                    <asp:Label ID="Label1" runat="server" Text="It must contain at least one uppercase character."
                        ForeColor="#208789" SkinID="NoSkin" Font-Size="Large"></asp:Label>
                   
                </td>
            </tr>
            <tr>
            <td></td>
                <td colspan="2">
                    <asp:Label ID="Label2" runat="server" Text="It must be a combination of alpha, numeric and special characters."
                        ForeColor="#208789" SkinID="NoSkin" Font-Size="Large"></asp:Label>
                   
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
        SkinID="DentaSoft_vSummary" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />   
    </form>
</body>
</html>
