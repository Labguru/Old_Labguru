<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_TBarcodeWise_ClosingStock.aspx.cs"
    Inherits="DentaSoft.Reports1.pg_mm_TBarcodeWise_ClosingStock" EnableEventValidation="true"
    Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
   <%-- //TEST--%>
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
    <form id="frmMM_TGoodsRecept_TCD" runat="server" defaultbutton="btnrdwinClose">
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
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdPendingGoodsReceipt">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPendingGoodsReceipt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbType" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="imgbtnItem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPendingGoodsReceipt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="BARCODE WISE CLOSING STOCK"></asp:Label>
                </td>
                <td class="Screen_Help" align="center" style="display: none;">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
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
                                <asp:Label ID="LblType" runat="server" Text="Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbType" runat="server" SkinID="Logistic_Combo_Without_Width" TabIndex="1">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="Live With Shelves" Value="1" Selected="True"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="T-1  Without Shelves" Value="0"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="T-1 With Supplier" Value="2"></telerik:RadComboBoxItem>
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnit" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Logistic_Combo_Without_Width"
                                    Width="120PX" TabIndex="2">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtItemCode" runat="server" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged" SkinID="Logistic_Text_Mid" TabIndex="3">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnItem" runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnItem_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfItemID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtItem" runat="server" SkinID="Logistic_Text_ReadOnly">
                                </telerik:RadTextBox>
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
            <telerik:RadGrid ID="grdPendingGoodsReceipt" runat="server" OnPreRender="grdPendingGoodsReceipt_PreRender"
                AllowMultiRowEdit="true" Height="500px" AutoGenerateColumns="false" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow_Pagging"
                GridLines="Both" OnNeedDataSource="grdPendingGoodsReceipt_NeedDataSource" OnItemCommand="grdPendingGoodsReceipt_ItemCommand"
                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" OnPageIndexChanged="grdPendingGoodsReceipt_PageIndexChanged"
                AllowPaging="true" ShowFooter="true" PageSize="50" ExportSettings-ExportOnlyData="true" 
                ExportSettings-IgnorePaging="true" OnItemCreated="grdPendingGoodsReceipt_ItemCreated">
                <ExportSettings FileName="BarcodeWiseClosingStock" IgnorePaging="true">
                    <Excel FileExtension="xls" />
                    <Pdf PageTitle="Report" Title="Report" />
                </ExportSettings>
                <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle"
                    CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found." GridLines="Both"
                    GroupLoadMode="Client" ShowGroupFooter="true">
                    <%--<CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                            Style="color: #9a9681" NoMasterRecordsText="No Data Found." runat="server" />
                    </CommandItemTemplate>--%>

                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server" GridLines="Both"
                            Text="Export to Excel" /><%--OnClick="gridBtnExcel_Click"--%>
                    </CommandItemTemplate>
                    <Columns>
                        <telerik:GridBoundColumn DataField="Source" UniqueName="Source"
                            HeaderText="Source" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true" />
                        <telerik:GridBoundColumn DataField="TransactionNo" UniqueName="TransactionNo"
                            HeaderText="Transaction No" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true" />
                        <telerik:GridBoundColumn DataField="Inward Date" UniqueName="Inward Date"
                            HeaderText="Inward Date" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                            DataFormatString="{0:dd-MM-yyyy}" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                            ReadOnly="true" />
                         <telerik:GridBoundColumn DataField="GoodReceiptDate" UniqueName="GoodReceiptDate"
                            HeaderText="Goods Receipt Date" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                            DataFormatString="{0:dd-MM-yyyy}" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                            ReadOnly="true" />
                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                            HeaderStyle-Width="70px">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" ReadOnly="true"
                            HeaderStyle-Width="350px">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="ArticleNo" UniqueName="ArticleNo" HeaderText="Article No." ReadOnly="true"
                            HeaderStyle-Width="110px">
                        </telerik:GridBoundColumn>
                          <telerik:GridBoundColumn DataField="UOM Group" UniqueName="UOM Group" HeaderText="UOM Group" ReadOnly="true"
                            HeaderStyle-Width="110px">
                        </telerik:GridBoundColumn>
                         <telerik:GridBoundColumn DataField="Base UOM" UniqueName="Base UOM" HeaderText="Base UOM " ReadOnly="true"
                            HeaderStyle-Width="110px">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="ItemGroup" UniqueName="ItemGroup" HeaderText="Item Group" ReadOnly="true"
                            HeaderStyle-Width="110px">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="ItemSubGroup" UniqueName="ItemSubGroup" HeaderText="Item Sub Group" ReadOnly="true"
                            HeaderStyle-Width="110px">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="Storagelocation" UniqueName="Storagelocation" HeaderText="Storage location" ReadOnly="true"
                            HeaderStyle-Width="110px">
                        </telerik:GridBoundColumn>



                        <telerik:GridBoundColumn DataField="Barcode No" UniqueName="Barcode No" ReadOnly="true"
                            HeaderText="Barcode No" HeaderStyle-Width="100px">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="Shelves" UniqueName="Shelves" HeaderText="Shelves"
                            DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true" />

                        <telerik:GridBoundColumn DataField="Consumable Units" UniqueName="Consumable Units" HeaderText="Consumable Units"
                            HeaderStyle-Width="103px" ReadOnly="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Consumed Units" UniqueName="Consumed Units" HeaderText="Consumed Units"
                            HeaderStyle-Width="95px" DataFormatString="{0:F}" ReadOnly="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="AvailableUnits" UniqueName="AvailableUnits" HeaderText="AvailableUnits"
                            HeaderStyle-Width="100px" DataFormatString="{0:F}" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate"
                            HeaderStyle-Width="100px" DataFormatString="{0:F}" ReadOnly="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Total" UniqueName="Total" HeaderText="Total"
                            HeaderStyle-Width="100px" DataFormatString="{0:F}" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="LotNo" UniqueName="LotNo"
                            HeaderText="Lot No." HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                            ReadOnly="true" />
                        <telerik:GridBoundColumn DataField="LotNoExpiryDate" UniqueName="LotNoExpiryDate"
                            HeaderText="Expiry Date" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                            DataFormatString="{0:dd-MM-yyyy}" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                            ReadOnly="true" />
                        <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier"
                            HeaderText="Supplier" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                            ReadOnly="true" />
                         <telerik:GridBoundColumn DataField="GoodReceiptNo" UniqueName="GoodReceiptNo"
                            HeaderText="GoodReceipt No" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                            ReadOnly="true" />


                    </Columns>
                </MasterTableView>
                <ClientSettings AllowKeyboardNavigation="true">
                    <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                        UseStaticHeaders="true" />
                    <KeyboardNavigationSettings FocusKey="G" />
                </ClientSettings>
                <GroupingSettings RetainGroupFootersVisibility="true" />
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
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
