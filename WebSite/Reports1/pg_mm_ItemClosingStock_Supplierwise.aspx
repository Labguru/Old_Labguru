
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_MM_ItemClosingStock_Supplierwise.aspx.cs"
    Inherits="DentaSoft.Reports1.pg_MM_ItemClosingStock_Supplierwise" EnableEventValidation="true"
    Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) //||
                    //(eventArgs.EventTarget.indexOf("btnGetDetail") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function centerLoadingPanel() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMM_ItemClosingStock_Supplierwise" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" UpdatePanelsRenderMode="Inline" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSupplierWiseStock">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSupplierWiseStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSupplierWiseStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="ITEM CLOSING STOCK SUPPLIER WISE"></asp:Label>
                </td>
                <td class="Screen_Help" align="center" style="display: none;">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>

        </table>
        <div class="Control_Holder_Head" style="display:none">
            <div class="Control_Holder">
                <asp:Panel ID="PnlSearchCriteria" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                             <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                           
                        </tr>
                        <tr>
                           
                            <td>
                                <asp:Label ID="lblOrganizationUnit" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Logistic_Combo_Without_Width"
                                    Width="200PX" TabIndex="2">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" CssClass="btn_LightBlue"
                                    OnClick="btnGetDetail_Click" TabIndex="4" />
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder">
            <br />

            <telerik:RadGrid ID="grdSupplierWiseStock" runat="server"
                AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                Height="340px" SkinID="Logistic_Grid_StockReport_AutoColumns"
                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                AllowCustomPaging="true"
                AllowPaging="true" PageSize="10" OnPageIndexChanged="grdSupplierWiseStock_PageIndexChanged"
                ShowFooter="true" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true"
                OnNeedDataSource="grdSupplierWiseStock_NeedDataSource"
                OnItemCreated="grdSupplierWiseStock_ItemCreated">
                <ExportSettings FileName="Item Closing Stock Supplierwise" Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true">
                    <Excel Format="Html" FileExtension="xls" />
                </ExportSettings>
                <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                    GroupLoadMode="Client" ShowGroupFooter="true">
                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                            Text="Export to Excel" />
                    </CommandItemTemplate>
                </MasterTableView>
                <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="false">
                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                        UseStaticHeaders="true" />
                    <KeyboardNavigationSettings FocusKey="G" />
                </ClientSettings>
            </telerik:RadGrid>

        </div>



        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle"></td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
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
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent"
            Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" />
    </form>
</body>
</html>
