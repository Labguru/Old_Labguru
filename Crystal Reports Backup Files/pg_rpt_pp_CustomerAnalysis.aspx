<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_CustomerAnalysis.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_CustomerAnalysis" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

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
    <form id="frmCustomerAnalysis" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOuperformence" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOuperformence" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdOrganizationMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdOrganizationMapping">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdOrganizationMapping" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAnalysisCriteria">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="vSummary" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkCompareWith">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="vSummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCWDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="vSummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCWCustomRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="vSummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER ANALYSIS" SkinID="ScreenInformation"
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
            <asp:Panel ID="pnlCustomerAnalysis" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblAnalysisCriteria" runat="server" Text="Analysis criteria"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbAnalysisCriteria" runat="server"
                                TabIndex="1">
                            </telerik:RadComboBox>
                        </td>
                        <%--<td>
                            <asp:Label ID="lblOrderBy" runat="server" Text="Order by"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOrderBy" runat="server" TabIndex="3">
                            </telerik:RadComboBox>
                        </td>--%>
                </table>
            </asp:Panel>
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdOrganizationMapping" PageSize="50" runat="server" SkinID="Pages_Grid_Without_Height"
                            Height="250px" AllowMultiRowEdit="True" OnPreRender="grdOrganizationMapping_PreRender">
                            <MasterTableView HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdOrganizationMapping_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdOrganizationMapping_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="OrganizationUnitCode" HeaderText="Organization Unit Code"
                                        DataType="System.String" UniqueName="OrganizationUnitCode" ReadOnly="true" HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="OrganizationUnit" HeaderText="Organization Unit"
                                        DataType="System.String" UniqueName="OrganizationUnit" ReadOnly="true" HeaderStyle-Width="250px" />
                                    <telerik:GridBoundColumn DataField="OrganizationUnit1" HeaderText="Organization Unit (Org. Lang.)"
                                        DataType="System.String" UniqueName="OrganizationUnit1" ReadOnly="true" HeaderStyle-Width="250px" />
                                    <telerik:GridNumericColumn DataField="OrganizationUnitID" HeaderText="OrganizationUnitID"
                                        NumericType="Number" DataType="System.Int32" UniqueName="OrganizationUnitID"
                                        Visible="false" />
                                    <telerik:GridNumericColumn DataField="ModuleID" HeaderText="ModuleID" UniqueName="ModuleId"
                                        HeaderStyle-Width="150px" Visible="false" NumericType="Number" DataType="System.Int32">
                                    </telerik:GridNumericColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <asp:Panel ID="pnlCustomerAnalysis3" runat="server">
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
                                    <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                        Text="Duration" OnCheckedChanged="optOption_CheckedChanged" TextAlign="Right"
                                        Visible="true" TabIndex="2" />
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDuration" runat="server" AutoPostBack="true"
                                        OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" TabIndex="3" Visible="true">
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                        Text="Custom range" OnCheckedChanged="optOption_CheckedChanged" TextAlign="Right"
                                        TabIndex="4" />
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="5">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblAND" runat="server" Text="And"></asp:Label>
                                   
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="6">
                                    </telerik:RadDatePicker>
                                    <%--<asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpToDate"
                                ControlToCompare="dtpFromDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Operator="GreaterThan"></asp:CompareValidator>--%>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chkShow" runat="server" Text="Show" TabIndex="7" AutoPostBack="true"
                                        OnCheckedChanged="chkShow_CheckedChanged" Checked="true" Visible="false" />
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo" ID="RadComboBox2" runat="server" Visible="false">
                                    </telerik:RadComboBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                                <td align="right">
                                    <asp:Label ID="lblCWDuration" runat="server" Text="Compare with"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblFrom" runat="server" Text="From"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpCWFromDate" runat="server" SkinID="Pages_DTP" TabIndex="11">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblCWTo" runat="server" Text="To"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpCWToDate" runat="server" SkinID="Pages_DTP" TabIndex="12">
                                    </telerik:RadDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="1">
                                    <asp:Label ID="lblshchs" runat="server" Text="Show Customer Information Having " Visible="false" />
                                     <asp:Label ID="Label1" runat="server" Text="Growth / Fall" />
                                    <asp:RadioButton ID="optgrowth" runat="server" Visible="false" AutoPostBack="true" GroupName="CWCallFromTo"
                                        Text="Growth" TextAlign="Right" TabIndex="13" />
                                    <asp:RadioButton ID="optfall" runat="server" AutoPostBack="true" Visible="false" GroupName="CWCallFromTo"
                                        Text="Fall" TextAlign="Right" TabIndex="14" />
                                        
                                </td>
                                <td>
                                  <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbLevel" runat="server" TabIndex="3" Visible="true">
                                    </telerik:RadComboBox>
                                    <asp:Label ID="lblBetween" runat="server" Text="Between"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtpercentfrom" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                        TabIndex="15" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right"
                                        NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
                                    </telerik:RadNumericTextBox>
                                    <asp:Label ID="lblpercent" runat="server" Text="%"></asp:Label>
                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblCIAnd" runat="server" Text="And"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtpercent" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                        TabIndex="16" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right"
                                        NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
                                    </telerik:RadNumericTextBox>
                                    <asp:Label ID="lblpercentage" runat="server" Text="%"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                                OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="17" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="18" />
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
            <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;"  OnClick="btnrdwinClose_Click" />
    </form>
</body>
</html>
