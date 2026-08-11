<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_PendingJobIn.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_PendingJobIn" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmJobInRegister" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
              <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPendingJobInInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                       <telerik:AjaxUpdatedControl ControlID="pnlPendingJobInInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtJobInDays">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPendingJobInInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
          
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="PENDING JOB IN"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center" valign="middle">
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlPendingJobInInformation" runat="server">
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
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" ReadOnly="true">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                AutoPostBack="true" TabIndex="2" OnTextChanged="txtCustomerCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnCustomerCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblBranch" runat="server" Text="Office"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBranchCode" runat="server" SkinID="Pages_Text_Mid" TabIndex="3"
                                AutoCompleteType="Disabled" OnTextChanged="txtBranchCode_TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnBranchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnBranchCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBranchDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" ReadOnly="true">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfBranchID" runat="server" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblGroupBy" runat="server" Text="Group by"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbGroupBy" AutoPostBack="true" runat="server"
                                TabIndex="4">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOrderBy" runat="server" Text="Order by"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOrderBy" runat="server" TabIndex="5">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <asp:Panel ID="pnlDuration" runat="server">
        <table border="0" style="width:100%;table-layout:fixed;" cellpadding="0" cellspacing="0">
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
                <td>
                    <asp:Label ID="lblPJ" runat="server" Text="Pending job in days"></asp:Label>
                </td>
                <td>
                    <telerik:RadNumericTextBox ID="txtJobInDays" runat="server" TabIndex="6" SkinID="Pages_Text_Mid"
                        OnTextChanged="txtJobInDays_TextChanged" AutoPostBack="true">
                    </telerik:RadNumericTextBox>
                </td>
                <td>
                    <asp:Label ID="lblStartDate" runat="server" Text="Start date"></asp:Label>
                </td>
                <td>
                    <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP" TabIndex="7">
                    </telerik:RadDatePicker>
                </td>
                <td>
                    <asp:Label ID="lblEndDate" runat="server" Text="End date"></asp:Label>
                </td>
                <td>
                    <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="8">
                    </telerik:RadDatePicker>
                    <asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpEndingDate"
                        ControlToCompare="dtpStartingDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                        Operator="GreaterThan"></asp:CompareValidator>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnPrint_Click" CommandName="Print"
                        TabIndex="9" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" TabIndex="10" OnClick="btnClear_Click" />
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
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true" DestroyOnClose="true"
        VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    </form>
</body>
</html>
