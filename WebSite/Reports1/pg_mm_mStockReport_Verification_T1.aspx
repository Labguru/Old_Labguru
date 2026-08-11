<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_mStockReport_Verification_T1.aspx.cs"
    Inherits="DentaSoft.Reports.pg_mm_mStockReport_Verification_T1" Theme="MetaCubeSkin"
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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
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
                <telerik:AjaxSetting AjaxControlID="grdStockVerifications">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdStockVerifications" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkOuwise">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTransactionType" UpdatePanelRenderMode="Inline" />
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
                    <asp:Label ID="lblScreenInformation" runat="server" Text="STOCK REPORT VERIFICATION T-1" SkinID="ScreenInformation"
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
                    <td class="TD1_7"></td>
                    
                </tr>
                <tr>
                     <td>
                        <asp:CheckBox ID="chkOuwise" runat="server" Text="Show OU Wise" TabIndex="-1" OnCheckedChanged="chkOuwise_CheckedChanged" AutoPostBack="true" />
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbType" runat="server" TabIndex="1" Enabled="false">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="Both" Selected="true" />
                                <telerik:RadComboBoxItem Value="1" Text="Inwards" />
                                <telerik:RadComboBoxItem Value="2" Text="Outwards" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblTransitonType" runat="server" Text="Transaction Type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbTransactionType" runat="server" TabIndex="1" DropDownWidth="350px">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="SELECT STOCK INWARD TYPE FROM THE BELOW LIST" Selected="true" ForeColor="Green" Font-Bold="true" BorderStyle="Inset" />
                                <telerik:RadComboBoxItem Value="1" Text="01. Opening" />
                                <telerik:RadComboBoxItem Value="2" Text="02. Purchase" />
                                <telerik:RadComboBoxItem Value="3" Text="03. Sale Return" />
                                <telerik:RadComboBoxItem Value="4" Text="04. Stock Receipt In-Transit" />
                                <telerik:RadComboBoxItem Value="5" Text="05. Stock Receipt" />
                                <telerik:RadComboBoxItem Value="6" Text="06. New Kit" />
                                <telerik:RadComboBoxItem Value="7" Text="07. Consumption Return" />
                                <telerik:RadComboBoxItem Value="8" Text="08. Asset Return" />
                                <telerik:RadComboBoxItem Value="9" Text="09. Open kit Item" />
                                <telerik:RadComboBoxItem Value="10" Text="10. Item Kit Return" />
                                <telerik:RadComboBoxItem Value="20" Text="11. Produce Item" />
                                <telerik:RadComboBoxItem Value="0" Text="Coming Soon" Visible="false" />
                                <telerik:RadComboBoxItem Value="0" Text="SELECT STOCK OUTWARD TYPE FROM THE BELOW LIST" Selected="true" ForeColor="Red" Font-Bold="true" BorderStyle="Inset" />
                                <telerik:RadComboBoxItem Value="11" Text="01. Consumption" />
                                <telerik:RadComboBoxItem Value="12" Text="02. Sale" />
                                <telerik:RadComboBoxItem Value="13" Text="03. New Kit Generate" />
                                <telerik:RadComboBoxItem Value="14" Text="04. Stock Transfer In-Transit" />
                                <telerik:RadComboBoxItem Value="15" Text="05. Stock Transfer" />
                                <telerik:RadComboBoxItem Value="16" Text="06. Purchase Return" />
                                <telerik:RadComboBoxItem Value="17" Text="07. Asset Movement" />
                                <telerik:RadComboBoxItem Value="18" Text="08. MISC/Item Scrap Consumption" />
                                <telerik:RadComboBoxItem Value="19" Text="09. Open Kit Item" />
                                <telerik:RadComboBoxItem Value="21" Text="10. Produce Item" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                   
                 
                     <td>
                        <asp:Label ID="Label2" runat="server" Text="From Date"></asp:Label></td>

                    <td>
                        <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Logistic_DTP"
                            TabIndex="2">
                        </telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Label ID="Label4" runat="server" Text="To Date"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Logistic_DTP" TabIndex="3">
                        </telerik:RadDatePicker>
                    </td>
                     <td align="right" colspan="9">
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_LightBlue" Text="Get Detail"
                            TabIndex="10" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                    </td>
                </tr>
                <tr>
                    
                    <td style="display: none;">
                        <asp:Label ID="Label3" runat="server" Text="Transaction Number"></asp:Label>
                    </td>
                    <td style="display: none;">
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtTransactionNumber" runat="server" TabIndex="2">
                        </telerik:RadTextBox>
                    </td>
                   

                   
                </tr>
                <tr style="display: none;">

                    <td>
                        <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCode" TabIndex="3" AutoCompleteType="Disabled"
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
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCode" TabIndex="4"
                            AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemType" runat="server" OnClick="imgbtnItemType_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly" Visible="true"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr style="display: none;">
                    <td>
                        <asp:Label ID="lblItemGroup" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCode" TabIndex="5"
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

                </tr>
                <tr style="display: none;">
                    <td>
                        <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                            TextAlign="Right" TabIndex="7" />
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbDuration" runat="server"
                            OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true"
                            TabIndex="6">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="From" OnCheckedChanged="optCustomRange_CheckedChanged"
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
                    <td style="display: none;">
                        <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                    </td>
                    <td style="display: none;">
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbStatus" runat="server">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td style="display: none;">
                        <asp:Label ID="Label1" runat="server" Text="Barcode No."></asp:Label>
                    </td>
                    <td style="display: none;">
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtBarcodeNo" runat="server" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td style="display: none;"></td>

                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />
                    <telerik:RadGrid ID="grdStockVerifications" runat="server" OnPreRender="grdStockVerifications_PreRender" HeaderStyle-Width="150px"
                        Skin="Simple" AllowMultiRowEdit="true" Height="455px" AutoGenerateColumns="true" OnColumnCreated="grdStockVerifications_ColumnCreated"
                        OnNeedDataSource="grdStockVerifications_NeedDataSource" TabIndex="-1" GridLines="Both" ShowFooter="true" FooterStyle-Font-Bold="true"
                        SkinID="Logistic_Grid_StockReport_AutoColumns" OnItemCommand="grdStockVerifications_ItemCommand"
                        AllowPaging="true" PageSize="25" OnPageIndexChanged="grdStockVerifications_PageIndexChanged" OnItemCreated="grdStockVerifications_ItemCreated"
                        ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">
                        <ExportSettings FileName="Transaction Without Shelves">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%">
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
                            Width="45px" CommandName="Clear" TabIndex="12" Visible="false" OnClick="btnClear_Click " />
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
