<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MItem_ReorderConfiguration.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MItem_ReorderConfiguration" Theme="MetaCubeSkin"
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
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
        ClientEvents-OnRequestStart="centerLoadingPanel" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdItemInformation_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdItemInformation_WH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation_WH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                     <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                     <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                    Text="ITEM REORDER CONFIGURATION"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <%--<img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />--%>
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <%-- <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton_Top" runat="server">
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="-1" />
                    <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="-1" />
                    <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="-1" />
                    <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="-1" />
                </asp:Panel>
            </td>
        </tr>
    </table>--%>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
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
                        <td colspan="4">
                            <telerik:RadTextBox ID="txtDescription" SkinID="Logistic_Text_ReadOnly" AutoCompleteType="Disabled"
                                runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%-- <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Organization Unit Item Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlItemDetails_OU" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdItemInformation_OU" runat="server" Height="300px" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                                AllowMultiRowEdit="true" OnPreRender="grdItemInformation_OU_PreRender" OnItemDataBound="grdItemInformation_OU_ItemDataBound"
                                OnItemCreated="grdItemInformation_OU_ItemCreated">
                                <MasterTableView EditMode="InPlace" Width="100%">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grd_OU_ToggleRowSelection"
                                                    AutoPostBack="True" TabIndex="2" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grd_OU_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="OrganizationUnitID" HeaderText="Organization Unit ID"
                                            UniqueName="OrganizationUnitID" Visible="false" />
                                        <telerik:GridBoundColumn DataField="OrganizationUnitCode" HeaderText="Organization Unit Code"
                                            DataType="System.String" UniqueName="OrganizationUnitCode" ReadOnly="true" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="OrganizationUnit" HeaderText="Organization Unit"
                                            DataType="System.String" UniqueName="OrganizationUnit" ReadOnly="true" HeaderStyle-Width="250px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="OrganizationUnit1" HeaderText="Organization Unit (Org. Lang.)"
                                            DataType="System.String" UniqueName="OrganizationUnit1" ReadOnly="true" HeaderStyle-Width="250px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" DataType="System.String"
                                            UniqueName="CompanyCode" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                            UniqueName="Company" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Company1" HeaderText="Company (Org. Lang.)" DataType="System.String"
                                            UniqueName="Company1" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="ReorderLevel" HeaderText="Reorder Level" DataType="System.Decimal"
                                            HeaderStyle-Width="150px" UniqueName="ReorderLevel" NumericType="Number" ItemStyle-HorizontalAlign="Right"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn DataField="ReorderQuantity" HeaderText="Reorder Units"
                                            DataType="System.Decimal" HeaderStyle-Width="150px" UniqueName="ReorderQuantity"
                                            NumericType="Number" ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="WareHouse Item Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlItemDetails_WH" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdItemInformation_WH" runat="server" Height="300px" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                                AllowMultiRowEdit="true" OnPreRender="grdItemInformation_WH_PreRender" OnItemDataBound="grdItemInformation_WH_ItemDataBound"
                                OnItemCreated="grdItemInformation_WH_ItemCreated">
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
                                            UniqueName="WarehouseCode" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Warehouse" HeaderText="Warehouse" DataType="System.String"
                                            UniqueName="Warehouse" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Warehouse1" HeaderText="Warehouse(Org. Lang.)"
                                            DataType="System.String" UniqueName="Warehouse1" ReadOnly="true" HeaderStyle-Width="250px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" DataType="System.String"
                                            UniqueName="CompanyCode" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                            UniqueName="Company" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Company1" HeaderText="Company (Org. Lang.)" DataType="System.String"
                                            UniqueName="Company1" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="ReorderLevel" HeaderText="Reorder Level" DataType="System.Decimal"
                                            HeaderStyle-Width="150px" UniqueName="ReorderLevel" NumericType="Number" ItemStyle-HorizontalAlign="Right"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn DataField="ReorderQuantity" HeaderText="Reorder Units"
                                            DataType="System.Decimal" HeaderStyle-Width="150px" UniqueName="ReorderQuantity"
                                            NumericType="Number" ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>--%>
    <div class="Control_Holder">
        <telerik:RadTabStrip ID="rdtabDetailInformation" runat="server" MultiPageID="rdmulpageDetailInformation"
            SkinID="Logistic_RadTabStrip" SelectedIndex="0">
            <Tabs>
                <telerik:RadTab Text="Organization Unit Item Information" PageViewID="pgvOUItemInformation"
                    TabIndex="4">
                </telerik:RadTab>
                <telerik:RadTab Text="Warehouse Item Information" PageViewID="pgvWHItemInformation"
                    Visible="false" TabIndex="9">
                </telerik:RadTab>
            </Tabs>
        </telerik:RadTabStrip>
        <telerik:RadMultiPage ID="rdmulpageDetailInformation" runat="server" SelectedIndex="0"
            SkinID="Logistic_MultiPage" Height="291px">
            <telerik:RadPageView ID="pgvOUItemInformation" runat="server" SkinID="Logistic_RadPageView_Without_Border">
                <telerik:RadGrid ID="grdItemInformation_OU" runat="server" Height="290px" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                    AllowMultiRowEdit="true" OnPreRender="grdItemInformation_OU_PreRender" OnItemDataBound="grdItemInformation_OU_ItemDataBound"
                    OnItemCreated="grdItemInformation_OU_ItemCreated">
                    <MasterTableView EditMode="InPlace" Width="100%">
                        <Columns>
                            <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grd_OU_ToggleRowSelection"
                                        AutoPostBack="True" TabIndex="2" />
                                </ItemTemplate>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grd_OU_ToggleSelectedState"
                                        AutoPostBack="True" />
                                </HeaderTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridNumericColumn DataField="OrganizationUnitID" HeaderText="Organization Unit ID"
                                UniqueName="OrganizationUnitID" Visible="false" />
                            <telerik:GridBoundColumn DataField="OrganizationUnitCode" HeaderText="Organization Unit Code"
                                DataType="System.String" UniqueName="OrganizationUnitCode" ReadOnly="true" HeaderStyle-Width="130px"
                                HeaderStyle-Font-Italic="true" Visible="false" />
                            <telerik:GridBoundColumn DataField="OrganizationUnit" HeaderText="Organization Unit"
                                DataType="System.String" UniqueName="OrganizationUnit" ReadOnly="true" HeaderStyle-Width="200px"
                                HeaderStyle-Font-Italic="true" />
                            <telerik:GridDropDownColumn DataField="LevelID" HeaderText="Lead Time" UniqueName="LevelID"
                                DataType="System.Byte" HeaderStyle-Width="130px" ListTextField="Description"
                                ListValueField="LevelID" DataSourceID="dsLevel" />
                            <telerik:GridBoundColumn DataField="ReorderLevel" HeaderText="Reorder Level" DataType="System.Decimal"
                                HeaderStyle-Width="100px" UniqueName="ReorderLevel" ItemStyle-HorizontalAlign="Right"
                                HeaderStyle-Font-Bold="true" Visible="false" />
                            <telerik:GridNumericColumn DataField="AverageConsumption" UniqueName="AverageConsumption"
                                HeaderText="Avg. Consumption" ItemStyle-HorizontalAlign="Right" DataType="System.Decimal"
                                HeaderStyle-Width="100px" />
                            <telerik:GridNumericColumn DataField="LeadStock" UniqueName="LeadStock" HeaderText="Lead Stock"
                                ItemStyle-HorizontalAlign="Right" DataType="System.Decimal" HeaderStyle-Width="100px" />
                            <telerik:GridNumericColumn DataField="SafetyStock" UniqueName="SafetyStock" HeaderText="Safety Stock (in Days)"
                                ItemStyle-HorizontalAlign="Right" DataType="System.Int32" HeaderStyle-Width="100px" />
                            <telerik:GridNumericColumn DataField="Stocks" UniqueName="Stocks" HeaderText="Stock in Days"
                                ItemStyle-HorizontalAlign="Right" DataType="System.Int32" HeaderStyle-Width="100px" />
                            <telerik:GridBoundColumn DataField="ReorderQuantity" HeaderText="Reorder Units" DataType="System.Decimal"
                                HeaderStyle-Width="100px" UniqueName="ReorderQuantity" ItemStyle-HorizontalAlign="Right"
                                HeaderStyle-Font-Bold="false" />
                            <telerik:GridNumericColumn DataField="ReorderPoint" HeaderText="Reorder Point" DataType="System.Int32"
                                HeaderStyle-Width="100px" UniqueName="ReorderPoint" ItemStyle-HorizontalAlign="Right"/>
                            <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                Visible="false" />
                            <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" DataType="System.String"
                                UniqueName="CompanyCode" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                                Visible="false" />
                            <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                UniqueName="Company" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"   ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"  ReadOnly="true" 
                                 HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="true" />
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </telerik:RadPageView>
            <telerik:RadPageView ID="pgvWHItemInformation" runat="server" SkinID="Logistic_RadPageView_Without_Border"
                Visible="false">
                <telerik:RadGrid ID="grdItemInformation_WH" runat="server" Height="290px" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                    AllowMultiRowEdit="true" OnPreRender="grdItemInformation_WH_PreRender" OnItemDataBound="grdItemInformation_WH_ItemDataBound"
                    OnItemCreated="grdItemInformation_WH_ItemCreated" Visible="false">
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
                                UniqueName="WarehouseCode" ReadOnly="true" HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="Warehouse" HeaderText="Warehouse" DataType="System.String"
                                UniqueName="Warehouse" ReadOnly="true" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="Warehouse1" HeaderText="Warehouse(Org. Lang.)"
                                DataType="System.String" UniqueName="Warehouse1" ReadOnly="true" HeaderStyle-Width="250px"
                                HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ReorderLevel" HeaderText="Reorder Level" DataType="System.Decimal"
                                HeaderStyle-Width="100px" UniqueName="ReorderLevel" ItemStyle-HorizontalAlign="Right"
                                HeaderStyle-Font-Bold="true" />
                            <telerik:GridBoundColumn DataField="ReorderQuantity" HeaderText="Reorder Units" DataType="System.Decimal"
                                HeaderStyle-Width="100px" UniqueName="ReorderQuantity" ItemStyle-HorizontalAlign="Right"
                                HeaderStyle-Font-Bold="false" />
                            <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                Visible="false" />
                            <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" DataType="System.String"
                                UniqueName="CompanyCode" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                UniqueName="Company" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="Company1" HeaderText="Company (Org. Lang.)" DataType="System.String"
                                UniqueName="Company1" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"   ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"  ReadOnly="true" 
                                 HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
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
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="4" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="5" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="6" />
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
    <asp:SqlDataSource ID="dsLevel" runat="server" OnInit="dsLevel_Init"></asp:SqlDataSource>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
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
