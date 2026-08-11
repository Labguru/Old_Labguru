<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_InvoiceAnalysis.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_InvoiceAnalysis" Theme="DentaSoftSkin"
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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmAcceptFinishJobRegister" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceAnalysis" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlReceivedFinishJobRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSeachCriteria" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceAnalysis" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceAnalysis">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlReceivedFinishJobRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceAnalysis" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplier" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="INDIA / USA INVOICE RECO"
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
                <asp:Panel ID="pnlReceivedFinishJobRegister" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblOu" runat="server" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtOrganizationcode_TextChanged"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnOrganization_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnit" runat="server" />
                            </td>
                        </tr>
                        <%--  <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblGroupby" runat="server" Text="Group by"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbGroupBy" runat="server" OnSelectedIndexChanged="cmbGroupBy_SelectedIndexChanged"
                                AutoPostBack="true" TabIndex="3">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOrderBy" runat="server" Text="Order by"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOrderBy" runat="server" TabIndex="4">
                            </telerik:RadComboBox>
                        </td>
                    </tr>--%>
                        <tr>
                            <td></td>
                            <td>
                                <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged" TextAlign="Right"
                                    TabIndex="5" />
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
                                <%--<asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpEndingDate"
                                ControlToCompare="dtpStartingDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Operator="GreaterThan"></asp:CompareValidator>--%>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="21" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head">

            <asp:Panel ID="pnlInvoiceAnalysis" runat="server">
                <table class="PanelTable">

                    <tr>
                        <td>
                            <asp:Label ID="lblRecordCount" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdInvoiceAnalysis" runat="server"
                                AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" OnColumnCreated="grdInvoiceAnalysis_ColumnCreated"
                                SkinID="Pages_Grid_Without_Height_Export" Height="450px" TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                                AutoGenerateColumns="true" AllowSorting="false" AllowCustomPaging="true" AllowPaging="true" PageSize="14" ShowFooter="false" ExportSettings-ExportOnlyData="true"
                                OnNeedDataSource="grdInvoiceAnalysis_NeedDataSource" OnPageIndexChanged="grdInvoiceAnalysis_PageIndexChanged" HeaderStyle-Width="100">
                                <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Invoice_Analysis" IgnorePaging="true">
                                    <Excel Format="Html" FileExtension="xls" />
                                </ExportSettings>
                                <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                    GroupLoadMode="Client" ShowGroupFooter="true">
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                            Text="Export to Excel" OnClick="gridBtnExcel_Click"/>
                                    </CommandItemTemplate>
                                </MasterTableView>
                                <ClientSettings AllowKeyboardNavigation="true">
                                    <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                        UseStaticHeaders="true" />
                                    <KeyboardNavigationSettings FocusKey="G" />
                                </ClientSettings>
                                <GroupingSettings RetainGroupFootersVisibility="true" />
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
                <table class="OperationButton_Table" border="0">
                    <tr>
                        <td align="right" valign="middle">
                            <asp:Panel ID="pnlOperationButton" runat="server">
                                <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                                    OnClick="btnPrint_Click" Width="45px" ValidationGroup="SavingValidation" CommandName="Print"
                                    TabIndex="10"  Visible="false"/>
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                    OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="11" />
                            </asp:Panel>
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
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
