<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MRoleMapping.aspx.cs"
    Inherits="DentaSoft.LinkForms.pg_Admin_MRoleMapping" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>


    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel(sender, args) {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>
    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmCustomerGroup" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>                

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="imgbtnSourceRoleCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSourceRoleCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSourceRoleID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSourceRoleTypeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSourceIsFixedUser" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSourceRole" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSourceRoleCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSourceRoleCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSourceRoleID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSourceRoleTypeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSourceIsFixedUser" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSourceRole" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnTargetRoleCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtTargetRoleCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfTargetRoleID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfTargetRoleTypeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfTargetIsFixedUser" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtTargetRole" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTargetRoleCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtTargetRoleCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfTargetRoleID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfTargetRoleTypeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfTargetIsFixedUser" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtTargetRole" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="ROLE MAPPING"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomerGroup" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSourceRole" runat="server" Text="Source Role" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSourceRoleCode" runat="server" TabIndex="1" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtSourceRoleCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSourceRoleCode" runat="server" TabIndex="-1" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSourceRoleCode_Click" />
                                <asp:HiddenField ID="hdfSourceRoleID" runat="server" />
                                <asp:HiddenField ID="hdfSourceRoleTypeID" runat="server" />
                                <asp:HiddenField ID="hdfSourceIsFixedUser" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSourceRole" TabIndex="-1" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    Width="69%">
                                </telerik:RadTextBox>
                            </td>


                            <td>
                                <asp:Label ID="lblTargetRole" runat="server" Text="Target Role" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTargetRoleCode" runat="server" TabIndex="1" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtTargetRoleCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnTargetRoleCode" runat="server" TabIndex="-1" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnTargetRoleCode_Click" />
                                <asp:HiddenField ID="hdfTargetRoleID" runat="server" />
                                <asp:HiddenField ID="hdfTargetRoleTypeID" runat="server" />
                                <asp:HiddenField ID="hdfTargetIsFixedUser" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtTargetRole" TabIndex="-1" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    Width="69%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle"></td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="5" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="7" />
                       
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
        

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvSourceRoleCode" runat="server" ControlToValidate="txtSourceRoleCode"
                Display="None" ErrorMessage="Please Provide Source Role Code." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvTargetRoleCode" runat="server" ControlToValidate="txtTargetRoleCode"
                Display="None" ErrorMessage="Please Provide Target Role Code." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
        <telerik:RadWindowManager ID="RadWindowManager1" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
