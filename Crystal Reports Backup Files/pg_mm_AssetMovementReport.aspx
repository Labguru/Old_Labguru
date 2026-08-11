<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_AssetMovementReport.aspx.cs"
    Inherits="DentaSoft.Reports.pg_mm_AssetMovementReport" Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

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


            function requestStart(sender, args) {
                if (args.get_eventTarget().indexOf("DownloadPDF") > 0)
                    args.set_enableAjax(false);
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_LinkReport(varItem, varItemID, varFromDate, varToDate, OUID, varFlag) {
                var oWnd = radopen("../Reports/pg_mm_mItemReport_Link.aspx?Item=" + varItem + "&ItemID=" + varItemID + "&From=" + varFromDate + "&To=" + varToDate + "&OUID=" + OUID + "&Flag=" + varFlag, "RadWindow1");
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
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdItemStock">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAssetMovement">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAssetMovement" UpdatePanelRenderMode="Inline" />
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
                <%--  <telerik:AjaxSetting AjaxControlID="imgbtnItem">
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
                <%-- <telerik:AjaxSetting AjaxControlID="imgbtnItemCategory">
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
                <%-- <telerik:AjaxSetting AjaxControlID="imgbtnItemType">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAssetMovement">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpPastHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpMaintenance" UpdatePanelRenderMode="Inline" />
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
                <td align="center">
                    <div style="border: 2px solid #a1a1a1; padding: 10px 40px; width: 300px; background-color: Olive; text-align: center; font-weight: bold; border-radius: 25px;">
                        ASSET STATUS REPORT
                    </div>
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
                        <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCode" TabIndex="1" AutoCompleteType="Disabled"
                            AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItem" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnItem_Click" />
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
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCode" TabIndex="2"
                            AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemType" runat="server" OnClick="imgbtnItemType_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemGroup" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCode" TabIndex="3"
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
                        <asp:Label ID="lblSerialNo" runat="server" Text="Serial No."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSerialNo" TabIndex="4" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblBarcode" runat="server" Text="Barcode No."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtBarcode" TabIndex="4" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblCurrentStatus" runat="server" Text="Current Status"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbCurrentStatus"
                            runat="server" TabIndex="5" Width="155px">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblIssueType" runat="server" Text="Issue Type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbIssueType" runat="server"
                            TabIndex="6" Width="155px">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblDeliveryBoyEMP" runat="server" Text="Employee"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtEmployeeCode" runat="server"
                            OnTextChanged="txtEmployeeCode_TextChanged" AutoPostBack="true" TabIndex="7"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnDeliveryBoyEMP" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnDeliveryBoyEMP_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfEmplyeeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td style="display: none;">
                        <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                            TextAlign="Right" TabIndex="8" />
                    </td>
                    <td style="display: none;">
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbDuration" runat="server"
                            OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true"
                            Width="155px" TabIndex="9">
                        </telerik:RadComboBox>
                    </td>
                    <td style="display: none;">
                        <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="Custom range from" OnCheckedChanged="optCustomRange_CheckedChanged"
                            TextAlign="Right" TabIndex="10" />
                    </td>
                    <td style="display: none;">
                        <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Logistic_DTP"
                            TabIndex="11">
                        </telerik:RadDatePicker>
                    </td>
                    <td style="display: none;">
                        <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                    </td>
                    <td style="display: none;">
                        <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Logistic_DTP" TabIndex="12">
                        </telerik:RadDatePicker>
                    </td>
                    <td style="display: none;">
                        <asp:CheckBox ID="chkIncludeZero" runat="server" Text="Inc Zero Qty Item" />
                    </td>
                    <td align="right" colspan="8">
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_LightBlue" Text="Get Detail"
                            TabIndex="13" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <%--<h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="ITEM CONSUMPTION REPORT" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>--%>
                <div class="Control_Holder">
                    <br />
                    <telerik:RadGrid ID="grdAssetMovement" runat="server" OnPreRender="grdAssetMovement_PreRender"
                        Skin="Simple" AllowMultiRowEdit="true" Height="400px" AutoGenerateColumns="false"
                        OnNeedDataSource="grdAssetMovement_NeedDataSource" OnItemDataBound="grdAssetMovement_ItemDataBound"
                        TabIndex="-1" GridLines="Both" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                        AllowPaging="true" OnPageIndexChanged="grdAssetMovement_PageIndexChanged" PageSize="10" OnItemCreated="grdAssetMovement_ItemCreated">
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="True"
                                SaveScrollPosition="True" />
                        </ClientSettings>
                        <ExportSettings>
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="false"
                            EditMode="InPlace" GroupLoadMode="Client" ShowGroupFooter="false" ShowFooter="false">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                     runat="server" OnClick="gridBtnExcel_Click" />
                                <asp:Button ID="gridBtnWord" CommandName="ExportToWord" CssClass="btn_Red" Text="Export to Word"
                                    Style="color: Green" runat="server" Visible="false" />
                                <asp:Button ID="gridBtnPdf" CssClass="btn_Red" Text="Export to PDF" OnClick="btnPdf_Click"
                                    runat="server" Style="color: Green" Visible="false" />
                            </CommandItemTemplate>
                            <GroupByExpressions>
                                <telerik:GridGroupByExpression>
                                    <SelectFields>
                                        <telerik:GridGroupByField FieldName="Item" HeaderText="Item" HeaderValueSeparator=" : "
                                            FormatString="<strong>{0}</strong>" />
                                    </SelectFields>
                                    <GroupByFields>
                                        <telerik:GridGroupByField FieldName="Item" SortOrder="Ascending" />
                                    </GroupByFields>
                                </telerik:GridGroupByExpression>
                            </GroupByExpressions>
                            <Columns>
                                <telerik:GridBoundColumn DataField="BarcodeNo" UniqueName="BarcodeNo" HeaderText="Barcode No."
                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    ReadOnly="true" HeaderStyle-Width="90px" />
                                <telerik:GridBoundColumn DataField="BarcodeDetailID" UniqueName="BarcodeDetailID" HeaderText="Barcode Detail ID"
                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    ReadOnly="true" HeaderStyle-Width="90px" />
                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Item Code"
                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    ReadOnly="true" HeaderStyle-Width="90px" />
                               <%-- <telerik:GridBoundColumn DataField="BarcodeDetailID" UniqueName="BarcodeDetailID" HeaderText="Barcode Detail ID"
                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    ReadOnly="true" HeaderStyle-Width="90px" />--%>
                                <telerik:GridBoundColumn DataField="Source" HeaderStyle-VerticalAlign="Top" UniqueName="Source" HeaderText="Source"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    ReadOnly="true" HeaderStyle-Width="120px" />
                                <telerik:GridBoundColumn DataField="TransactionNo" HeaderStyle-VerticalAlign="Top" UniqueName="TransactionNo" HeaderText="Transaction No."
                                    HeaderStyle-Font-Bold="true" DataType="System.DateTime" ItemStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MM-yyyy}"
                                    ReadOnly="true" HeaderStyle-Width="120px" />
                                <telerik:GridBoundColumn DataField="Transactiondate" HeaderStyle-VerticalAlign="Top" UniqueName="Transactiondate" HeaderText="Transaction Date"
                                    HeaderStyle-Font-Bold="true" DataType="System.DateTime" ItemStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MM-yyyy}"
                                    ReadOnly="true" HeaderStyle-Width="120px" />
                                <%--DataFormatString="{0:MM/dd/yyyy}"--%>
                                <telerik:GridBoundColumn DataField="Cost" UniqueName="Cost" HeaderStyle-VerticalAlign="Top" HeaderText="Cost"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="SerialNo" HeaderStyle-VerticalAlign="Top" UniqueName="SerialNo" HeaderText="Sr. No."
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="WarrantyStatus" HeaderStyle-VerticalAlign="Top" UniqueName="WarrantyStatus" HeaderText="Warranty Status"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="120px" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="Status" HeaderStyle-VerticalAlign="Top" UniqueName="Status" HeaderText="Current Status"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="120px" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="IssueType" HeaderStyle-VerticalAlign="Top" UniqueName="IssueType" HeaderText="Issue Type"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="Employee Code" HeaderStyle-VerticalAlign="Top" UniqueName="Employee Code" HeaderText="Code"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="Employee" HeaderStyle-VerticalAlign="Top" UniqueName="Employee" HeaderText="Employee"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" ReadOnly="true" />
                                 <telerik:GridBoundColumn DataField="Shelves" HeaderStyle-VerticalAlign="Top" UniqueName="Shelves" HeaderText="Shelves"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="120px" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="TotalCost" HeaderStyle-VerticalAlign="Top" UniqueName="TotalCost" HeaderText="Total Maint. Cost"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="120px" ReadOnly="true" />
                                <telerik:GridTemplateColumn UniqueName="Click" HeaderStyle-Width="70px" HeaderText="View Details"
                                    DataField="Click" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgPreviousInfo" runat="server" ImageUrl="~/Image/Ship.jpeg"
                                            Height="20px" ImageAlign="Top" ToolTip="Click To View Past History" OnClick="imgPreviousInfo_Click" />
                                        <asp:ImageButton ID="imgbtnMaintenance" runat="server" ImageUrl="~/Image/Maintenance.png"
                                            Height="20px" ImageAlign="Top" ToolTip="Click To View Maintenence History" OnClick="imgbtnMaintenance_Click" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="StatusID" HeaderStyle-VerticalAlign="Top" UniqueName="StatusID" HeaderText="StatusID"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" Visible="false" />
                                <telerik:GridBoundColumn DataField="ItemID" UniqueName="ItemID" HeaderText="ItemID"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" Visible="false" />
                                <telerik:GridBoundColumn DataField="AssetsDetailID" UniqueName="AssetsDetailID" HeaderText="AssetsDetailID"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" Visible="false" />
                                <telerik:GridBoundColumn DataField="Remark" HeaderStyle-VerticalAlign="Top" UniqueName="Remark" HeaderText="Remark" ReadOnly="true"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="230px" />

                                <telerik:GridBoundColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID" HeaderText="OrganizationUnitID"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" Visible="false" />
                                <telerik:GridBoundColumn DataField="BarcodeDetailID" UniqueName="BarcodeDetailID" HeaderText="BarcodeDetailID"
                                    HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Width="90px" Visible="false" />
                            </Columns>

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
                            Width="45px" CommandName="Clear" TabIndex="14" Visible="true" OnClick="btnClear_Click   " />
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
        <telerik:RadToolTip ID="tltpPastHistory" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="500px" Height="250px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table>
                <tr>
                    <td align="center">
                        <div style="border: 2px solid #a1a1a1; padding: 10px 40px; width: 230px; background-color: Olive; font-weight: bold; border-radius: 25px;">
                            <asp:Label ID="first" runat="server" Text="Assets Movement Past History"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <telerik:RadGrid ID="grdPastHistory" runat="server" AutoGenerateColumns="false" TabIndex="-1"
                            AllowMultiRowEdit="true" GridLines="Both" Skin="Simple" ItemStyle-BorderStyle="Solid"
                            HeaderStyle-BorderStyle="Solid" OnItemCreated="grdPastHistory_ItemCreated">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView ShowHeader="true" CommandItemDisplay="None">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Movement No." UniqueName="Movement No." HeaderText="Movement No."
                                        HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="120px" />
                                    <telerik:GridBoundColumn DataField="Movement Date" UniqueName="Movement Date" HeaderText="Movement Date"
                                        HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="120px" />
                                    <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                        HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="90px" />
                                    <telerik:GridBoundColumn DataField="Issue Type" UniqueName="Issue Type" HeaderText="Issue Type"
                                        HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="80px" />
                                    <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                        HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="100px" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpMaintenance" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="610px" Height="250px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table>
                <tr>
                    <td align="center">
                        <div style="border: 2px solid #a1a1a1; padding: 10px 40px; width: 230px; background-color: Olive; font-weight: bold; border-radius: 25px;">
                            <asp:Label ID="Second" runat="server" Text="Maintenance Detail"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <telerik:RadGrid ID="grdMaintenanceDetails" runat="server" AutoGenerateColumns="false"
                            TabIndex="-1" AllowMultiRowEdit="true" GridLines="Both" Skin="Simple" ItemStyle-BorderStyle="Solid"
                            HeaderStyle-BorderStyle="Solid" OnItemCreated="grdMaintenanceDetails_ItemCreated">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView ShowHeader="true" CommandItemDisplay="None" Width="100%">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" HeaderStyle-Font-Bold="true"
                                        DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="50px" />
                                    <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Spare Part"
                                        HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="Cost" UniqueName="Cost" HeaderText="Cost" HeaderStyle-Font-Bold="true"
                                        DataType="System.Int32" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="90px" />
                                    <telerik:GridBoundColumn DataField="Remarks" UniqueName="Remarks" HeaderText="Remarks"
                                        HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="90px" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Date"
                                        HeaderStyle-Font-Bold="true" DataFormatString="{0:dd-MM-yyyy}" DataType="System.String"
                                        ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="120px" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
