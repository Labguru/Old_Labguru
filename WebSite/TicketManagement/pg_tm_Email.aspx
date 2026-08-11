<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_tm_Email.aspx.cs" Inherits="DentaSoft.TicketManagement.pg_tm_Email"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            border-radius: 4px;
            text-shadow: 0 1px 1px rgba(0, 0, 0, 0.2);
        }

        .button-success {
            background: rgb(28, 184, 65); /* this is a green */
        }
    </style>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_AttachedFilesInBrowser() {

                myWindow = radopen("../TicketManagement/pg_tm_viewPage.aspx", "RadWindow1");
                myWindow.Center();
                //window.open("../TicketManagement/pg_tm_viewPage.aspx", "Portal", "height = 10px,Width = 10px");
                // myWindow = window.open("../TicketManagement/pg_tm_viewPage.aspx", "myWindow", "width=200, height=100");
                setInterval(function () { closeWin() }, 1000);
            }
            function closeWin() {
                myWindow.Close();
            }

            function Closeit() {
                var oWindow = GetRadWindow();
                oWindow.BrowserWindow.RefreshForm();
                oWindow.get_windowManager().getActiveWindow().Close();
            }

            function OnClientLoad(editor, args) {
                var style = editor.get_contentArea().style;
                style.fontFamily = 'Tahoma';
                style.fontSize = 13 + 'px';
                style.forColor = 'Red';
            }

        </script>
        <script type="text/javascript">
            $(document).ready(function () {
                $(document).keyup(function (e) {
                    if (e.keyCode == 27) { //escape key
                        alert("Do you want to exit?");
                        Closeit();
                        //window.location.reload();
                        //frmMTicketType--- defaultbutton="btnrdwinClose"
                    }
                });
            });
        </script>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMTicketType" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <%--<telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnReply">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdReply" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdEmail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lblPhysicalFilePath">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdReply" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdEmail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdEmlFiles">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmlFiles" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAttachments">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="LinkButton1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="FlashUpload1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="LinkButton1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMAIL COMMUNICATION" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <table border="0">
            <tr id="trHeaderRow" runat="server" visible="false">
                <td>&nbsp;&nbsp;
                <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no."></asp:Label>
                    &nbsp;&nbsp;
                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="145px" ID="txtImpressionNo"
                    runat="server" AutoCompleteType="Disabled" TabIndex="8">
                </telerik:RadTextBox>
                    &nbsp;&nbsp;
                <asp:Label ID="lblOffice" runat="server" Text="Office"></asp:Label>
                    &nbsp;&nbsp;
                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="145px" ID="txtOffice"
                    runat="server" AutoCompleteType="Disabled" TabIndex="8">
                </telerik:RadTextBox>
                    &nbsp;&nbsp;
                <img alt="" src="~/Image/Contact.jpg" id="img1" runat="server" width="20" height="20"
                    style="text-align: b; overflow: auto; vertical-align: middle; cursor: pointer;" />
                </td>
                <td>
                    <asp:Label ID="lblTicketNo" runat="server" Text="Query No."></asp:Label>&nbsp;&nbsp;
                <telerik:RadComboBox Width="145px" ID="ddlTicketNos" runat="server" TabIndex="8"
                    SkinID="Pages_Combo_WithoutWidth" AutoPostBack="true" OnSelectedIndexChanged="ddlTicketNos_SelectedIndexChanged">
                </telerik:RadComboBox>
                </td>
            </tr>
            <tr id="trEditorUploader" runat="server">
                <td valign="top" align="right">
                    <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="rdReply" TabIndex="1"
                        ToolTip="Write some text to send" ImageManager-ViewPaths="~/Image" BorderColor="Blue"
                        Width="600px" Height="200" OnClientLoad="OnClientLoad" BackColor="White" ForeColor="White"
                        EditModes="Design">
                    </telerik:RadEditor>
                    <asp:Button ID="btnReply" runat="server" Text="Reply" OnClick="btnReply_click" ValidationGroup="Reply"
                        CssClass="button-success pure-button" />
                </td>
                <td colspan="2" valign="top" style="border: 1px solid blue;">
                    <div id="divUploader" style="height: 200px; overflow: auto;">
                        <asp:Label ID="lblMessage" runat="server" Style="color: Red; font-family: monospace; font-size: 15px;"></asp:Label>
                        <FlashUpload:FlashUpload ID="FlashUpload1" runat="server" UploadPage="Upload2.axd"
                            OnUploadComplete="UploadComplete()" Visible="true" FileTypeDescription="All Files"
                            FileTypes="*.gif; *.png; *.jpg; *.jpeg,*.pdf,*.mp3,*.avi,*.3gp,*.mp4,*.zip,*.rar"
                            UploadFileSizeLimit="9999999999" TotalUploadSizeLimit="999999999">
                        </FlashUpload:FlashUpload>
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>
                    </div>
                </td>
            </tr>
            <tr>
                <td valign="top">
                    <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="rdEmail" Enabled="true"
                        TabIndex="2" BorderColor="Blue" Width="600px" Height="370px" BackColor="White"
                        ForeColor="Black" EditModes="Preview">
                    </telerik:RadEditor>
                </td>
                <td valign="top">
                    <table border="1" width="100%">
                        <tr>
                            <td valign="top" align="left" style="border: solid 1px blue;">
                                <asp:Label ID="lblEmailFile" runat="server" Style="color: Red; text-decoration: underline;"> </asp:Label>
                                <asp:Repeater runat="server" ID="grdEmlFiles">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:LinkButton ID="lblPhysicalFilePath" runat="server" Text='<%#Eval("EMLFile") %>'
                                                        OnClick="EmailimgbtnDownload_Click"></asp:LinkButton>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lbltt" runat="server" Text='<%#Eval("CreationDate") %>'></asp:Label>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("FileName") %>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </td>
                            <td valign="top" style="border: solid 1px blue; width: 360PX; height: 350px">
                                <asp:Label ID="lblCount" Text="" runat="server" Style="color: Red; text-decoration: underline;"> </asp:Label>
                                <asp:Repeater runat="server" ID="grdAttachments">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <telerik:RadBinaryImage runat="server" ID="RadBinaryImage1" DataValue='<%#Eval("FileContent") %>'
                                                        AutoAdjustImageControlSize="false" Width="100px" Height="110px" />
                                                    <asp:Label ID="lblPhysicalFilePath" runat="server" Text='<%#Eval("ImageFile") %>'
                                                        Visible="false"></asp:Label>
                                                </td>
                                                <td valign="middle">
                                                    <asp:ImageButton ID="imgbtnDownload" Height="12px" runat="server" ImageUrl="~/Image/Download.gif"
                                                        OnClick="imgbtnDownload_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <%--<asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />--%>
    </form>
</body>
</html>
