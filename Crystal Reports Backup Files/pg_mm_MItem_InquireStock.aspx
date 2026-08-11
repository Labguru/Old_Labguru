<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MItem_InquireStock.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MItem_InquireStock" Theme="MetaCubeSkin"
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

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmInquireStock" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- %><telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdStockInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdStockInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdStockInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemDescription" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtntemCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtntemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemDescription" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOUDescription" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompany">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyDescription" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOUCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtStoragelocationcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfStoragelcoationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStoragelocationcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStoragelocation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnStoragelocation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnStoragelocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfStoragelcoationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStoragelocationcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStoragelocation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtStoragebincode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfStorageBinID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStoragebincode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStoragebin" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnStoragebin">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnStoragebin" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfStorageBinID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStoragebincode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStoragebin" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtStorageSectioncode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfStorageSectionID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStorageSectioncode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStorageSection" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnStorageSection">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnStorageSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfStorageSectionID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStorageSectioncode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtStorageSection" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtwarehouseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWarehouse">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStockType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbStockType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbStockSubType" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                    Text="INQUIRE STOCK"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlSearchCriteria" runat="server">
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
                            <asp:Label ID="lblItemCode" runat="server" Text="Item"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemCode" runat="server" TabIndex="1" SkinID="Logistic_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfItemID" runat="server" />
                            <asp:ImageButton TabIndex="-1" ID="imgbtntemCode" OnClick="imgbtntemCode_Click" runat="server"
                                ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCompanyCode" runat="server" TabIndex="2" SkinID="Logistic_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtCompanyCode_TextChanged" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCompany" OnClick="imgbtnCompany_Click" runat="server"
                                ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompanyDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOUCode" runat="server" TabIndex="3" SkinID="Logistic_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtOUCode_TextChanged" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOUID" runat="server" />
                            <asp:ImageButton TabIndex="-1" ID="imgbtnOU" OnClick="imgbtnOU_Click" runat="server"
                                ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOUDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblwarehouse" runat="server" Text="Warehouse"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtwarehouseCode" runat="server" TabIndex="4" SkinID="Logistic_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtwarehouseCode_TextChanged" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfWarehouseID" runat="server" />
                            <asp:ImageButton TabIndex="-1" ID="imgbtnWarehouse" OnClick="imgbtnWarehouse_Click"
                                runat="server" ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtwarehouseDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblStoragelocationcode" runat="server" Text="Storage location"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtStoragelocationcode" SkinID="Logistic_Text_Mid" runat="server"
                                AutoPostBack="true" OnTextChanged="txtStorageLocationCode_TextChanged" AutoCompleteType="Disabled"
                                TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnStoragelocation" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnStorageLocationCode_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtStoragelocation" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfStoragelcoationID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblStorageSectioncode" runat="server" Text="Storage section"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtStorageSectioncode" SkinID="Logistic_Text_Mid" runat="server"
                                AutoPostBack="true" OnTextChanged="txtStorageSectionCode_TextChanged" AutoCompleteType="Disabled"
                                TabIndex="6">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnStorageSection" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnStorageSectionCode_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtStorageSection" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfStorageSectionID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblStockType" runat="server" Text="Stock type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbStockType" TabIndex="7" runat="server"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbStockType_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblStockSubType" runat="server" Text="Stock sub type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbStockSubType" TabIndex="8" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblStoragebin" runat="server" Text="Storage bin"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtStoragebincode" SkinID="Logistic_Text_Mid" runat="server"
                                AutoPostBack="true" OnTextChanged="txtStoragebincode_TextChanged" AutoCompleteType="Disabled"
                                TabIndex="9">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnStoragebin" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnStoragebin_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtStoragebin" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfStorageBinID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblStockStatus" runat="server" Text="Stock status"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbStockStatus" TabIndex="10" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td colspan="2" style="padding-right: 3%;" align="right">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" CssClass="btn_LightBlue"
                                ValidationGroup="GetValidation" CommandName="GetDetail" TabIndex="11" OnClick="btnGetDetail_Click" />
                        </td>
                        <td colspan="4" style="padding-right: 3%;" align="right">
                            <asp:Button ID="btnPriceList" runat="server" Text="View Item Price List Report" CssClass="btn_LightBlue"
                                ValidationGroup="GetValidation" CommandName="GetDetail" TabIndex="12" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Stock Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel">
                </asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <br />
            <telerik:RadGrid ID="grdStockInformation" runat="server" Height="320px" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                OnCustomAggregate="grdStockInformation_CustomAggregate" ShowFooter="true" OnPreRender="grdAccountingInformation_PreRender" OnItemDataBound="grdStockInformation_ItemDataBound">
                <MasterTableView Width="100%" TableLayout="Auto">
                    <Columns>
                        <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode"
                            HeaderText="OU Code" DataType="System.String" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit"
                            HeaderText="Organization Unit" DataType="System.String" HeaderStyle-Width="150px"
                            HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="OrganizationUnit1" UniqueName="OrganizationUnit1"
                            HeaderText="Organization Unit (Org. Lang.)" DataType="System.String" HeaderStyle-Width="150px"
                            HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="WarehouseCode" UniqueName="WarehouseCode" HeaderText="WH Code"
                            DataType="System.String" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Warehouse" UniqueName="Warehouse" HeaderText="Warehouse"
                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Warehouse1" UniqueName="Warehouse1" HeaderText="Warehouse (Org. Lang.)"
                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="CurrentStock" HeaderText="Available Stock" UniqueName="CurrentStock"
                            DataType="System.Double" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true"
                            ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top"
                            Aggregate="Custom" FooterText="Total : " FooterStyle-VerticalAlign="Top" />
                        <telerik:GridBoundColumn DataField="ActualCurrentStock" HeaderText="Actual Stock"
                            UniqueName="ActualCurrentStock" DataType="System.Double" HeaderStyle-Width="120px"
                            HeaderStyle-Font-Italic="true" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right"
                            ItemStyle-VerticalAlign="Top" Aggregate="Custom" FooterText="Total : " />
                        <telerik:GridBoundColumn DataField="Cost" HeaderText="Cost" UniqueName="Cost" DataType="System.Double"
                            HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" ItemStyle-HorizontalAlign="Right"
                            ItemStyle-VerticalAlign="Top" Visible="false" />
                        <telerik:GridBoundColumn DataField="StockValue" HeaderText="Stock Value" UniqueName="StockValue"
                            DataType="System.Double" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                            Aggregate="Custom" FooterText="Total : " ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right"
                            FooterStyle-VerticalAlign="Top" ItemStyle-VerticalAlign="Top" Visible="false" />
                        <telerik:GridBoundColumn DataField="CompanyCode" UniqueName="CompanyCode" HeaderText="Company Code"
                            DataType="System.String" HeaderStyle-Width="110px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Company" UniqueName="Company" HeaderText="Company"
                            DataType="System.String" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Company1" UniqueName="Company1" DataType="System.String"
                            HeaderText="Company (Org. lang.)" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="StockType" UniqueName="StockType" HeaderText="Stock Type"
                            DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true"
                            Visible="true" />
                        <telerik:GridBoundColumn DataField="StockSubType" UniqueName="StockSubType" HeaderText="Stock Sub Type"
                            DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true"
                            Visible="true" />
                        <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="Stock Status"
                            DataType="System.String" HeaderStyle-Width="80px" HeaderStyle-Font-Italic="true"
                            Visible="true" />
                        <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                            Visible="false" />
                        <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" DataType="System.String"
                            HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" Visible="false" />
                        <telerik:GridBoundColumn DataField="Item1" UniqueName="Item1" Visible="false" HeaderText="Item (Org. Lang.)"
                            DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
    </div>
    <%--<div class="Control_Holder_Head"> 
                <h3 class="trigger"><a>Optional Link</a></h3> 
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>                                
                                <asp:LinkButton ID="lnkbtnItemPlanningDetails" runat="server">Item Planning Details</asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnMaintainItemOrderDetails" runat="server">Maintain Item Order Details</asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAdditionalInformation" runat="server">Additional Information</asp:LinkButton>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnItemSpecificAttributeMapping" runat="server">Item Specific Attribute Mapping</asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnInqueryStock" runat="server">Inquery Stock</asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </div>
            
            </div> --%>
    <br />
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <%--<asp:Button ID="btnRefresh" runat="server" Visible="false" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />--%>
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="12" />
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
                            SkinID="Metacube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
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
    </telerik:RadToolTip>
    <%-- <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Enter a stock item, the material must have a material master record with a material type that allows quantities to search. "></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    </form>
<script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
</body>
</html>
