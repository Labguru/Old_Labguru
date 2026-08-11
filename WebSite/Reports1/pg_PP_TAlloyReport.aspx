<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_TAlloyReport.aspx.cs"
    Inherits="DentaSoft.Reports.pg_PP_TAlloyReport" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1) 
                    ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_LinkReport(varItem, varItemID, varFromDate, varToDate, OUID, varFlag) {
                var oWnd = radopen("../Reports1/pg_PP_TAlloyReport_Link.aspx?Item=" + varItem + "&ItemID=" + varItemID + "&From=" + varFromDate + "&To=" + varToDate + "&OUID=" + OUID + "&Flag=" + varFlag, "RadWindow1");
                oWnd.Center();
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmCustomerStatement" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdStockSummary">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdStockSummary" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optCustomRange">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAlloyCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlloyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlStockSummary" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlStockSummary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlStockSummary" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExpandAll">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlStockSummary" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <%--<td align="left">
                    <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Pages_Combo_WithoutWidth"
                        Width="180PX">
                    </telerik:RadComboBox>
                </td>--%>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ALLOY REPORT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="PnlSearchCriteria" runat="server">
            <table class="PanelTable_1" border="0">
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
                        <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOrganizationUnit" runat="server" TabIndex="2">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblAlloy" runat="server" Text="Alloy"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtAlloyCode" runat="server" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtAlloyCode_TextChanged" SkinID="Pages_Text_Mid" TabIndex="1">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnAlloy" runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnAlloy_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfAlloyID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtAlloy" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                            TextAlign="Right" TabIndex="5" />
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Pages_Combo_Mid" ID="cmbDuration" runat="server"
                            OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true"
                            TabIndex="6">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="Custom range from" OnCheckedChanged="optCustomRange_CheckedChanged"
                            TextAlign="Right" TabIndex="7" />
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                            TabIndex="8">
                        </telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="9">
                        </telerik:RadDatePicker>
                    </td>
                    <td align="center">
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                            TabIndex="15" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlStockSummary" runat="server">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label1" runat="server" Text="Alloy Summary" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <br />
                    <asp:Button ID="btnExpandAll" CssClass="Button" Text="Expand All" OnClick="btnExpandAll_Click"
                        Style="color: Green; display: none;" runat="server" />
                    <asp:CheckBox ID="chkExport" runat="server" Text="Export To Excel Directly" Visible="false" />
                    <telerik:RadGrid ID="grdStockSummary" runat="server" OnPreRender="grdStockSummary_PreRender"
                        Height="400px" SkinID="Pages_Grid_ForExport"
                        OnNeedDataSource="grdStockSummary_NeedDataSource" OnItemDataBound="grdStockSummary_ItemDataBound"
                        OnExcelExportCellFormatting="grdStockSummary_ExcelExportCellFormatting"
                        TabIndex="-1" ItemStyle-BorderStyle="Solid"
                        AllowPaging="true" PageSize="10" OnPageIndexChanged="grdStockSummary_PageIndexChanged">
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="True"
                                SaveScrollPosition="True" />
                        </ClientSettings>
                        <ExportSettings Excel-Format="Html" ExportOnlyData="false" FileName="StockSummary" IgnorePaging="true">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" GroupsDefaultExpanded="false"
                            GroupLoadMode="Client" ShowGroupFooter="false" ShowFooter="true">
                            <Columns>

                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="400px" DataType="System.String" HeaderText="Alloy Details" UniqueName="AlloyDetails">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%; vertical-align: top;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold; width: 100%" colspan="6">
                                                    <asp:Label ID="lblHeaderID" runat="server" Style="color: #ffffff;" Text="Alloy Details"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="6">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 17%; text-align: center;" colspan="2">
                                                    <asp:Label ID="lblCCode" runat="server" Style="color: #ffffff;" Text="Code"></asp:Label>
                                                </td>
                                                <td style="width: 63%; text-align: center;" colspan="4">
                                                    <asp:Label ID="lblCDescription" runat="server" Style="color: #ffffff;" Text="Description"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate >
                                        <table border="1" style="width: 100%;">
                                             <tr>
                                                <td colspan="6">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left; width: 17px;" colspan="2">
                                                    <asp:Label ID="lblCode" runat="server" Text=' <%# Eval("AlloyCode") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: left; width: 80px;" colspan="4">
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Alloy") %>'></asp:Label>
                                                </td>
                                            </tr>
                                             <tr>
                                                <td colspan="6">&nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="170px" DataType="System.Int32" HeaderText="Opening Stock"
                                    UniqueName="OS">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblHeaderOB" runat="server" Style="color: #ffffff;" Text="Opening Stock"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;" colspan="3">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center;" colspan="3">
                                                    <asp:Label ID="lblCOBQuantity" runat="server" Style="color: #ffffff;" Text="Quantity"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center;" colspan="3">
                                                    <asp:LinkButton ID="lnkbtnOpening" runat="server" Text='<%# Eval("OpeningStockUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOpening_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOpening" runat="server" Visible="false"
                                                        Text='<%# Eval("OpeningStockUnits", "{0:n}") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 95%;">
                                            <tr>
                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label26" runat="server" Text="Total:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOBTValue" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="600px" DataType="System.String" HeaderText="Inwards"
                                    UniqueName="Inwards">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="9">
                                                    <asp:Label ID="lblHeaderI" Style="color: #ffffff;" runat="server" Text="Inwards"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label7" Style="color: #ffffff;" runat="server" Text="Stock In"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblIPurchase" Style="color: #ffffff;" runat="server" Text="Repeat Case"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblISaleReturn" Style="color: #ffffff;" runat="server" Text="Stock Return"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center;" colspan="3">
                                                    <asp:Label ID="lblIStockInQuantity" Style="color: #ffffff;" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;" colspan="3">
                                                    <asp:Label ID="lblRepeatCaseQuantity" Style="color: #ffffff;" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;" colspan="3">
                                                    <asp:Label ID="lblIStockReturnQuantity" Style="color: #ffffff;" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center;" colspan="3">
                                                    <asp:LinkButton ID="lnkbtnStockInUnits" runat="server" Text='<%# Eval("StockInUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnStockInUnits_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardOpeningStockUnits" runat="server" Text='<%# Eval("StockInUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;" colspan="3">
                                                    <asp:LinkButton ID="lnkbtnRepeatCaseUnits" runat="server" Text='<%# Eval("RepeatCaseUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnRepeatCaseUnits_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInward" runat="server" Text='<%# Eval("RepeatCaseUnits", "{0:n}") %>' Visible="false"></asp:Label>

                                                    <asp:HiddenField ID="hdfGridAlloyID" runat="server" Value='<%# Eval("AlloyID")%>' />
                                                    <asp:HiddenField ID="hdfOUID" runat="server" Value='<%# Eval("OrganizationUnitID")%>' />
                                                </td>
                                                <td style="text-align: center;" colspan="3">
                                                    <asp:LinkButton ID="lnkbtnSaleReturn" runat="server" Text='<%# Eval("StockReturnUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnSaleReturn_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardSaleReturnUnits" runat="server" Text='<%# Eval("StockReturnUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 95%;">
                                            <tr>
                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="lblINTOPENINGTOTAL" runat="server" Text="Total:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTOPENINGVALUE" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label20" runat="server" Text="Total:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTValue" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="lblINTSRTotal" runat="server" Text="Total:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTSRValue" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="400px" DataType="System.String" HeaderText="Outwards"
                                    UniqueName="Outwards">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="6">
                                                    <asp:Label ID="lblHeaderO" Style="color: #ffffff;" runat="server" Text="Outwards"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label2" Style="color: #ffffff;" runat="server" Text="Use"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label3" Style="color: #ffffff;" runat="server" Text="Waste"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center;" colspan="3">
                                                    <asp:Label ID="lblUseQuantity" Style="color: #ffffff;" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;" colspan="3">
                                                    <asp:Label ID="lblWasteQuantity" Style="color: #ffffff;" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center;" colspan="3">
                                                    <asp:LinkButton ID="lnkbtnOutward" runat="server" Text='<%# Eval("UseUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOutward_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutward" runat="server" Text='<%# Eval("UseUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;" colspan="3">
                                                    <asp:LinkButton ID="lnkbtnOutwardWaste" runat="server" Text='<%# Eval("WasteUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOutwardDirectSale_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutwardDirectSale" runat="server" Text='<%# Eval("WasteUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label21" runat="server" Text="Total:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblUseValue" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label22" runat="server" Text="Total:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOUTValueWaste" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="170px" DataType="System.String" HeaderText=""
                                    UniqueName="ST">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblHeaderCB" Style="color: #ffffff;" runat="server" Text="Available"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;" colspan="3">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center;" colspan="3">
                                                    <asp:Label ID="lblCCBQuantity" Style="color: #ffffff;" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center;" colspan="3">
                                                    <asp:LinkButton ID="lnkbtnAvailableUnits" runat="server" Text='<%# Eval("AvailableUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnAvailableUnits_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblClosing" runat="server" Text='<%# Eval("AvailableUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 95%;">
                                            <tr>
                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label24" runat="server" Text="Total:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblAvailableTValue" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                    Style="color: Green" runat="server" />
                                <asp:Button ID="gridBtnWord" CommandName="ExportToWord" CssClass="Button" Text="Export to Word" Visible="false"
                                    Style="color: Green" runat="server" />

                            </CommandItemTemplate>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Print" TabIndex="11"
                            Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="12" Visible="true" OnClick="btnClear_Click   " />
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
