<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MItem_ReorderDashboard.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MItem_ReorderDashboard" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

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

                centerElementOnScreenGrouping($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


            function requestStart(sender, args) {
                if (args.get_eventTarget().indexOf("DownloadPDF") > 0)
                    args.set_enableAjax(false);
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) ||
                    (eventArgs.EventTarget.indexOf("imgDownload") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) ||
                    (eventArgs.EventTarget.indexOf("btnExportAll") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreenGrouping($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_PurchaseOrder(varSupplierID, varSupplier) {
                var oWnd = radopen("../MaterialManagement/pg_mm_TPurchaseOrder.aspx?SuppID=" + varSupplierID + "&Supp=" + varSupplier, "RadWindow1");
                oWnd.Center();
            }
            function Open_PurchaseOrder_Order(varTrans) {
                var oWnd = radopen("../MaterialManagement/pg_mm_TPurchaseOrder.aspx?TransactionNumber=" + varTrans, "RadWindow1");
                oWnd.Center();
            }
            function Open_LinkReport(varItem, varItemID, varFromDate, varToDate, OUID, varFlag) {
                var oWnd = radopen("../Reports/pg_mm_mItemReport_Link.aspx?Item=" + varItem + "&ItemID=" + varItemID + "&From=" + varFromDate + "&To=" + varToDate + "&OUID=" + OUID + "&Flag=" + varFlag, "RadWindow1");
                oWnd.Center();
            }

            function centerElementOnScreenGrouping(element) {
                var scrollTop = document.body.scrollTop;
                var scrollLeft = document.body.scrollLeft;
                var viewPortHeight = document.body.clientHeight;
                var viewPortWidth = document.body.clientWidth;
                if (document.compatMode == "CSS1Compat") {
                    viewPortHeight = document.documentElement.clientHeight;
                    viewPortWidth = document.documentElement.clientWidth;
                    scrollTop = document.documentElement.scrollTop;
                    scrollLeft = document.documentElement.scrollLeft;
                }
                var topOffset = Math.ceil(viewPortHeight / 2 - element.offsetHeight / 2);
                var leftOffset = Math.ceil(viewPortWidth / 2 - element.offsetWidth / 2);
                var top = scrollTop + topOffset - 380;
                var left = scrollLeft + leftOffset - (-25);
                element.style.position = "absolute";
                element.style.top = top + "px";
                element.style.left = left + "px";
                var varOperationButtonTop = document.getElementById("pnlOperationButton_Top"); var varNavigationButtonTop = document.getElementById("pnlNavigationButton_Top"); var varOperationButton = document.getElementById("pnlOperationButton"); var varNavigationButton = document.getElementById("pnlNavigationButton"); if (varOperationButtonTop != null) { varOperationButtonTop.disabled = true; for (i = 0; i < varOperationButtonTop.children.length; i++) { if ((varOperationButtonTop.children[i].id) != "") { var varObject = document.getElementById(varOperationButtonTop.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.name = "1" } } } } if (varNavigationButtonTop != null) { varNavigationButtonTop.disabled = true; for (i = 0; i < varNavigationButtonTop.children.length; i++) { if ((varNavigationButtonTop.children[i].id) != "") { var varObject = document.getElementById(varNavigationButtonTop.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.lang = "1" } } } } if (varOperationButton != null) { varOperationButton.disabled = true; for (i = 0; i < varOperationButton.children.length; i++) { if ((varOperationButton.children[i].id) != "") { var varObject = document.getElementById(varOperationButton.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.name = "1" } } } } if (varNavigationButton != null) { varNavigationButton.disabled = true; for (i = 0; i < varNavigationButton.children.length; i++) { if ((varNavigationButton.children[i].id) != "") { var varObject = document.getElementById(varNavigationButton.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.lang = "1" } } } }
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
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdItemStock">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOutward" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPostOrder">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgDownload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgDownload">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExportAll">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbFilter">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgDownload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbItemGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgDownload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReorderLevel">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgDownload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpOutward">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInwardOutward">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInwardOutward" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnItem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnItemType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnItemCategory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="imgbtnSupppler">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td align="right">
                    <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" AutoPostBack="true"
                        OnSelectedIndexChanged="cmbOrganizationUnit_SelectedIndexChanged" SkinID="Logistic_Combo_Without_Width"
                        Width="180PX">
                    </telerik:RadComboBox>
                </td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ITEM RE-ORDER LEVEL DASHBOARD"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>               
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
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
                    <asp:Label ID="lblItemGroup" runat="server" Text="Item Group"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbItemGroup" runat="server" TabIndex="1" AllowCustomText="true" MarkFirstMatch="true"
                        AutoPostBack="true" OnSelectedIndexChanged="cmbItemGroup_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
                <td>
                    <asp:ImageButton ID="imgDownload" OnClick="lnkbtn_Click" Visible="false" ToolTip="Export consumption of all the items of the selected group" runat="server" ImageUrl="../Image/download_1.png" />
                </td>
                <td>
                    <asp:Label ID="lblFilter" runat="server" Text="Filter on"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbFilter_SelectedIndexChanged"
                        TabIndex="2">
                    </telerik:RadComboBox>
                </td>
                <td>
                    <asp:Label ID="lblReorderLevel" runat="server" Text="Reorder Level"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbReorderLevel" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbReorderLevel_SelectedIndexChanged"
                        AllowCustomText="true" MarkFirstMatch="true" TabIndex="3">
                    </telerik:RadComboBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtItemCode" runat="server" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged" SkinID="Logistic_Text_Mid" TabIndex="4">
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
                    <telerik:RadTextBox ID="txtItemTypeCode" runat="server" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged" SkinID="Logistic_Text_Mid" TabIndex="5">
                    </telerik:RadTextBox>
                    <asp:ImageButton ID="imgbtnItemType" runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnItemType_Click" TabIndex="-1" />
                    <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                </td>
                <td colspan="2">
                    <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                    </telerik:RadTextBox>
                </td>

            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblItemCategory" runat="server" Text="Item category"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCode" TabIndex="6"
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
                <td style="display: none;">
                    <asp:Label ID="lblSupplier" runat="server" Text="Supplier"></asp:Label>
                </td>
                <td style="display: none;">
                    <telerik:RadTextBox AutoCompleteType="Disabled" TabIndex="7" ID="txtSupplierCode"
                        runat="server" AutoPostBack="true" OnTextChanged="txtSupplierCode_TextChanged"
                        SkinID="Logistic_Text_Mid">
                    </telerik:RadTextBox>
                    <asp:ImageButton TabIndex="-1" ID="imgbtnSupppler" runat="server"
                        ImageUrl="../Image/Component_Search.png" OnClick="imgbtnSupppler_click" />
                </td>
                <td colspan="2" style="display: none;">
                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtSupplierDescription" runat="server"
                        SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                    </telerik:RadTextBox>
                    <asp:HiddenField ID="hdfSupplierID" runat="server" />
                </td>
                 <td align="center">
                    <asp:Button ID="btnRefresh" runat="server" Text="Get Details" CssClass="btn_LightBlue"
                        TabIndex="-1" Width="100px"   CommandName="Refresh" OnClick="btnRefresh_Click" />
                </td>
                <td align="center">
                    <asp:Button ID="btnExportAll" runat="server" Text="Export All" CssClass="btn_LightBlue"
                        TabIndex="-1" Width="100px"   CommandName="Refresh" OnClick="btnExport_Click" />
                </td>
               
            </tr>
        </table>
        <br />
        <%--<telerik:RadGrid ID="grdItemStock" runat="server" OnPreRender="grdItemStock_PreRender" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
            AllowMultiRowEdit="true" Height="500px" GridLines="Both" OnNeedDataSource="grdItemStock_NeedDataSource" HeaderStyle-VerticalAlign="Top"
            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="false" AllowPaging="false"
            PageSize="80" ExportSettings-ExportOnlyData="true" OnPageIndexChanged="grdItemStock_PageIndexChanged"
            OnItemDataBound="grdItemStock_ItemDataBound" OnItemCreated="grdItemStock_ItemCreated">
            <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true">
                <Excel Format="Html" FileExtension=".xls" />
                <Pdf PageTitle="Report" Title="Report" />
            </ExportSettings>
            <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="false"
                GroupLoadMode="Client" ShowGroupFooter="false">
                <GroupByExpressions>
                    <telerik:GridGroupByExpression>
                        <SelectFields>
                            <telerik:GridGroupByField FieldName="ItemGroup" HeaderText="Item Group" HeaderValueSeparator=" : "
                                FormatString="<strong>{0}</strong>" />
                        </SelectFields>
                        <GroupByFields>
                            <telerik:GridGroupByField FieldName="ItemGroup" />
                        </GroupByFields>
                    </telerik:GridGroupByExpression>
                </GroupByExpressions>
                <Columns>
                    <telerik:GridBoundColumn DataField="ItemGroupCode" UniqueName="ItemGroupCode" HeaderText="Group Code"
                        DataType="System.String" HeaderStyle-Width="30px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                        Visible="false" />
                    <telerik:GridBoundColumn DataField="ItemGroup" UniqueName="ItemGroup" HeaderText="Group"
                        DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                        Visible="false" />
                    <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="Code" HeaderStyle-VerticalAlign="Top"
                        DataType="System.String" HeaderStyle-Width="40px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" DataType="System.String" HeaderStyle-VerticalAlign="Top"
                        HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM" HeaderText="UOM" DataType="System.String" HeaderStyle-VerticalAlign="Top"
                        HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="Org. Unit" DataType="System.String" HeaderStyle-VerticalAlign="Top"
                        HeaderStyle-Width="180px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="PreferedSupplier" UniqueName="PreferedSupplier" HeaderStyle-VerticalAlign="Top"
                        HeaderText="Pref. Supplier" DataType="System.String" HeaderStyle-Width="100px"
                        ReadOnly="true" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ClosingStock" UniqueName="ClosingStock" HeaderText="Closing Stock" HeaderStyle-VerticalAlign="Top"
                        DataType="System.String" HeaderStyle-Width="50px" ReadOnly="true"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="LeadTime" UniqueName="LeadTime" HeaderText="Lead Time" HeaderStyle-VerticalAlign="Top"
                        DataType="System.String" HeaderStyle-Width="120px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                      <telerik:GridBoundColumn DataField="PastAvgConsumption" UniqueName="PastAvgConsumption"
                    HeaderText="Average Consumption"   DataType="System.String"
                    HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                    <telerik:GridTemplateColumn DataField="AverageConsumption" UniqueName="AverageConsumption" HeaderStyle-VerticalAlign="Top"
                        HeaderStyle-Width="80px" DataType="System.String" HeaderText="Lead time Avg. Consum.">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnInward" runat="server" Text='<%# Eval("SystemAvgConsumption", "{0:n}") %>'
                                ForeColor="Blue" ToolTip="Click to view last 12 months outward" OnClick="lnkbtnInward_Click"></asp:LinkButton>
                            <asp:HiddenField ID="hdfItemID" runat="server" Value='<%# Eval("ItemID") %>' />
                            <asp:HiddenField ID="hdfItem" runat="server" Value='<%# Eval("Item") %>' />
                            <asp:HiddenField ID="hdfPONO" runat="server" Value='<%# Eval("PONO") %>' />
                            <asp:HiddenField ID="hdfOUID" runat="server" Value='<%# Eval("OrganizationUnitID") %>' />
                            <asp:HiddenField ID="hdfDays" runat="server" Value='<%# Eval("Days") %>' />

                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="SafetyStock" UniqueName="LeadStock" HeaderText="Lead Stock" HeaderStyle-VerticalAlign="Top"
                        DataType="System.String" HeaderStyle-Width="50px" ReadOnly="true"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="SafetyStock" UniqueName="SafetyStock" HeaderText="Safety Stock" HeaderStyle-VerticalAlign="Top"
                        DataType="System.String" HeaderStyle-Width="50px" ReadOnly="true"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ReorderQuantity" UniqueName="ReorderQuantity" HeaderStyle-VerticalAlign="Top"
                        HeaderText="Reorder Quantity" DataType="System.String"
                        HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />

                    <telerik:GridBoundColumn DataField="MonthAVGCons" UniqueName="MonthAVGCons" HeaderStyle-VerticalAlign="Top"
                        HeaderText="Exp. 1 Month Avg Cons." DataType="System.String"
                        HeaderStyle-Width="80px" ReadOnly="true" HeaderStyle-Font-Italic="true" />

                    <telerik:GridTemplateColumn HeaderStyle-Width="50px" DataType="System.String" HeaderText="Order Placed" HeaderStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnOrderPlaced" runat="server" Text='<%# Eval("OrderPlaced") %>'
                                ForeColor="Blue" ToolTip="Click to change Order Status" OnClick="lnkbtnOrderPlaced_Click"></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="OrderDate" UniqueName="OrderDate" HeaderText="Order Date" HeaderStyle-VerticalAlign="Top"
                         DataFormatString="{0:dd-MM-yyyy}"  DataType="System.String" HeaderStyle-Width="80px" ReadOnly="true"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="OrderStatus" UniqueName="OrderStatus" HeaderText="Order Status" HeaderStyle-VerticalAlign="Top"
                        DataType="System.String" HeaderStyle-Width="80px" ReadOnly="true" HeaderStyle-Font-Italic="true" />



                </Columns>
                <CommandItemTemplate>
                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                        Text="Export to Excel" />
                    <asp:Button ID="gridBtnWord" CommandName="ExportToWord" CssClass="btn_Red" Text="Export to Word"
                        runat="server" Visible="false" />
                    <asp:Button ID="gridBtnPdf" CssClass="btn_Red" Text="Export to PDF" OnClick="btnPdf_Click"
                        runat="server" Visible="false" />
                    <asp:Button ID="gridBtnCsv" CommandName="ExportToCsv" CssClass="btn_Red" Visible="false"
                        Text="Export to CSV" runat="server" />
                </CommandItemTemplate>
            </MasterTableView>
            <ClientSettings AllowKeyboardNavigation="true">
                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                    UseStaticHeaders="true" />
                <KeyboardNavigationSettings FocusKey="G" />
            </ClientSettings>
            <GroupingSettings RetainGroupFootersVisibility="false" />
        </telerik:RadGrid>--%>
        <telerik:RadGrid ID="grdItemStock" runat="server" AllowMultiRowEdit="true" 
            OnColumnCreated="grdItemStock_ColumnCreated"
            Skin="Simple"
            GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    Height="700px"
                                    TabIndex="-1" ItemStyle-BorderStyle="Solid" 
            HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                                    AllowSorting="false" AllowCustomPaging="true"
                                    AllowPaging="true" PageSize="10"
                                    ShowFooter="false" ExportSettings-ExportOnlyData="true"
                                    OnNeedDataSource="grdItemStock_NeedDataSource"
                                    OnItemCommand="grdItemStock_ItemCommand"
                                    OnPageIndexChanged="grdItemStock_PageIndexChanged" OnItemCreated="grdItemStock_ItemCreated">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" ShowGroupFooter="true">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                    <GroupingSettings RetainGroupFootersVisibility="true" />
                                </telerik:RadGrid>


        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />

        <telerik:RadToolTip ID="tltpOutward" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="200px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <telerik:RadGrid ID="grdInwardOutward" runat="server"
                Skin="Simple" AllowMultiRowEdit="false" AutoGenerateColumns="true"
                GridLines="Both" TabIndex="-1" ShowFooter="true"
                ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AllowFilteringByColumn="false">
                <ExportSettings>
                    <Excel Format="Html" FileExtension=".xls" />
                    <Pdf PageTitle="Report" Title="Report" />
                </ExportSettings>
                <GroupingSettings CaseSensitive="false"></GroupingSettings>
                <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="false" ShowGroupFooter="true"
                    GroupLoadMode="Client">
                    <%--<GroupByExpressions>
                        <telerik:GridGroupByExpression>
                            <SelectFields>
                                <telerik:GridGroupByField FieldName="Month" HeaderText="Month" HeaderValueSeparator=" : "
                                    FormatString="<strong>{0}</strong>" />
                                <telerik:GridGroupByField FieldName="Year" HeaderText="Year" HeaderValueSeparator=" : "
                                    FormatString="<strong>{0}</strong>" />

                            </SelectFields>
                            <GroupByFields>
                                <telerik:GridGroupByField FieldName="Year" SortOrder="Descending" />
                                <telerik:GridGroupByField FieldName="Monthno" SortOrder="Descending" />
                            </GroupByFields>
                        </telerik:GridGroupByExpression>
                    </GroupByExpressions>--%>
                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                            Text="Export to Excel" />
                    </CommandItemTemplate>
                    <%--<Columns>
                        <telerik:GridBoundColumn DataField="InwardType" UniqueName="InwardType" HeaderText="Movement Type"
                            DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber"
                            HeaderText="Trans No." DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true"
                            HeaderStyle-Font-Italic="true" FilterListOptions="VaryByDataType" />
                        <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate"
                            HeaderText="Trans Date" DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true"
                            HeaderStyle-Font-Italic="true" FilterListOptions="VaryByDataType" />
                        <telerik:GridBoundColumn DataField="BarcodeNo" UniqueName="BarcodeNo" HeaderText="Barcode No"
                            DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true"
                            AllowFiltering="true" FilterListOptions="VaryByDataType" />
                        <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units" Aggregate="Sum" FooterText=" " ItemStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right"
                            DataType="System.Int32" HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                       <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate" DataFormatString="{0:n}"
                            DataType="System.Decimal" HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" ItemStyle-HorizontalAlign="Right" /> 

                         <telerik:GridCalculatedColumn HeaderText="Total" DataFields="Rate, Units"
                            Expression="{0}*{1}" DataFormatString="{0:n}" FooterText=" "
                            DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" Aggregate="Sum"
                            ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:.'.00'}" /> 

                        <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="ReturnUnits" UniqueName="ReturnUnits" HeaderText="Retn. Units" Aggregate="Sum" FooterText=" " ItemStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right"
                            DataType="System.Int32" HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Reason" UniqueName="Reason" HeaderText="Reason"
                            DataType="System.String" HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                    </Columns>--%>
                </MasterTableView>
                <ClientSettings AllowKeyboardNavigation="true">
                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                    <KeyboardNavigationSettings FocusKey="G" />

                </ClientSettings>
                <GroupingSettings RetainGroupFootersVisibility="true" />
            </telerik:RadGrid>
        </telerik:RadToolTip>
    </form>
</body>
</html>
