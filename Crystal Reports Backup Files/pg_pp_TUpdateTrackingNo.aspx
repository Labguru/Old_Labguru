<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TUpdateTrackingNo.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TUpdateTrackingNo" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary
        {
            color: white;
        }
        .button-success
        {
            background: rgb(102, 163, 255); /* this is a green */
        }
    </style>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnExport") != -1) || (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTStageWiseJobOut" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
    </telerik:RadStyleSheetManager>
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdUpdateTrackingNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdUpdateTrackingNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdUpdateTrackingNo" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="dtpInvoiceDate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdUpdateTrackingNo" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtTrackingno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdUpdateTrackingNo" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBillingBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBillingBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBillingBranch" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBillingBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBillingBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBillingBranch" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBillingBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfBillingBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBillingBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBillingBranch" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBillingBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfBillingBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBillingBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBillingBranch" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdUpdateTrackingNo" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="UPDATE TRACKING NUMBER"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center" valign="middle">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <br />
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlheader" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblInvoiceDate" runat="server" Text="Invoice date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpInvoiceDate" runat="server" TabIndex="1"
                                OnSelectedDateChanged="dtpInvoiceDate_SelectedDateChanged" AutoPostBack="true">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCustomerCode" runat="server" AutoPostBack="True"
                                OnTextChanged="txtCustomerCode_TextChanged" AutoCompleteType="Disabled" TabIndex="2">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtCustomer" runat="server"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblBillingBranch" runat="server" Text="Billing office" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtBillingBranchCode" runat="server"
                                AutoPostBack="True" OnTextChanged="txtBillingBranchCode_TextChanged" AutoCompleteType="Disabled"
                                TabIndex="3">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnBillingBranchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnBillingBranchCode_Click" TabIndex="-1" />
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtBillingBranch" runat="server"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfBillingBranchID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblTrackingno" runat="server" Text="Tracking no." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTrackingno" runat="server" AutoCompleteType="Disabled"
                                AutoPostBack="True" OnTextChanged="txtTrackingno_TextChanged" TabIndex="4">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblStartDate" runat="server" Text="From Date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartDate" runat="server" TabIndex="4">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblEndDate" runat="server" Text="To Date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndDate" runat="server" TabIndex="4">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass="Button"
                                OnClick="btnGetDetails_Click" TabIndex="4" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <telerik:RadGrid ID="grdUpdateTrackingNo" runat="server" SkinID="Pages_Grid_ForExport">
        <ExportSettings>
            <Excel FileExtension="xls" />
            <Pdf PageTitle="Report" Title="Report" />
        </ExportSettings>
        <MasterTableView CommandItemDisplay="Top">
            <CommandItemTemplate>
                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="button-success pure-button"
                    runat="server" />
            </CommandItemTemplate>
        </MasterTableView>
    </telerik:RadGrid>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server" Visible="false">
                </asp:Panel>
            </td>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        CommandName="Save" ValidationGroup="SavingValidation" TabIndex="-1" Visible="false" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Cancel" TabIndex="5" />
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
                        <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetValidation"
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
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    </form>
</body>
</html>
