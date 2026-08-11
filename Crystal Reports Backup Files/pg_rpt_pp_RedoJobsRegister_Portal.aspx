<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_RedoJobsRegister_Portal.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_RedoJobsRegister_Portal" Theme="DentaSoftSkin"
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

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1 )
                ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInvoiceRegister_Office" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInvoiceRegister_Doctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustoomRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCaseDetail" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerOfficeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerOfficeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtndoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCaseDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdJobEntryDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdJobEntryDetail" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRedoReasonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRedoReasonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRedoReasonDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRedoReason" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnRedoReasonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRedoReasonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRedoReasonDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRedoReason" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="JOB ENTRY REGISTER" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlCustomerInvoiceRegister_Office" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerOffice" runat="server" Text="Office"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerOfficeCode" runat="server" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerOfficeCode_TextChanged"
                                TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerOfficeCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnCustomerOfficeCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfCustomerOfficeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerOffice" ReadOnly="true" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCustomerInvoiceRegister_Doctor" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblDoctor" runat="server" Text="Doctor"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDoctor" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                AutoPostBack="true" TabIndex="5" OnTextChanged="txtDoctor_TextChanged">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDoctor" runat="server" />
                            <asp:ImageButton ID="imgbtndoctor" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtndoctor_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCustoomRange" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblRedoReasonCode" runat="server" Text="Redo reason"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtRedoReasonCode" runat="server"
                                TabIndex="11" AutoPostBack="true" OnTextChanged="txtRedoReasonCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnRedoReasonCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnRedoReasonCode_Click" />
                            <asp:HiddenField ID="hdfRedoReason" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtRedoReasonDescription"
                                runat="server">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                        <asp:Label ID="lblDateRange" runat="server" Text="Date Range"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="PAGES_DTP" TabIndex="17">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="PAGES_DTP" TabIndex="18">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                OnClick="btnGetDetails_Click" TabIndex="21" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblCommentsDetail" runat="server" Text="Job Entry Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a>
        </h3>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlCaseDetail" runat="server">
                <telerik:RadGrid ID="grdJobEntryDetail" runat="server" Skin="Simple" AllowMultiRowEdit="true"
                    HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center" Height="320px"
                    AutoGenerateColumns="true" AutoGenerateHierarchy="true" ItemStyle-Wrap="true"
                    TabIndex="-1" GridLines="Both" ItemStyle-BorderStyle="Double" HeaderStyle-BorderStyle="Double">
                    <ExportSettings>
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
                    <MasterTableView CommandItemDisplay="Top" TableLayout="Auto">
                        <CommandItemTemplate>
                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                Style="color: Green" runat="server" />
                        </CommandItemTemplate>
                    </MasterTableView>
                    <ClientSettings AllowKeyboardNavigation="true" >
                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                            UseStaticHeaders="true" />
                        <KeyboardNavigationSettings FocusKey="G" />
                        <Resizing ResizeGridOnColumnResize="true" />
                    </ClientSettings>
                    <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                </telerik:RadGrid>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="20" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel">
                </asp:Label>
            </a>
        </h3>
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
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
