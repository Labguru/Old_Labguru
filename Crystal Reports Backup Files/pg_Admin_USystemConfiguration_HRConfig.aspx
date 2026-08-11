<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_USystemConfiguration_HRConfig.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_USystemConfiguration_HRConfig" Theme="DentaSoftSkin"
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



</head>
<body id="body1" runat="server">
    <form id="frmUSystemConfiguration_HRConfig" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <ajaxsettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration_HRConfig" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration_HRConfig" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration_HRConfig" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration_HRConfig" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration_HRConfig" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration_HRConfig" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdTabSystemConfiguration_HRConfig">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration_HRConfig" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration_HRConfig" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </ajaxsettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="HR CONFIGURATION" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Admin_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <telerik:RadTabStrip ID="rdTabSystemConfiguration_HRConfig" runat="server" SelectedIndex="0"
                SkinID="Admin_RadTabStrip" MultiPageID="rdMulPageSystemConfiguration_HRConfig">
                <tabs>
                    <telerik:RadTab Text="Organization" PageViewID="pgvOrganization" TabIndex="2">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Company" PageViewID="pgvCompany" TabIndex="4">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Organization Unit" PageViewID="pgvOrganizationUnit" TabIndex="5">
                    </telerik:RadTab>
                </tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rdMulPageSystemConfiguration_HRConfig" runat="server" Height="400px"
                SkinID="Admin_MultiPage" SelectedIndex="0">
                <telerik:RadPageView ID="pgvOrganization" runat="server">
                    <div class="Control_Holder_Head">
                        <div class="Control_Holder">
                            <asp:Panel ID="pnlheader" runat="server">
                                <table class="PanelTable">
                                    <tr>
                                        <td class="TD1">
                                        </td>
                                        <td class="TD3">
                                        </td>
                                        <td class="TD4">
                                        </td>
                                        <td class="TD1">
                                        </td>
                                        <td class="TD5">
                                        </td>
                                        <td class="TD1">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                        <td>
                                            <asp:Label ID="lblMinimumEmpAge" runat="server" Text="Min.employment age"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtMinimumEmployeeAge" EnabledStyle-HorizontalAlign="Right"
                                                MinValue="0" MaxValue="100" runat="server" SkinID="Admin_Text_Mid" TabIndex="1"
                                                NumberFormat-KeepNotRoundedValue="true" NumberFormat-DecimalDigits="0">
                                            </telerik:RadNumericTextBox>
                                            <asp:RequiredFieldValidator ID="rqfvMinimumEmployeeAge" runat="server" ControlToValidate="txtMinimumEmployeeAge"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
                                            </asp:RequiredFieldValidator>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblageinyears" runat="server" Text="in (Years)"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </div>
                    </div>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvCompany" runat="server">
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvOrganizationUnit" runat="server">
                </telerik:RadPageView>
            </telerik:RadMultiPage>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="7" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="8" />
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
                            SkinID="Metacube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" skinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
