<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MSendMessage.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MSendMessage" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function KeyDown(sender, e) {
                // e.keyCode == 8 : backspace
                // e.keyCode == 46 : delete
                //used for detection of delete and backspace and in IE only

                if (($telerik.isIE || $telerik.isChrome || $telerik.isSafari) && (e.keyCode == 8 || e.keyCode == 46)) {
                    var text;

                    text = escape(sender.value);
                    if (unescape(text).length > 0) {
                        var calculatedLength = unescape(text).length - 1;
                        var RemainingLength = 160 - calculatedLength;
                        var lbl = document.getElementById('lblSMS');
                        lbl.innerHTML = RemainingLength;
                        lbl.innerHTML += " ";
                        lbl.innerHTML += "characters remaining";
                    }

                }

            }

            function KeyPress(sender, args) {
                var text;
                if ($telerik.isIE || args.get_domEvent().rawEvent.keyCode == 0 || args.get_domEvent().rawEvent.keyCode == 13) // 13 : Enter key
                {
                    text = escape(sender.get_value() + args.get_keyCharacter());
                }
                else {
                    text = escape(sender.get_value());
                }

                while (text.indexOf("%0D%0A") != -1)  // IE
                {
                    text = text.replace("%0D%0A", " ");
                }
                while (text.indexOf("%0A") != -1) {
                    text = text.replace("%0A", " ");
                }
                while (text.indexOf("%0D") != -1) {
                    text = text.replace("%0D", " ");
                }

                var calculatedLength = unescape(text).length + 1;

                if (args.get_domEvent().rawEvent.keyCode == 8 && calculatedLength > 0) // 8 : backspace
                {
                    calculatedLength -= 1;
                }

                var RemainingLength = 160 - calculatedLength;
                var lbl = document.getElementById('lblSMS');
                if (RemainingLength >= 0) {
                    lbl.innerHTML = RemainingLength;
                    lbl.innerHTML += " ";
                    lbl.innerHTML += "characters remaining";
                }
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMSendMessage" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerAreaCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerAreaID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerAreaCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerArea" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdbtnCustomerArea">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdbtnCustomerArea" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdbtnCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdbtnCustomerArea" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdTabTextInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageTextInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSend">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabTextInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageTextInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabTextInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageTextInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="SEND MESSAGE" SkinID="ScreenInformation"
                    class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlCustomerInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:RadioButton ID="rdbtnCustomerArea" GroupName="rdgrpCustomer" Text="Customer area"
                                AutoPostBack="true" Checked="true" runat="server" TabIndex="1" OnCheckedChanged="rdbtnCustomer_CheckChanged" />
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtCustomerAreaCode"
                                OnTextChanged="txtCustomerAreaCode_TextChanged" runat="server" AutoPostBack="true"
                                TabIndex="2">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerAreaCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomerAreaCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_Mid"
                                ID="txtCustomerArea" runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerAreaID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:RadioButton ID="rdbtnCustomer" GroupName="rdgrpCustomer" Text="Customer" runat="server"
                                AutoPostBack="true" OnCheckedChanged="rdbtnCustomer_CheckChanged" TabIndex="3" />
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtCustomerCode"
                                OnTextChanged="txtCustomerCode_TextChanged" runat="server" AutoPostBack="true"
                                TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomerCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_Mid"
                                ID="txtCustomer" runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Text Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadTabStrip ID="rdTabTextInformation" runat="server" MultiPageID="rdMulPageTextInformation"
                            SelectedIndex="0" SkinID="Pages_RadTabStrip" AutoPostBack="true">
                            <Tabs>
                                <telerik:RadTab Text="SMS" PageViewID="pgvSms">
                                </telerik:RadTab>
                                <telerik:RadTab Text="Email" PageViewID="pgvEmail">
                                </telerik:RadTab>
                            </Tabs>
                        </telerik:RadTabStrip>
                        <telerik:RadMultiPage ID="rdMulPageTextInformation" runat="server" Height="200px"
                            SkinID="Pages_MultiPage" SelectedIndex="0">
                            <telerik:RadPageView ID="pgvSms" runat="server">
                                <table class="PanelTable">
                                    <tr>
                                        <td class="TD1">
                                        </td>
                                        <td class="TD2">
                                        </td>
                                        <td class="TD3">
                                        </td>
                                        <td class="TD4">
                                        </td>
                                        <td class="TD5">
                                        </td>
                                        <td class="TD6">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top">
                                            <asp:Label ID="lblMessageText" runat="server" Text="Message : "></asp:Label>
                                        </td>
                                        <td colspan="5">
                                            <telerik:RadTextBox ID="txtSMS" runat="server" SkinID="Pages_Text_Remark" onkeydown="KeyDown(this,event)"
                                                onkeyup="KeyDown(this,event)" ClientEvents-OnKeyPress="KeyPress" AutoCompleteType="Disabled"
                                                AutoPostBack="false" MaxLength="160" Height="100px">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                        <td>
                                            <asp:Label ID="lblSMS" runat="server" Text="160 characters remaining"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </telerik:RadPageView>
                            <telerik:RadPageView ID="pgvEmail" runat="server">
                                <table class="PanelTable">
                                    <tr>
                                        <td class="TD1">
                                        </td>
                                        <td class="TD2">
                                        </td>
                                        <td class="TD3">
                                        </td>
                                        <td class="TD4">
                                        </td>
                                        <td class="TD5">
                                        </td>
                                        <td class="TD6">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top">
                                            <asp:Label ID="lblSubject" runat="server" Text="Subject : "></asp:Label>
                                        </td>
                                        <td colspan="5">
                                            <telerik:RadTextBox ID="txtSubject" runat="server" SkinID="Pages_Text_Desc_Remark_Equal"
                                                AutoCompleteType="Disabled" AutoPostBack="false">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top">
                                            <asp:Label ID="lblBody" runat="server" Text="Body : "></asp:Label>
                                        </td>
                                        <td colspan="5">
                                            <telerik:RadTextBox ID="txtBody" runat="server" SkinID="Pages_Text_Remark" AutoCompleteType="Disabled"
                                                AutoPostBack="false" Height="150px">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                </table>
                            </telerik:RadPageView>
                        </telerik:RadMultiPage>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSend" runat="server" Text="Send" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSend_Click"
                        TabIndex="36" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="38" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" ControlToValidate="txtCustomerCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerAreaCode" runat="server" ControlToValidate="txtCustomerAreaCode"
            ValidationGroup="SavingValidation" Display="None" ErrorMessage="*" SetFocusOnError="True"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
