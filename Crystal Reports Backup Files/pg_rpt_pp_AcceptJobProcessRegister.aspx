<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_AcceptJobProcessRegister.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_AcceptJobProcessRegister" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMaterialBalanceInfo" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="pnlAcceptJobProcessRegister" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSeachCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAcceptJobProcessRegister" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSeachCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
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
            <telerik:AjaxSetting AjaxControlID="txtCourierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCourierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCourier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCourierID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerAreaCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerAreaCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerAreaID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerArea" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAcceptJobProcessRegister" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSeachCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="ACCEPT JOB PROCESS REGISTER"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlAcceptJobProcessRegister" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_3">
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
                            <asp:Label ID="lblOrganizationUnit" runat="server" Text="Organization unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtOrganizationcode_TextChanged"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfOrganizationUnit" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCourierCode" runat="server" Text="Incoming courier"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCourierCode" runat="server" AutoPostBack="true" OnTextChanged="txtCourierCode_TextChanged"
                                SkinID="Pages_Text_Mid" TabIndex="2">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCourierCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnCourierCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfCourierID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCourier" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblTrackingNo" runat="server" Text="Tracking no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTrackingNo" runat="server" TabIndex="3"
                                AutoPostBack="false">
                            </telerik:RadTextBox>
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
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbGroupBy" runat="server" OnSelectedIndexChanged="cmbGroupBy_SelectedIndexChanged"
                                AutoPostBack="true" TabIndex="4">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOrderBy" runat="server" Text="Order by"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOrderBy" runat="server" TabIndex="5">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged" TextAlign="Right"
                                TabIndex="6" />
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDuration" runat="server" OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged"
                                AutoPostBack="true" TabIndex="6">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                Text="Custom range" OnCheckedChanged="optDurationOption_CheckedChanged" TextAlign="Right"
                                TabIndex="7" />
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="PAGES_DTP" TabIndex="8">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblAND" runat="server" Text="And"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="PAGES_DTP" TabIndex="9">
                            </telerik:RadDatePicker>
                            <%--  <asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpEndingDate"
                                ControlToCompare="dtpStartingDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Operator="GreaterThan"></asp:CompareValidator>--%>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label2" runat="server" Text="Search Criteria" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSeachCriteria" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_3">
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
                            <asp:Label ID="lblCustomerArea" runat="server" Text="Customer area"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerAreaCode" runat="server" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="7" OnTextChanged="txtCustomerAreaCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerAreaCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnCustomerAreaCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfCustomerAreaID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerArea" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td colspan="11">
                            <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="8" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label1" runat="server" Text="Customer" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlCustomerInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdCustomerInformation" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdCustomerInformation_PreRender" AllowMultiRowEdit="true" Height="300px"
                                TabIndex="12">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdCustomerInformation_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdCustomerInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Customer Code"
                                            DataType="System.String" HeaderStyle-Width="500px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Customer"
                                            DataType="System.String" HeaderStyle-Width="500px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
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
                        OnClick="btnPrint_Click" Width="45px" ValidationGroup="SavingValidation" CommandName="Print"
                        TabIndex="13" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="14" />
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
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
