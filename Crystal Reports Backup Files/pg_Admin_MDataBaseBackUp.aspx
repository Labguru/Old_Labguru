<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MDataBaseBackUp.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_MDataBaseBackUp" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }          

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMUploadScanDocument" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdtrvwFolder">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbFolderSelection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbFolderSelection">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtrvwFolder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtRefressTree">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtrvwFolder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <%----------------------------------ajax ends here----------------------------------------------------%>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="DATABASE BACKUP" SkinID="ScreenInformation"
                    class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <%---------------------------------------------pnlHeader-------------------------------------%>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDBName" runat="server" Text="Database" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbDBName" runat="server" SkinID="Pages_Combo">
                                <Items>
                                    <telerik:RadComboBoxItem Value="" Text="" />
                                    <telerik:RadComboBoxItem Value="1" Text="Labguru" />
                                    <telerik:RadComboBoxItem Value="2" Text="RX_2015" />
                                    <telerik:RadComboBoxItem Value="3" Text="RX_2014" />
                                    <telerik:RadComboBoxItem Value="4" Text="RX_2013" />
                                </Items>
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblFileLocation" runat="server" Text="Folder Path" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbFolderSelection" runat="server" SkinID="Pages_Combo"
                                Width="322px" TabIndex="7" Height="250px">
                                <Items>
                                    <telerik:RadComboBoxItem runat="server" Selected="True" Text="" Value="0" />
                                </Items>
                                <ItemTemplate>
                                    <div id="div2">
                                        <telerik:RadTreeView runat="server" ID="rdtrvwFolder" OnNodeClick="NodeClick_Click"
                                            Height="250px">
                                        </telerik:RadTreeView>
                                    </div>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            <asp:ImageButton ID="imgbtRefressTree" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                OnClick="imgbtRefressTree_OnClick" TabIndex="-1" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        OnClick="btnSave_Click" ValidationGroup="SavingValidation" CommandName="Save" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Cancel" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <%---------------------------------------------pnlMessage------------------------------------------------------%>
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
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="DentaSoft_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvDBName" runat="server" ControlToValidate="cmbDBName"
            Display="None" SetFocusOnError="True" ErrorMessage="Please Select Database name"
            ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvFolderSelection" runat="server" ControlToValidate="cmbFolderSelection"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
