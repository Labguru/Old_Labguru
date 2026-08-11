<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_HR_TPerformanceBonus_Report.aspx.cs"
    Inherits="DentaSoft.Reports.pg_HR_TPerformanceBonus_Report" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnGetDetail") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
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
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdPerformanceBonusReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerformanceBonusReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDeliveryBoyEMP">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReportType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPerformanceBonusReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="REPORT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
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
                        <asp:Label ID="lblReportType" runat="server" Text="Report Type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="HR_Combo" ID="cmbReportType" runat="server" TabIndex="1">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                <telerik:RadComboBoxItem Value="1" Text="Units" />
                                <telerik:RadComboBoxItem Value="2" Text="Attendance" Visible="false" />
                                <telerik:RadComboBoxItem Value="3" Text="Deduction" Visible="false" />
                                <telerik:RadComboBoxItem Value="4" Text="Earning" Visible="false" />
                                <telerik:RadComboBoxItem Value="5" Text="Advance" Visible="false" />
                                <telerik:RadComboBoxItem Value="6" Text="Loan" Visible="false" />
                                <telerik:RadComboBoxItem Value="7" Text="TDS" Visible="false" />
                                <telerik:RadComboBoxItem Value="8" Text="Holiday List" Visible="false" />
                                <telerik:RadComboBoxItem Value="9" Text="ESIC Register" Visible="false" />
                                <telerik:RadComboBoxItem Value="10" Text="PF Register" Visible="false"/>
                                <telerik:RadComboBoxItem Value="11" Text="Travelling Allowance" Visible="false" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>

                </tr>
                <tr>

                    <td>
                        <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" runat="server"
                            OnTextChanged="txtEmployeeCode_TextChanged" AutoPostBack="true" TabIndex="2"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnDeliveryBoyEMP" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnDeliveryBoyEMP_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfEmplyeeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="HR_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDepartmentCode" TabIndex="4" OnTextChanged="txtDepartmentCode_TextChanged"
                            AutoPostBack="true" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnDepartment" runat="server" OnClick="imgbtnDepartment_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtDepartment" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                            TabIndex="3" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="HR_Text_ReadOnly"
                            AutoCompleteType="Disabled" TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                    </td>
                    <td style="display:none;">
                        <asp:Label ID="lblMonth" runat="server" Text="Month " Visible="false"></asp:Label>
                    </td>
                    <td style="display:none;">
                        <telerik:RadComboBox SkinID="HR_Combo_Without_Width" ID="cmbMonth" runat="server" TabIndex="5" Width="150px"
                            HighlightTemplatedItems="true">
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkSelectMonth" runat="server" AutoPostBack="false" Text='<%# Eval("Name")%>' Visible="false" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
                                            <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Month")%>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblYear" runat="server" Text='<%# Eval("Year")%>' Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </telerik:RadComboBox>
                    </td>
                    <td style="display:none;">
                        <asp:Label ID="lblYear" runat="server" Text="Year "></asp:Label>
                    </td>
                    <td style="display:none">
                        <telerik:RadComboBox SkinID="HR_Combo_Without_Width" ID="cmbYear" runat="server" TabIndex="6" Width="150px"
                            HighlightTemplatedItems="true">
                        </telerik:RadComboBox>
                    </td>
                    <td >
                        <asp:Label ID="lblForm" runat="server" Text="From Date"></asp:Label>
                    </td>
                    <td >
                        <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="HR_DTP"
                            TabIndex="7">
                        </telerik:RadDatePicker>
                    </td>
                    <td >
                        <asp:Label ID="lblTo" runat="server" Text="To Date"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="HR_DTP" TabIndex="8">
                        </telerik:RadDatePicker>
                    </td>
                </tr>
                <tr>
                     <td> 
                        <asp:Label ID="lblCategory" runat="server" Text="Category" Visible="false" ></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="HR_Combo" ID="cmbCategory" runat="server" TabIndex="2" Visible="false">
                        </telerik:RadComboBox>
                    </td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>

                    <td style="display: none;">
                        <asp:CheckBox ID="chkShowAbsent" runat="server" Text="Show Absent Only" TabIndex="9"></asp:CheckBox>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkExport" runat="server" Text="Export Directly" TabIndex="9"></asp:CheckBox>
                    </td>
                    <td>
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_Blue" Text="Get Detail"
                            TabIndex="10" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail"  AutoPostBack="true"/>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />
                    <telerik:RadGrid ID="grdPerformanceBonusReport" runat="server" OnPreRender="grdPerformanceBonusReport_PreRender" HeaderStyle-Width="150px" SkinID="HR_Grid_Report"
                        AllowMultiRowEdit="true" Height="430px" AutoGenerateColumns="true" OnColumnCreated="grdPerformanceBonusReport_ColumnCreated" OnItemCommand="grdPerformanceBonusReport_ItemCommand"
                        OnNeedDataSource="grdPerformanceBonusReport_NeedDataSource" TabIndex="-1" GridLines="Both" AllowPaging="true" PageSize="13" OnPageIndexChanged="grdPerformanceBonusReport_PageIndexChanged"
                        OnItemCreated="grdPerformanceBonusReport_ItemCreated"
                        ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">
                        <ExportSettings ExportOnlyData="true" FileName="Performance Bonus Report">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%" GridLines="Both">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                    runat="server" />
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
                            Width="45px" CommandName="Clear" TabIndex="11" Visible="true" OnClick="btnClear_Click   " />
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
