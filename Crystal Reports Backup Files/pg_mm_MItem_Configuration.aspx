<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MItem_Configuration.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MItem_Configuration" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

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
            function centerLoadingPanel() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmReorderConfiguration" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="false" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdItemInformation_OU">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation_OU" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdItemInformation_WH">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation_WH" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="DEFAULT STORAGE CONFIGURATION"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <%--<img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />--%>
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlHeader" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD6"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblCode" runat="server" SkinID="RequiredField" Text="Item"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCode" SkinID="Logistic_Text_Mid" runat="server" AutoCompleteType="Disabled"
                                    OnTextChanged="txtCode_TextChanged" AutoPostBack="true" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCode" runat="server" OnClick="imgbtnCode_Click" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" />
                                <asp:HiddenField ID="hdfItemID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDescription" SkinID="Logistic_Text_ReadOnly" AutoCompleteType="Disabled"
                                    runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder">
            <telerik:RadTabStrip ID="rdtabDetailInformation" runat="server" MultiPageID="rdmulpageDetailInformation"
                SkinID="Logistic_RadTabStrip" SelectedIndex="0">
                <Tabs>
                    <telerik:RadTab Text="Organization Unit Configuration" PageViewID="pgvOUConfiguration"
                        TabIndex="4">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Warehouse Configuration" PageViewID="pgvWHConfiguration" TabIndex="9" Visible="false">
                    </telerik:RadTab>
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rdmulpageDetailInformation" runat="server" SelectedIndex="0"
                SkinID="Logistic_MultiPage" Height="291px">
                <telerik:RadPageView ID="pgvOUConfiguration" runat="server" SkinID="Logistic_RadPageView_Without_Border">
                    <telerik:RadGrid ID="grdItemInformation_OU" runat="server" Height="280px" SkinID="Logistic_Grid_Paging"
                        AllowPaging="true" AllowCustomPaging="true" ClientSettings-Scrolling-EnableVirtualScrollPaging="true"
                        PageSize="10" ClientSettings-Scrolling-SaveScrollPosition="false" OnPreRender="grdItemInformation_OU_PreRender"
                        OnItemDataBound="grdItemInformation_OU_ItemDataBound" OnItemCreated="grdItemInformation_OU_ItemCreated"
                        OnItemCommand="grdItemInformation_OU_ItemCommand" OnNeedDataSource="grdItemInformation_OU_NeedDataSource"
                        OnPageIndexChanged="grdItemInformation_OU_PageIndexChanged">
                        <MasterTableView EditMode="InPlace" Width="100%" CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdItemInformation_OU)" TabIndex="17">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                    ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                    InsertImageUrl="../Image/AddRecord.gif">
                                </telerik:GridEditCommandColumn>
                                <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                    HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                </telerik:GridButtonColumn>
                                <telerik:GridNumericColumn DataField="ItemID" HeaderText="ItemID" UniqueName="ItemID"
                                    Visible="false" />
                                <telerik:GridNumericColumn DataField="OrganizationUnitID" HeaderText="Organization Unit ID"
                                    UniqueName="OrganizationUnitID#" Visible="false" />
                                <telerik:GridBoundColumn DataField="OrganizationUnitCode" HeaderText="OU Code" DataType="System.String"
                                    UniqueName="OrganizationUnitCode@" HeaderStyle-Width="125px" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="OrganizationUnit" HeaderText="Organization Unit"
                                    DataType="System.String" UniqueName="OrganizationUnit$" HeaderStyle-Width="200px" />
                                <telerik:GridDropDownColumn DataField="BusinessProcessID" UniqueName="BusinessProcessID#"
                                    HeaderText="Business Process" HeaderStyle-Width="200px" DataType="System.Byte"
                                    DataSourceID="dsBusinessProcess" ListTextField="Description" ListValueField="SoftwaresubcomponentID"
                                    HeaderStyle-Font-Bold="true">
                                </telerik:GridDropDownColumn>
                                <telerik:GridNumericColumn DataField="PreferedOrganizationUnitID" HeaderText="Organization Unit ID"
                                    UniqueName="PreferedOrganizationUnitID" Visible="false" />
                                <telerik:GridBoundColumn DataField="PreferedOrganizationUnitCode" HeaderText="Preferred OU Code"
                                    DataType="System.String" UniqueName="PreferedOrganizationUnitCode@" HeaderStyle-Width="125px" />
                                <telerik:GridBoundColumn DataField="PreferedOrganizationUnit" HeaderText="Preferred OU"
                                    DataType="System.String" UniqueName="PreferedOrganizationUnit" HeaderStyle-Width="200px"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridNumericColumn DataField="PreferedWareHouseID" HeaderText="WareHouseID"
                                    UniqueName="PreferedWareHouseID" Visible="false" />
                                <telerik:GridBoundColumn DataField="PreferedWareHouseCode" HeaderText="Preferred Warehouse Code"
                                    DataType="System.String" UniqueName="PreferedWareHouseCode@" HeaderStyle-Width="125px" />
                                <telerik:GridBoundColumn DataField="PreferedWareHouse" HeaderText="Preferred Warehouse"
                                    DataType="System.String" UniqueName="PreferedWareHouse" HeaderStyle-Width="200px"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridNumericColumn DataField="StorageLocationID" HeaderText="StorageLocationID"
                                    UniqueName="StorageLocationID" Visible="false" />
                                <telerik:GridBoundColumn DataField="StorageLocationCode" HeaderText="Preferred Storage Location Code"
                                    DataType="System.String" UniqueName="StorageLocationCode@" HeaderStyle-Width="125px" />
                                <telerik:GridBoundColumn DataField="StorageLocation" HeaderText="Preferred Storage Location"
                                    DataType="System.String" UniqueName="StorageLocation" HeaderStyle-Width="200px" />
                                <telerik:GridDropDownColumn DataField="StockStatusID" UniqueName="StockStatusID"
                                    HeaderText="Stock Status" DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockStatus"
                                    ListTextField="Description" ListValueField="StockStatusID" HeaderStyle-Font-Bold="true">
                                </telerik:GridDropDownColumn>
                                <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="Stock Status"
                                    DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="100px"
                                    Visible="false" />
                                <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                    Visible="false" />
                                <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" DataType="System.String"
                                    UniqueName="CompanyCode@" HeaderStyle-Width="125px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                    UniqueName="Company" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Company1" HeaderText="Company (Org. Lang.)" DataType="System.String"
                                    UniqueName="Company1" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"
                                    HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvWHConfiguration" runat="server" SkinID="Logistic_RadPageView_Without_Border">
                    <telerik:RadGrid ID="grdItemInformation_WH" runat="server" Height="290px" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                        AllowMultiRowEdit="true" OnPreRender="grdItemInformation_WH_PreRender" OnItemDataBound="grdItemInformation_WH_ItemDataBound"
                        OnItemCreated="grdItemInformation_WH_ItemCreated" OnNeedDataSource="grdItemInformation_WH_NeedDataSource">
                        <MasterTableView EditMode="InPlace" Width="100%">
                            <Columns>
                                <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grd_WH_ToggleRowSelection"
                                            AutoPostBack="True" TabIndex="3" />
                                    </ItemTemplate>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grd_WH_ToggleSelectedState"
                                            AutoPostBack="True" />
                                    </HeaderTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridNumericColumn DataField="WarehouseID" HeaderText="Warehouse ID" UniqueName="WarehouseID"
                                    Visible="false" />
                                <telerik:GridBoundColumn DataField="WarehouseCode" HeaderText="Warehouse Code" DataType="System.String"
                                    UniqueName="WarehouseCode" ReadOnly="true" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Warehouse" HeaderText="Warehouse" DataType="System.String"
                                    UniqueName="Warehouse" ReadOnly="true" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Warehouse1" HeaderText="Warehouse(Org. Lang.)"
                                    DataType="System.String" UniqueName="Warehouse1" ReadOnly="true" HeaderStyle-Width="200px"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridCheckBoxColumn DataField="StockIsManagedInSubDivison" UniqueName="StockIsManagedInSubDivison"
                                    DataType="System.Boolean" Visible="false">
                                </telerik:GridCheckBoxColumn>
                                <telerik:GridNumericColumn DataField="StorageSectionID" HeaderText="StorageSectionID"
                                    UniqueName="StorageSectionID" Visible="false" />
                                <telerik:GridBoundColumn DataField="StorageSectionCode" HeaderText="Storage Section Code"
                                    DataType="System.String" UniqueName="StorageSectionCode@" HeaderStyle-Width="140px" />
                                <telerik:GridBoundColumn DataField="StorageSection" HeaderText="Storage Section"
                                    DataType="System.String" UniqueName="StorageSection" HeaderStyle-Width="200px" />
                                <telerik:GridCheckBoxColumn DataField="StockIsManagedInStorageBin" UniqueName="StockIsManagedInStorageBin"
                                    DataType="System.Boolean" Visible="false">
                                </telerik:GridCheckBoxColumn>
                                <telerik:GridNumericColumn DataField="StorageBinID" HeaderText="StorageBinID" UniqueName="StorageBinID"
                                    Visible="false" />
                                <telerik:GridBoundColumn DataField="StorageBinCode" HeaderText="Storage Bin Code"
                                    DataType="System.String" UniqueName="StorageBinCode@" HeaderStyle-Width="120px" />
                                <telerik:GridBoundColumn DataField="StorageBin" HeaderText="Storage Bin" DataType="System.String"
                                    UniqueName="StorageBin" HeaderStyle-Width="200px" />
                                <telerik:GridDropDownColumn DataField="StockStatusID" UniqueName="StockStatusID#"
                                    HeaderText="Stock Status" DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockStatus"
                                    ListTextField="Description" ListValueField="StockStatusID" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                </telerik:GridDropDownColumn>
                                <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="Stock Status"
                                    DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="100px"
                                    Visible="false" />
                                <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                    Visible="false" />
                                <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" DataType="System.String"
                                    UniqueName="CompanyCode" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                    UniqueName="Company" ReadOnly="true" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Company1" HeaderText="Company (Org. Lang.)" DataType="System.String"
                                    UniqueName="Company1" ReadOnly="true" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"
                                    HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
            </telerik:RadMultiPage>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save_Granted"
                            TabIndex="4" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="5" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete_Granted" TabIndex="6" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="7" />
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
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%--<telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
        runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
        Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
        <table class="PanelTable">
            <tr>
                <td class="TD1" align="right">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td class="TD2">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td class="TD3" align="right">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td class="TD4">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:SqlDataSource ID="dsStockStatus" runat="server" OnInit="dsStockStatus_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsBusinessProcess" runat="server" OnInit="dsBusinessProcess_Init"></asp:SqlDataSource>
        <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
    <script type="text/javascript" src="../scripts/collapsible_div.js"></script>
</body>
</html>
