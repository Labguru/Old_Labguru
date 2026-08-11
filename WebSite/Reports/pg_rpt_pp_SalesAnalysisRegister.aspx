<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_SalesAnalysisRegister.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_SalesAnalysisRegister" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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
    <form id="frmSalesAnalysisRegister" runat="server">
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
            <telerik:AjaxSetting AjaxControlID="cmbDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpFromDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpToDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="optDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpFromDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpToDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="cmbAnalysisCriteria">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisRegisterInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="optCustomRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpFromDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpToDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <%--<telerik:AjaxSetting AjaxControlID="optCWDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisRegisterInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <%--<telerik:AjaxSetting AjaxControlID="optCWCustomRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="optCWCustomRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisRegisterInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisRegisterInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAnalysisCriteria">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisRegisterInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkCompareWith">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisRegisterInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCWDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisRegisterInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="SALES ANALYSIS REGISTER"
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
            <asp:Panel ID="pnlSalesAnalysisRegisterInformation" runat="server">
                <table class="PanelTable" border="0">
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
                            <asp:Label ID="lblOu" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganization" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnOrganization_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnit" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblReporttype" runat="server" Text="Reporttype"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbReporttype" runat="server" TabIndex="1"
                                Visible="true">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblAnalysisCriteria" runat="server" Text="Analysis criteria"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbAnalysisCriteria" runat="server"
                                AutoPostBack="false" TabIndex="1">
                            </telerik:RadComboBox>
                            <%--OnSelectedIndexChanged="cmbAnalysisCriteria_SelectedIndexChanged"--%>
                        </td>
                        <td>
                            <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                AutoPostBack="true" TabIndex="7" OnTextChanged="txtCustomerCode_TextChanged">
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
                    </tr>
                    <tr>
                        <td>
                            <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                Text="Duration" OnCheckedChanged="optOption_CheckedChanged" TextAlign="Right"
                                TabIndex="4" />
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDuration" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" TabIndex="5">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                Text="Custom range" OnCheckedChanged="optOption_CheckedChanged" TextAlign="Right"
                                TabIndex="6" />
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="7">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblAND" runat="server" Text="And"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="8">
                            </telerik:RadDatePicker>
                            <%--<asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpToDate"
                                ControlToCompare="dtpFromDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Operator="GreaterThan"></asp:CompareValidator>--%>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:CheckBox ID="chkShow" runat="server" Text="Show" TabIndex="3" AutoPostBack="true"
                                OnCheckedChanged="chkShow_CheckedChanged" Checked="true" Visible="false" />
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="RadComboBox2" runat="server" TabIndex="3"
                                Visible="false">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblRecords" runat="server" Text="Records" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNoOfRecords" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                Visible="false" TabIndex="4">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <%-- - <asp:Panel ID="pnlCompareWith" runat="server">--%>
                    <tr>
                        <td>
                            <asp:CheckBox ID="chkCompareWith" runat="server" Text="Compare with" TabIndex="3"
                                AutoPostBack="true" OnCheckedChanged="chkCompareWith_CheckedChanged" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:RadioButton ID="optCWDuration" runat="server" AutoPostBack="true" GroupName="CWCallFromTo"
                                Text="Duration" OnCheckedChanged="optCWOption_CheckedChanged" TextAlign="Right"
                                TabIndex="4" />
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCWDuration" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbCWDuration_SelectedIndexChanged" TabIndex="5">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:RadioButton ID="optCWCustomRange" runat="server" AutoPostBack="true" GroupName="CWCallFromTo"
                                Text="Custom range" OnCheckedChanged="optCWOption_CheckedChanged" TextAlign="Right"
                                TabIndex="6" />
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpCWFromDate" runat="server" SkinID="Pages_DTP" TabIndex="7">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblCWAnd" runat="server" Text="And"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpCWToDate" runat="server" SkinID="Pages_DTP" TabIndex="8">
                            </telerik:RadDatePicker>
                            <%-- <asp:CompareValidator ID="cvCWFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpToDate"
                                    ControlToCompare="dtpFromDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                    Operator="GreaterThan"></asp:CompareValidator>--%>
                        </td>
                    </tr>
                    <%--  </asp:Panel>--%>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" ValidationGroup="SavingValidation" CommandName="Print"
                        TabIndex="9" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="10" />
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
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
