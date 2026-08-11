<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MImportInformation.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_MImportInformation" Theme="DentaSoftSkin"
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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMImportInformation" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="cmbBusinessProcess">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbBusinessProcess" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hplDownLoad" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--            <telerik:AjaxSetting AjaxControlID="btnAttached">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="btnAttached" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="btnShowError">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdUploadError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnHideError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdUploadError">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdUploadError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnShowError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnHideError">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdUploadError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnShowError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbBusinessProcess" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hplDownLoad" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdUploadError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnHideError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnShowError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbBusinessProcess" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hplDownLoad" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdUploadError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnHideError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnShowError" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="IMPORT INFORMATION"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="lnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlDownload" runat="server">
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
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblBusinessProcess" Text="Business Process" runat="server" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox ID="cmbBusinessProcess" runat="server" AutoPostBack="True" SkinID="Pages_Combo"
                                OnSelectedIndexChanged="cmbBusinessProcess_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblDownload" runat="server" Text="Download file format"></asp:Label>
                        </td>
                        <td>
                            <asp:HyperLink ID="hplDownLoad" runat="server" ImageUrl="~/Image/download.gif"></asp:HyperLink>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlImport" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td colspan="2">
                            <asp:FileUpload ID="fuBtnUpload" runat="server" />
                        </td>
                        <td>
                            <asp:Button ID="btnAttached" runat="server" Text="Attach" Width="52%" OnClick="btnAttached_Click"
                                TabIndex="9" />
                        </td>
                    </tr>
                </table>
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdUploadError" runat="server" Skin="PagesSkin" EnableEmbeddedSkins="false"
                                AutoGenerateColumns="true" EnableAJAX="false" OnNeedDataSource="grdUploadError_NeedDataSource"
                                OnItemCreated="grdUploadError_ItemCreated" TabIndex="1" Visible="false" Width="97%"
                                Height="320px" ClientSettings-KeyboardNavigationSettings-AllowActiveRowCycle="false"
                                ItemStyle-Width="200px" HeaderStyle-Width="200px" OnColumnCreated="grdUploadError_ColumnCreated">
                                <ExportSettings>
                                    <Excel Format="Html" FileExtension=".xls" />
                                </ExportSettings>
                                <MasterTableView TableLayout="Fixed" HeaderStyle-HorizontalAlign="Center" CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Export to excel"
                                            runat="server" />
                                    </CommandItemTemplate>
                                </MasterTableView>
                                <ClientSettings AllowKeyboardNavigation="true">
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" />
                                </ClientSettings>
                                <GroupingSettings ShowUnGroupButton="true" />
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td valign="middle" align="right">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnHideError" runat="server" Text="Hide status" Width="75px" OnClick="btnHideError_Click"
                                TabIndex="9" CssClass="Operation_Button" Visible="false" />
                            <asp:Button ID="btnShowError" runat="server" Text="Show status" Width="75px" OnClick="btnShowError_Click"
                                TabIndex="9" CssClass="Operation_Button" Enabled="false" />
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="55px"
                                CommandName="Save" OnClick="btnSave_Click" TabIndex="9" ValidationGroup="SavingValidation"
                                Enabled="false" />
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
            <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
                OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
                DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
            </telerik:RadWindowManager>
            <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        </div>
    </form>
</body>
</html>
