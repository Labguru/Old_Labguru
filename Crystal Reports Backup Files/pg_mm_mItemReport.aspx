<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_mItemReport.aspx.cs"
    Inherits="DentaSoft.Reports.pg_mm_mItemReport" Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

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
                    (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1) ||
                    (eventArgs.EventTarget.indexOf("btnGetDetail") != -1)
                    ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_LinkReport(varItem, varItemID, varFromDate, varToDate, OUID, varFlag) {
                var oWnd = radopen("../Reports1/pg_mm_mItemReport_Link.aspx?Item=" + varItem + "&ItemID=" + varItemID + "&From=" + varFromDate + "&To=" + varToDate + "&OUID=" + OUID + "&Flag=" + varFlag, "RadWindow1");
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
                <telerik:AjaxSetting AjaxControlID="txtItemCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="imgbtnItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="imgbtnItemCategory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtItemTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--  <telerik:AjaxSetting AjaxControlID="imgbtnItemType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtItemGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="imgbtnItemGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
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
                <telerik:AjaxSetting AjaxControlID="cmbShowColumns">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdStockSummary" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnItemImage">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdStockSummary" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td align="left">
                    <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Logistic_Combo_Without_Width"
                        Width="180PX">
                    </telerik:RadComboBox>
                </td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ITEM STOCK REPORT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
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
                <tr style="display: none">
                    <td>
                        <asp:Label ID="lblReportType" runat="server" Text="Report Type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbReportType" runat="server"
                            TabIndex="1">
                        </telerik:RadComboBox>
                    </td>

                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemsType" runat="server" Text="Type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbItemstype" runat="server" AutoPostBack="true" SkinID="Logistic_Combo" TabIndex="3">
                            <Items>
                                <telerik:RadComboBoxItem Selected="true" Text="Stock Item" Value="1" />
                                <telerik:RadComboBoxItem Text="Asset" Value="2" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblOwnName" runat="server" Text="Own Name"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtOwnName" runat="server" AutoCompleteType="Disabled"
                            TabIndex="2">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="Label3" runat="server" Text="Show Columns"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbShowColumns" runat="server" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="cmbShowColumns_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Value="6" Text="All" />
                                <telerik:RadComboBoxItem Value="1" Text="Opening" />
                                <telerik:RadComboBoxItem Value="2" Text="Inwards" />
                                <telerik:RadComboBoxItem Value="3" Text="Outwards" />
                                <telerik:RadComboBoxItem Value="4" Text="Closing" />
                                <telerik:RadComboBoxItem Value="5" Text="Opening/Closing" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkIncludeZero" runat="server" Text="Exclude Zero Qty Items" Checked="false" />
                    </td>
                    <td>
                        <asp:CheckBox ID="chkShowDeactiveItem" runat="server" Text="Show Deactived Items" Checked="false" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtItemCode" runat="server" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged" SkinID="Logistic_Text_Mid" TabIndex="1">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnItem" runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnItem_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfItemID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItem" runat="server" SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItemType" runat="server" Text="Item type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtItemTypeCode" runat="server" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged" SkinID="Logistic_Text_Mid" TabIndex="2">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnItemType" runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnItemType_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:CheckBox ID="chkShowGroupTotal" runat="server" Text="Show Group Total" Visible="false" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemGroup" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCode" TabIndex="4"
                            AutoPostBack="true" OnTextChanged="txtItemGroupCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroup" runat="server" OnClick="imgbtnItemGroup_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemGroupID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemGroup" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItemCategory" runat="server" Text="Item category"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCode" TabIndex="5"
                            AutoPostBack="true" OnTextChanged="txtItemCategoryCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategory" runat="server" OnClick="imgbtnItemCategory_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemCategoryID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemCategory" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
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
                        <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbDuration" runat="server"
                            OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true"
                            TabIndex="7">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="Custom range from" OnCheckedChanged="optCustomRange_CheckedChanged"
                            TextAlign="Right" TabIndex="8" />
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Logistic_DTP"
                            TabIndex="8">
                        </telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                    </td>
                    <td>

                        <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Logistic_DTP" TabIndex="9">
                        </telerik:RadDatePicker>
                    </td>

                    <td align="center">
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_LightBlue" Text="Get Detail"
                            TabIndex="15" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                    </td>

                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlStockSummary" runat="server">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label1" runat="server" Text="Stock Summary" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <br />
                    <asp:Button ID="btnExpandAll" CssClass="Button" Text="Expand All" OnClick="btnExpandAll_Click"
                        Style="color: Green; display: none;" runat="server" />
                    <asp:CheckBox ID="chkExport" runat="server" Text="Export To Excel Directly" />
                    <telerik:RadGrid ID="grdStockSummary" runat="server" OnPreRender="grdStockSummary_PreRender"
                        Height="400px" SkinID="Logistic_Grid_StockReport"
                        OnNeedDataSource="grdStockSummary_NeedDataSource" OnItemDataBound="grdStockSummary_ItemDataBound"
                        OnExcelExportCellFormatting="grdStockSummary_ExcelExportCellFormatting"
                        TabIndex="-1" ItemStyle-BorderStyle="Solid"
                        AllowPaging="true" PageSize="10" OnPageIndexChanged="grdStockSummary_PageIndexChanged"
                        Onitemcreated="grdStockSummary_ItemCreated">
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
                            <%-- <GroupByExpressions>
                                <telerik:GridGroupByExpression>
                                    <SelectFields>
                                        <telerik:GridGroupByField FieldName="ItemGroup" HeaderText="Item Group" HeaderValueSeparator=" : "
                                            FormatString="<strong>{0}</strong>" />
                                    </SelectFields>
                                    <GroupByFields>
                                        <telerik:GridGroupByField FieldName="ItemGroupCode" SortOrder="Ascending" />
                                    </GroupByFields>
                                </telerik:GridGroupByExpression>

                            </GroupByExpressions>--%>

                            <Columns>

                                <%--<telerik:GridTemplateColumn HeaderStyle-Width="80px" DataType="System.String" HeaderText="OU">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold; width: 100%" colspan="6">
                                                    <asp:Label ID="lblHeaderID1" runat="server" Text="OU"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="6">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>

                                                <td style="width: 63%; text-align: center;" colspan="5">
                                                    <asp:Label ID="lblCDescription1" runat="server" Text="Description"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>

                                                <td style="text-align: left; width: 80px;" colspan="5">
                                                    <asp:Label ID="lblDescription33" runat="server" Text='<%# Eval("OU") %>'></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>--%>
                                <telerik:GridTemplateColumn HeaderStyle-Width="70px" HeaderText="Item Image" DataField="ItemImage"
                                    UniqueName="ItemImage" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <a href='<%# Eval("ItemImage")%>' target="_blank" runat="server" id="Myimg" style="color: blue;">Image</a>
                                        <asp:HiddenField ID="ItemImage" runat="server" Value='<%# Eval("ItemImage")%>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn HeaderStyle-Font-Bold="true" DataField="OU" UniqueName="OU" HeaderText="OU" HeaderStyle-VerticalAlign="Middle"
                                    HeaderStyle-Width="100px">
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn HeaderStyle-Font-Bold="true" DataField="ItemGroup" UniqueName="ItemGroup" HeaderText="Item Group" HeaderStyle-VerticalAlign="Middle"
                                    HeaderStyle-Width="100px">
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="200px" DataType="System.String" HeaderText="Item Details">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%; vertical-align: top;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold; width: 100%" colspan="6">
                                                    <asp:Label ID="lblHeaderID" runat="server" Text="Item Details"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="6">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 17%; text-align: center;">
                                                    <asp:Label ID="lblCCode" runat="server" Text="Code"></asp:Label>
                                                </td>
                                                <td style="width: 63%; text-align: center;" colspan="4">
                                                    <asp:Label ID="lblCDescription" runat="server" Text="Description"></asp:Label>
                                                </td>
                                                <td style="width: 20%; text-align: center;">
                                                    <asp:Label ID="lblCUOM" runat="server" Text="UOM"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: left; width: 17px;">
                                                    <asp:Label ID="lblCode" runat="server" Text=' <%# Eval("itemCode") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: left; width: 80px;" colspan="4">
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("item") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: left; width: 13px;">
                                                    <asp:Label ID="lblUOM" runat="server" Text='<%# Eval("GroupUOM") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="170px" DataType="System.Int32" HeaderText="Opening Balance"
                                    UniqueName="OB">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblHeaderOB" runat="server" Text="Opening Balance"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;" colspan="3">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblCOBQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblCOBRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblCOBValue" runat="server" Text="Value"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnOpening" runat="server" Text='<%# Eval("OpeningUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOpening_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOpening" runat="server" Visible="false"
                                                        Text='<%# Eval("OpeningUnits", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOBRate" runat="server" Text='<%# Eval("ItemCost", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOBValue" runat="server"
                                                        Text='<%# Eval("OpeningValue", "{0:n}") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 95%;">
                                            <tr>
                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label26" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblOBTValue" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="1200px" DataType="System.String" HeaderText="Inwards"
                                    UniqueName="Inwards">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="33">
                                                    <asp:Label ID="lblHeaderI" runat="server" Text="Inwards"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label7" runat="server" Text="Opening"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblIPurchase" runat="server" Text="Purchase"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblISaleReturn" runat="server" Text="Sale Return"></asp:Label>
                                                </td>

                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblIStockReceiptInTransit" runat="server" Text="Stock Receipt In-Transit"></asp:Label>
                                                </td>

                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblITransferReceipt" runat="server" Text="Stock Receipt"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblNewKit" runat="server" Text="New Kit"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblConsumReturn" runat="server" Text="Consumption Return"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblAssetMovementInwards" runat="server" Text="Asset Return"></asp:Label>
                                                </td>

                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblInwordOpenKitItem" runat="server" Text="Open Kit Item"></asp:Label>
                                                </td>

                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblInwardProduceItem" runat="server" Text="Produce Item"></asp:Label>
                                                </td>

                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblInwardItemKitReturn" runat="server" Text="Item Kit Return"></asp:Label>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblIOpeningQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblIOpeningRate" runat="server" Text="Avg. Rate" Visible="true"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblIOpeningValue" runat="server" Text="Value" Visible="true"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblCIQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblCIRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblIBValue" runat="server" Text="Value"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblISaleReturnQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblISaleReturnRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblISaleReturnValue" runat="server" Text="Value"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblITransferReceiptInTransitQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblITransferReceiptInTransitRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblITransferReceiptInTransitValue" runat="server" Text="Value"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblITransferReceiptQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblITransferReceiptRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblITransferReceiptValue" runat="server" Text="Value"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblINewKitQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblINewKittRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblINewKitValue" runat="server" Text="Value"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblIConsumReturnQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblIConsumReturnRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblIConsumReturnValue" runat="server" Text="Value"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblAssetMovementStockInward" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblAssetMovementRateInward" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lbllAssetMovementValueInward" runat="server" Text="Value"></asp:Label>
                                                </td>



                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblIInwordOpenKitItemQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblIInwordOpenKitItemRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblIInwordOpenKitItemValue" runat="server" Text="Value"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblInwardProduceItemQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblInwardProduceItemRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblInwardProduceItemValue" runat="server" Text="Value"></asp:Label>
                                                </td>



                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblInwardItemKitReturnQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblInwardItemKitReturnRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblInwardItemKitReturnValue" runat="server" Text="Value"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnIOpening" runat="server" Text='<%# Eval("InwardOpeningUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnIOpening_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardOpeningUnits" runat="server" Text='<%# Eval("InwardOpeningUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardOpeningRate" runat="server" Text='<%# Eval("InwardOpeningRate", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardOpeningValue" runat="server" Text='<%# Eval("InwardOpeningValue", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>

                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnInward" runat="server" Text='<%# Eval("InvardUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnInward_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInward" runat="server" Text='<%# Eval("InvardUnits", "{0:n}") %>' Visible="false"></asp:Label>

                                                    <asp:HiddenField ID="hdfGridItemID" runat="server" Value='<%# Eval("ItemID")%>' />
                                                    <asp:HiddenField ID="hdfOUID" runat="server" Value='<%# Eval("OrganizationUnitID")%>' />
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblIRate" runat="server" Text='<%# Eval("InvardRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblIValue" runat="server" Text='<%# Eval("InvardValue", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnSaleReturn" runat="server" Text='<%# Eval("InwardSaleReturnUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnSaleReturn_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardSaleReturnUnits" runat="server" Text='<%# Eval("InwardSaleReturnUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardSaleReturnRate" runat="server" Text='<%# Eval("InwardSaleReturnRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardSaleReturnValue" runat="server" Text='<%# Eval("InwardSaleReturnValue", "{0:n}") %>'></asp:Label>
                                                </td>


                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnTransferReceiptInTransit" runat="server" Text='<%# Eval("InwardTransferReceiptInTransitUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnTransferIntransitReceipt_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardTransferReceiptInTransitUnits" runat="server" Text='<%# Eval("InwardTransferReceiptInTransitUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardTransferReceiptInTransitRate" runat="server" Text='<%# Eval("InwardTransferReceiptInTransitRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardTransferReceiptInTransitValue" runat="server" Text='<%# Eval("InwardTransferReceiptInTransitValue", "{0:n}") %>'></asp:Label>
                                                </td>


                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnTransferReceipt" runat="server" Text='<%# Eval("InwardTransferReceiptUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnTransferReceipt_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardTransferReceiptUnits" runat="server" Text='<%# Eval("InwardTransferReceiptUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardTransferReceiptRate" runat="server" Text='<%# Eval("InwardTransferReceiptRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardTransferReceiptValue" runat="server" Text='<%# Eval("InwardTransferReceiptValue", "{0:n}") %>'></asp:Label>
                                                </td>



                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnNewKit" runat="server" Text='<%# Eval("InwardNewKitUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnNewKit_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardNewKitUnits" runat="server" Text='<%# Eval("InwardNewKitUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardNewKitRate" runat="server" Text='<%# Eval("InwardNewKitRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardNewKitValue" runat="server" Text='<%# Eval("InwardNewKitValue", "{0:n}") %>'></asp:Label>
                                                </td>


                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnConsumReturn" runat="server" Text='<%# Eval("InwardConsumReturnUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnConsumReturn_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardConsumReturnUnits" runat="server" Text='<%# Eval("InwardConsumReturnUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardConsumReturnRate" runat="server" Text='<%# Eval("InwardConsumReturnRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblInwardConsumReturnValue" runat="server" Text='<%# Eval("InwardConsumReturnValue", "{0:n}") %>'></asp:Label>
                                                </td>



                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkAssetMovementStockInward" runat="server" Text='<%# Eval("AssetMovementUnitsInward") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkAssetMovementStockInward_Click"></asp:LinkButton>
                                                    <asp:Label ID="Label23" runat="server" Text='<%# Eval("AssetMovementUnitsInward", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label25" runat="server" Text='<%# Eval("AssetMovementRateInward", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label27" runat="server" Text='<%# Eval("AssetMovementValueInward", "{0:n}") %>'></asp:Label>
                                                </td>



                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="LinkButton1" runat="server" Text='<%# Eval("InwardOpenKitItemUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOpenKitItem_Click"></asp:LinkButton>
                                                    <asp:Label ID="Label28" runat="server" Text='<%# Eval("InwardOpenKitItemUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label29" runat="server" Text='<%# Eval("InwardOpenKitItemRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label30" runat="server" Text='<%# Eval("InwardOpenKitItemValue", "{0:n}") %>'></asp:Label>
                                                </td>


                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkInwardProduceItemUnits" runat="server" Text='<%# Eval("InwardProduceItemUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkInwardProduceItemUnits_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardProduceItemUnits" runat="server" Text='<%# Eval("InwardProduceItemUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label37" runat="server" Text='<%# Eval("InwardProduceItemRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label38" runat="server" Text='<%# Eval("InwardProduceItemValue", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkInwardItemKitReturnUnits" runat="server" Text='<%# Eval("InwardItemKitReturnUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkInwardItemKitReturnUnits_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblInwardItemKitReturnUnits" runat="server" Text='<%# Eval("InwardItemKitReturnUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label42" runat="server" Text='<%# Eval("InwardItemKitReturnRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label43" runat="server" Text='<%# Eval("InwardItemKitReturnValue", "{0:n}") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTOPENINGTOTAL" runat="server" Text="T:" Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTOPENINGVALUE" runat="server" Text="" Visible="false"></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label20" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTValue" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTSRTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTSRValue" runat="server" Text=""></asp:Label>
                                                </td>


                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblNTTRINTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTTRITValue" runat="server" Text=""></asp:Label>
                                                </td>


                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblNTTRTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTTRValue" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTNewKitTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTNewKitValue" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTConsumReturnTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTConsumReturnValue" runat="server" Text=""></asp:Label>
                                                </td>


                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblAssetMovementStock" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblAssetMovementValueInward" runat="server" Text=""></asp:Label>
                                                </td>


                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTOpenKitItemTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTOpenKitItemValue" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTProduceItemTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTProduceItemValue" runat="server" Text=""></asp:Label>
                                                </td>

                                                 <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblINTItemKitReturnTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblINTItemKitReturnValue" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>


                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="1200px" DataType="System.String" HeaderText="Outwards"
                                    UniqueName="Outwards">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="30">
                                                    <asp:Label ID="lblHeaderO" runat="server" Text="Outwards"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label2" runat="server" Text="Consumption"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label3" runat="server" Text="Sale"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label9" runat="server" Text="New Kit Generate"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label15" runat="server" Text="Stock Transfer In-Transit"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label4" runat="server" Text="Stock Transfer"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label6" runat="server" Text="Purchase Return"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label8" runat="server" Text="Asset Movement"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label11" runat="server" Text="MISC/Item Scrap Consumption"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label31" runat="server" Text="Open Kit Item"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="Label39" runat="server" Text="Produce Item"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblCOQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblCORate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblOBValue" runat="server" Text="Value"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblCOQuantityDS" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblCORateDS" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblOBValueDS" runat="server" Text="Value"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblGIKQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblGIKRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblGIKValue" runat="server" Text="Value"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblCOQuantityTr" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblCORateTr" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblOBValueTr" runat="server" Text="Value"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblPRQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblPRRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblPRValue" runat="server" Text="Value"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Label16" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="Label17" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="Label18" runat="server" Text="Value"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblSTQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblSTRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblSTValue" runat="server" Text="Value"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Label12" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="Label13" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="Label14" runat="server" Text="Value"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Label32" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="Label33" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="Label34" runat="server" Text="Value"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblOutwardProduceItemQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblOutwardProduceItemRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblOutwardProduceItemValue" runat="server" Text="Value"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnOutward" runat="server" Text='<%# Eval("OutwardUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOutward_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutward" runat="server" Text='<%# Eval("OutwardUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblORate" runat="server" Text='<%# Eval("OutwardRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOValue" runat="server" Text='<%# Eval("OutwardValue", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnOutwardDirectSale" runat="server" Text='<%# Eval("DSUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOutwardDirectSale_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutwardDirectSale" runat="server" Text='<%# Eval("DSUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblORateDS" runat="server" Text='<%# Eval("DSRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOValueDS" runat="server" Text='<%# Eval("DSValue", "{0:n}") %>'></asp:Label>
                                                </td>


                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnOutwardGenerateItemKit" runat="server" Text='<%# Eval("GIKUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOutwardGenerateItemKit_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutwardGenerateItemKit" runat="server" Text='<%# Eval("GIKUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblORateGIK" runat="server" Text='<%# Eval("GIKRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOValueGIK" runat="server" Text='<%# Eval("GIKValue", "{0:n}") %>'></asp:Label>
                                                </td>



                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnTransferInTransit" runat="server" Text='<%# Eval("TRInTransitUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnTransferIntransit_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutwardTrInTransit" runat="server" Text='<%# Eval("TRInTransitUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblORateTrInTransit" runat="server" Text='<%# Eval("TRInTransitRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOValueTrInTransit" runat="server" Text='<%# Eval("TRInTransitValue", "{0:n}") %>'></asp:Label>
                                                </td>



                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnTransfer" runat="server" Text='<%# Eval("TRUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnTransfer_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutwardTr" runat="server" Text='<%# Eval("TRUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblORateTr" runat="server" Text='<%# Eval("TRRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOValueTr" runat="server" Text='<%# Eval("TRValue", "{0:n}") %>'></asp:Label>
                                                </td>


                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnPuchaseReturn" runat="server" Text='<%# Eval("OutwardPurchaseReturnUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnPuchaseReturn_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutwardPurchaseReturnUnits" runat="server" Text='<%# Eval("OutwardPurchaseReturnUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOutwardPurchaseReturnRate" runat="server" Text='<%# Eval("OutwardPurchaseReturnRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOutwardPurchaseReturnValue" runat="server" Text='<%# Eval("OutwardPurchaseReturnValue", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnAssetMovementUnits" runat="server" Text='<%# Eval("AssetMovementUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnAssetMovementUnits_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblAssetMovementUnits" runat="server" Text='<%# Eval("AssetMovementUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblAssetMovementRate" runat="server" Text='<%# Eval("AssetMovementRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblAssetMovementValue" runat="server" Text='<%# Eval("AssetMovementValue", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnMiscOutwardStock" runat="server" Text='<%# Eval("MiscOutwardStock") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnMiscOutwardStock_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblMiscOutwardStock" runat="server" Text='<%# Eval("MiscOutwardStock", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblMiscOutwardRate" runat="server" Text='<%# Eval("MiscOutwardRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblMiscOutwardValue" runat="server" Text='<%# Eval("MiscOutwardValue", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lblOutwardOpenKitItemStock" runat="server" Text='<%# Eval("OutwardOpenKitItemStock") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnOutwardOpenKitItemStock_Click"></asp:LinkButton>
                                                    <asp:Label ID="Label35" runat="server" Text='<%# Eval("OutwardOpenKitItemStock", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOutwardOpenKitItemRate" runat="server" Text='<%# Eval("OutwardOpenKitItemRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblOutwardOpenKitItemValue" runat="server" Text='<%# Eval("OutwardOpenKitItemValue", "{0:n}") %>'></asp:Label>
                                                </td>


                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkOutwardProduceItemUnits" runat="server" Text='<%# Eval("OutwardProduceItemUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkOutwardProduceItemUnits_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblOutwardProduceItemUnits" runat="server" Text='<%# Eval("OutwardProduceItemUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label40" runat="server" Text='<%# Eval("OutwardProduceItemRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="Label41" runat="server" Text='<%# Eval("OutwardProduceItemValue", "{0:n}") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label21" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOUTValue" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label22" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOUTValueDirSale" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label10" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOUTValueGenerateItemKit" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label19" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOUTValueTrInTransit" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="Label5" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOUTValueTr" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="lblPRTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOUTValuePr" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="lblStTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOUTValueST" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="lblTotal" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblMiscellaneousOutward" runat="server" Text=""></asp:Label>
                                                </td>


                                                <td style="font-weight: bold;">
                                                    <asp:Label ID="lblTotalOutwardOpenKitItem" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOutwardOpenKitItem" runat="server" Text=""></asp:Label>
                                                </td>

                                                  <td style="font-weight: bold;">
                                                    <asp:Label ID="lblTotalOutwardProduceItem" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: right; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblOutwardProduceItem" runat="server" Text=""></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>



                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="170px" DataType="System.String" HeaderText="Closing Balance"
                                    UniqueName="CB">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lblHeaderCB" runat="server" Text="Closing Balance"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;" colspan="3">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="lblCCBQuantity" runat="server" Text="Quantity"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblCCBRate" runat="server" Text="Avg. Rate"></asp:Label>
                                                </td>
                                                <td style="width: 100px; text-align: center;">
                                                    <asp:Label ID="lblOCBValue" runat="server" Text="Value"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="lnkbtnClosing" runat="server" Text='<%# Eval("ClosingUnits") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnClosing_Click"></asp:LinkButton>
                                                    <asp:Label ID="lblClosing" runat="server" Text='<%# Eval("ClosingUnits", "{0:n}") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblCBRate" runat="server" Text='<%# Eval("ClosingRate", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblCBValue" runat="server" Text='<%# Eval("ClosingValue", "{0:n}") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 95%;">
                                            <tr>
                                                <td style="font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label24" runat="server" Text="T:"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCBTValue" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                            </Columns>
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                      runat="server" />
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
                                SkinID="MetaCube_vSummary" />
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
