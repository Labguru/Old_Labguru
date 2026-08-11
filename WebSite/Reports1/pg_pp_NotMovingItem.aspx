<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_NotMovingItem.aspx.cs"
    Inherits="DentaSoft.Reports1.pg_pp_NotMovingItem" Theme="MetaCubeSkin"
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
    <form id="frmMJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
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
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdJobCartInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnItemCategory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnItemType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnItemGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="NON MOVING ITEMS" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobEntryRegister" runat="server">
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
                                <asp:Label ID="lblSource" runat="server" Text="Source"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbSource" runat="server"
                                    TabIndex="1">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="All" />
                                        <telerik:RadComboBoxItem Value="5006" Text="Good Reciept" />
                                        <telerik:RadComboBoxItem Value="5043" Text="Transfer" />
                                        <telerik:RadComboBoxItem Value="5164" Text="Consumption" />
                                        <telerik:RadComboBoxItem Value="5174" Text="Asset" />
                                        <telerik:RadComboBoxItem Value="5193" Text="Miscellaneous Outward" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td class="TD_New1">
                                <asp:Label ID="lblDuration" runat="server" Text="Duration"></asp:Label>
                            </td>
                            <td class="TD1_1" colspan="1">
                                <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbDuration" runat="server" TabIndex="2">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="365" Text="Last 1 Year" />
                                        <telerik:RadComboBoxItem Value="275" Text="Last 9 Months" />
                                        <telerik:RadComboBoxItem Value="180" Text="Last 6 Months" />
                                        <telerik:RadComboBoxItem Value="90" Text="Last 3 Months" />
                                        <telerik:RadComboBoxItem Value="30" Text="Last 30 Days" Selected="true" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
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
                                <%--</td>
                            <td>--%>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnItemType" runat="server" OnClick="imgbtnItemType_Click"
                                    ImageUrl="../Image/Component_Search.png" />
                                <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:CheckBox ID="chkShowGroupTotal" Visible="false" runat="server" Text="Show Group Total" />
                            </td>
                        </tr>
                        <tr>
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
                                <%--</td>
                            <td>--%>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategory" runat="server" OnClick="imgbtnItemCategory_Click"
                                    ImageUrl="../Image/Component_Search.png" />
                                <asp:HiddenField ID="hdfItemCategoryID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtItemCategory" runat="server" SkinID="Logistic_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>

                            </td>
                            <td colspan="1" align="right">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_LightBlue"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="7" />
                            </td>
                            <td colspan="1" align="right">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="8" />
                                </asp:Panel>
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Non Moving Items" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>

            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <br />
                    <telerik:RadGrid ID="grdJobCartInformation" runat="server" Skin="Simple"
                        AllowMultiRowEdit="false" Height="400px" AutoGenerateColumns="true" GridLines="Both" HeaderStyle-Width="150px"
                        AllowPaging="false" AllowCustomPaging="false"
                        TabIndex="-1" OnItemCreated="grdJobCartInformation_ItemCreated">
                        <ExportSettings>
                            <Excel Format="Html" FileExtension=".xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel" />
                            </CommandItemTemplate>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>

                    </telerik:RadGrid>
                </asp:Panel>
            </div>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
