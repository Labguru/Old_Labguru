<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_M3Shape_Report.aspx.cs"
    Inherits="DentaSoft.Reports.pg_PP_M3Shape_Report" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function OpenPage(varURL, varTransactionNumber) {
                debugger;
                var oWnd = GetRadWindow().get_windowManager().open(varURL + "?TransactionNumber=" + varTransactionNumber, "RadWindow1");
                ClientShow(oWnd);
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grd3ShapeReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grd3ShapeReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltp3Shape" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grd3ShapeEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grd3ShapeEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optCustomRange">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExpandAll">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grd3ShapeReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnExpandAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltp3Shape" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grd3ShapeReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltp3Shape" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grd3ShapeReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltp3Shape" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="3SHAPE DASHBOARD" SkinID="ScreenInformation"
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
                <asp:Panel ID="PnlSearchCriteria" runat="server">
                    <table class="PanelTable" border="0">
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
                                <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="120PX">
                                </telerik:RadComboBox>
                            </td>
                            <td></td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TextAlign="Right" TabIndex="1" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDuration" runat="server"
                                    OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true" Width="120PX"
                                    TabIndex="2">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="From" OnCheckedChanged="optCustomRange_CheckedChanged"
                                    TextAlign="Right" TabIndex="3" />
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>

                            <%--</tr>
                        <tr>--%>
                            <td align="right">
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="8"  OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                            </td>
                            <td>
                                <asp:Button ID="btnExpandAll" CssClass="btn_TurGreen" Text="Expand All" OnClick="btnExpandAll_Click"
                                     runat="server" TabIndex="9" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />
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
                            <td colspan="8">

                                <telerik:RadGrid ID="grd3ShapeReport" runat="server" HeaderStyle-Width="150px" OnPreRender="grd3ShapeReport_PreRender"
                                    AllowMultiRowEdit="true" Height="455px" AutoGenerateColumns="false" Width="100%"
                                    OnNeedDataSource="grd3ShapeReport_NeedDataSource" TabIndex="-1" GridLines="Both"
                                    SkinID="Pages_Grid_ForExport_AutoColumn" AllowFilteringByColumn="false"
                                    AllowPaging="false" PageSize="12" OnPageIndexChanged="grd3ShapeReport_PageIndexChanged" ShowFooter="true"
                                    OnItemCreated="grd3ShapeReport_ItemCreated"
                                    ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-FileName="FinanceReports" ExportSettings-IgnorePaging="true">
                                    <ExportSettings>
                                        <Excel FileExtension="xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <GroupingSettings CaseSensitive="false"></GroupingSettings>
                                    <MasterTableView TableLayout="Fixed" CommandItemDisplay="Top" Width="100%" GroupLoadMode="Client" ShowGroupFooter="true" HierarchyDefaultExpanded="false" GroupsDefaultExpanded="false">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                                 runat="server" OnClick="gridBtnExcel_Click" />
                                        </CommandItemTemplate>
                                        <GroupByExpressions>
                                            <telerik:GridGroupByExpression>
                                                <SelectFields>
                                                    <telerik:GridGroupByField FieldName="Customer" HeaderText="Customer" HeaderValueSeparator=" : "
                                                        FormatString="<strong>{0}</strong>" />
                                                </SelectFields>
                                                <GroupByFields>
                                                    <telerik:GridGroupByField FieldName="Customer" />
                                                </GroupByFields>
                                            </telerik:GridGroupByExpression>
                                        </GroupByExpressions>
                                        <Columns>
                                            <telerik:GridNumericColumn DataField="ShapeProductCategorySetupID" UniqueName="ShapeProductCategorySetupID" HeaderText="CustomerID"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Int32" Visible="false">
                                            </telerik:GridNumericColumn>

                                            <telerik:GridBoundColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Int32" Visible="false">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="CategoryCode" UniqueName="CategoryCode" HeaderText="Category Code"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="Category" UniqueName="Category" HeaderText="Category"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="MonthTargetUnits" UniqueName="MonthTargetUnits" HeaderText="Month Target Units" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                                HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Int32" Aggregate="sum" FooterText=" " FooterStyle-HorizontalAlign="Right" />

                                            <telerik:GridBoundColumn DataField="TenureYear" UniqueName="TenureYear" HeaderText="Tenure Month" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                                HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Int32" Aggregate="sum" FooterText=" " FooterStyle-HorizontalAlign="Right" />

                                            <telerik:GridBoundColumn DataField="TargetUnits" UniqueName="TargetUnits" HeaderText="Target Units" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                                HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Int32" Aggregate="sum" FooterText=" " FooterStyle-HorizontalAlign="Right" />

                                            <%--<telerik:GridBoundColumn DataField="UnitSold" UniqueName="UnitSold" HeaderText="Sold Units" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                                HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Int32" Aggregate="sum" FooterText=" " FooterStyle-HorizontalAlign="Right" />--%>

                                            <%-- <telerik:GridBoundColumn DataField="Closingstock" UniqueName="Closingstock" HeaderText="Closing stock" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                                HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Int32" Aggregate="sum" FooterText=" " FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:00}" />--%>

                                            <telerik:GridTemplateColumn UniqueName="UnitSold" HeaderStyle-Width="70px" HeaderText="Sold Units"
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" 
                                                DataType="System.Int32"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnviewJobDetail" runat="server" Text='<%# Eval("UnitSold")%>' ToolTip="Click here to Open Sold Units Data"
                                                        OnClick="lnkbtnviewJobDetail_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                                <FooterTemplate />
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="Closingstock" UniqueName="Closingstock" HeaderText="Closing Units" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                                HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Int32" Aggregate="sum" FooterText=" " FooterStyle-HorizontalAlign="Right" />

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                    <GroupingSettings RetainGroupFootersVisibility="true"></GroupingSettings>
                                </telerik:RadGrid>



                                <telerik:RadToolTip ID="tltp3Shape" Position="TopCenter" Animation="Resize" runat="server"
                                    IsClientID="true" ManualClose="true" Skin="Web20" Width="980px" Height="420px"
                                    ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                                    <asp:Label ID="lbltooltip" runat="server" Text="Monthly 3Shape Invoice Details:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>

                                    <table class="PanelTable" border="0">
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
                                            <td colspan="8">
                                                <telerik:RadGrid ID="grd3ShapeEffect" runat="server" HeaderStyle-Width="150px" OnPreRender="grd3ShapeEffect_PreRender"
                                                    AllowMultiRowEdit="true" Height="600px" AutoGenerateColumns="false" Width="800px"
                                                    OnNeedDataSource="grd3ShapeEffect_NeedDataSource" TabIndex="-1" GridLines="Both" ShowFooter="false"
                                                    SkinID="Pages_Grid_Without_Height_AutoResizeFalse" AllowFilteringByColumn="false"
                                                   OnItemCreated="grd3ShapeEffect_ItemCreated"
                                                    ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-FileName="FinanceReports" ExportSettings-IgnorePaging="true">
                                                    <ExportSettings>
                                                        <Excel FileExtension="xls" />
                                                        <Pdf PageTitle="Report" Title="Report" />
                                                    </ExportSettings>
                                                    <GroupingSettings CaseSensitive="false"></GroupingSettings>
                                                    <MasterTableView TableLayout="Fixed" CommandItemDisplay="Top" Width="100%" GroupLoadMode="Client" ShowGroupFooter="true" HierarchyDefaultExpanded="false" GroupsDefaultExpanded="false">
                                                        <CommandItemTemplate>
                                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                                                 runat="server" OnClick="gridBtnExcel1_Click" />
                                                        </CommandItemTemplate>
                                                        <GroupByExpressions>
                                                            <telerik:GridGroupByExpression>
                                                                <SelectFields>
                                                                    <telerik:GridGroupByField FieldName="Month" HeaderText="Month" HeaderValueSeparator=" : "
                                                                        FormatString="<strong>{0}</strong>" />
                                                                    <telerik:GridGroupByField FieldName="Year" HeaderText="Year" HeaderValueSeparator=" : "
                                                                        FormatString="<strong>{0}</strong>" />
                                                                </SelectFields>
                                                                <GroupByFields>
                                                                    <telerik:GridGroupByField FieldName="Year" SortOrder="Ascending" />
                                                                    <telerik:GridGroupByField FieldName="Month" SortOrder="Ascending" />
                                                                </GroupByFields>
                                                            </telerik:GridGroupByExpression>
                                                        </GroupByExpressions>
                                                        <Columns>
                                                            <telerik:GridBoundColumn DataField="ImpressionNo" UniqueName="ImpressionNo" HeaderText="Imp. No." ReadOnly="true"
                                                                DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />

                                                            <telerik:GridBoundColumn DataField="ChallanDate" UniqueName="ChallanDate"
                                                                ReadOnly="true" HeaderText="Date of Challan" DataFormatString="{0:dd-MM-yyyy}" DataType="System.String" HeaderStyle-Width="100px"
                                                                HeaderStyle-Font-Italic="true" />

                                                            <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Product Code" ReadOnly="true"
                                                                DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />

                                                            <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product" ReadOnly="true"
                                                                DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />

                                                            <%--<telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units" ReadOnly="true"
                                                                DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" Aggregate="count" FooterStyle-HorizontalAlign="Right" />--%>

                                                            <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                                                HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Int32" Aggregate="sum" FooterText="Sum : " FooterStyle-HorizontalAlign="Right" />

                                                        </Columns>
                                                    </MasterTableView>
                                                    <ClientSettings AllowKeyboardNavigation="true">
                                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                            UseStaticHeaders="true" />
                                                        <KeyboardNavigationSettings FocusKey="G" />
                                                    </ClientSettings>
                                                    <GroupingSettings RetainGroupFootersVisibility="true"></GroupingSettings>
                                                </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadToolTip>
                            </td>
                        </tr>
                    </table>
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
                            Width="45px" CommandName="Clear" TabIndex="15" Visible="true" OnClick="btnClear_Click   " />
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
