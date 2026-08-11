<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MSearchScanDocumentDetail.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MSearchScanDocumentDetail" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
`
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
<body>
    <form id="frmMSearchScanDocumentDetail" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                     <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdtrvwFolder">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbFolderSelection" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbFolderSelection">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtrvwFolder" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchScanDocumentDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchScanDocumentDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>         
            <telerik:AjaxSetting AjaxControlID="btnDownload">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchScanDocumentDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
              <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchScanDocumentDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchScanDocumentDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbBusinessProcess">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchScanDocumentDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDocumentTemplateID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdtrvwBusinessProcess">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchScanDocumentDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDocumentTemplateID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchImage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbDocumentTemplate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDocumentTemplateID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchScanDocumentDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdMSearchImage">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdMSearchScanDocumentDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdMSearchScanDocumentDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdbiScanDocument" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="SEARCH SCAN DOCUMENT DETAIL"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadTabStrip ID="rdtabDetailInformation" runat="server" MultiPageID="rdmulpageDetailInformation"
                            SkinID="Pages_RadTabStrip" SelectedIndex="0">
                            <Tabs>
                                <telerik:RadTab Text="Attribute Information" PageViewID="pgvAttributeInformation"
                                    Selected="true" TabIndex="10">
                                </telerik:RadTab>
                                <telerik:RadTab Text="Scan Document Information" PageViewID="pgvScanDocumentInformation"
                                    TabIndex="11">
                                </telerik:RadTab>
                            </Tabs>
                        </telerik:RadTabStrip>
                        <telerik:RadMultiPage ID="rdmulpageDetailInformation" runat="server" Height="500px"
                            SelectedIndex="0" SkinID="Pages_MultiPage">
                            <telerik:RadPageView ID="pgvAttributeInformation" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                <asp:Panel ID="pnlSearchScanDocumentDetailInformation" runat="server">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1">
                                            </td>
                                            <td class="TD3">
                                            </td>
                                            <td class="TD4">
                                            </td>
                                            <td class="TD5">
                                            </td>
                                            <td class="TD6">
                                            </td>
                                            <td class="TD1">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBusinessProcess" runat="server" Text="Business Process"></asp:Label>
                                            </td>
                                            <td colspan="4">
                                                <telerik:RadComboBox ID="cmbBusinessProcess" runat="server" TabIndex="1" SkinID="Pages_Combo">
                                                    <Items>
                                                        <telerik:RadComboBoxItem runat="server" Selected="True" Text="" Value="0" />
                                                    </Items>
                                                    <ItemTemplate>
                                                        <div id="div2">
                                                            <telerik:RadTreeView runat="server" ID="rdtrvwBusinessProcess" DataSourceID="dsMainMenu"
                                                                DataFieldID="SoftwareSubComponentID" DataFieldParentID="ParentID" DataTextField="SoftwareSubComponent"
                                                                DataValueField="SoftwareSubComponentID" OnNodeClick="NodeClick_Click">
                                                                <DataBindings>
                                                                    <telerik:RadTreeNodeBinding TextField="SoftwareSubComponent" Expanded="true" Checked="true"
                                                                        Checkable="true" />
                                                                </DataBindings>
                                                            </telerik:RadTreeView>
                                                        </div>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                                <%--  <asp:RequiredFieldValidator ID="rqfvBusinessProcess" runat="server" ControlToValidate="cmbBusinessProcess"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> --%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDocumentTemplate" runat="server" Text="Document Template"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbDocumentTemplate" runat="server" AutoPostBack="true"
                                                    TabIndex="2" SkinID="Pages_Combo" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="500px" OnSelectedIndexChanged="cmbDocumentTemplate_SelectedIndexChanged">
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                                <%-- <asp:RequiredFieldValidator ID="rqfvDocumentTemplate" runat="server" ControlToValidate="txtDocumentTemplate"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> --%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    AutoCompleteType="Disabled" TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> --%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="4">
                                                    <Calendar ID="Calendar1" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                                                        ViewSelectorText="x">
                                                    </Calendar>
                                                    <DatePopupButton HoverImageUrl="" ImageUrl="" TabIndex="5" runat="server" />
                                                    <DateInput ID="DateInput1" runat="server" DateFormat="M/d/yyyy" DisplayDateFormat="M/d/yyyy">
                                                    </DateInput>
                                                </telerik:RadDatePicker>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblToDate" runat="server" Text="To Date"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="6">
                                                    <Calendar ID="Calendar2" runat="server" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False"
                                                        ViewSelectorText="x">
                                                    </Calendar>
                                                    <DatePopupButton HoverImageUrl="" ImageUrl="" TabIndex="7" runat="server" />
                                                    <DateInput ID="DateInput2" runat="server" DateFormat="M/d/yyyy" DisplayDateFormat="M/d/yyyy">
                                                    </DateInput>
                                                </telerik:RadDatePicker>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                            </td>
                                            <td valign="top">
                                                <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                                            </td>
                                            <td colspan="3">
                                                <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Pages_Text_Remark" Height="14px"
                                                    AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="8">
                                                </telerik:RadTextBox>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                                    CommandName="GetDetail" TabIndex="9" OnClick="btnGetDetail_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                                <div class="Control_Holder_Head">
                                    <h3 class="trigger">
                                        <a>
                                            <asp:Label ID="lblSectionHeader5" runat="server" Text="Search Detail"></asp:Label>
                                        </a>
                                    </h3>
                                </div>
                                <%--OnItemDeleted="grdWarehouseMapping_ItemDeleted" --%>
                                <telerik:RadGrid ID="grdMSearchScanDocumentDetail" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnNeedDataSource="grdMSearchScanDocumentDetail_NeedDataSource"
                                    AutoGenerateColumns="False" GridLines="None" AllowMultiRowEdit="true" OnPreRender="grdMSearchScanDocumentDetail_PreRender"
                                    OnItemDataBound="grdMSearchScanDocumentDetail_ItemDataBound">
                                    <MasterTableView CommandItemDisplay="None">
                                        <Columns>
                                            <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                HeaderStyle-Width="10px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                UniqueName="Select">                                            
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridBoundColumn DataField="Attribute" HeaderText="Attribute" DataType="System.String"
                                                HeaderStyle-Width="150px" ReadOnly="true" UniqueName="Attribute">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDropDownColumn DataField="ConsiderFieldValueID" HeaderText="Consider Field Value"
                                                DataType="System.Int16" HeaderStyle-Width="100px" UniqueName="ConsiderFieldValueID"
                                                ListTextField="Description" ListValueField="ConsiderFieldValueID" DataSourceID="dsConsiderFieldValue">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridDropDownColumn DataField="PageSideID" UniqueName="PageSideID" HeaderText="Page Side"
                                                HeaderStyle-Width="100px" DataType="System.String" ListTextField="Description"
                                                ListValueField="PageSideID" DataSourceID="dsPageSide">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="PageSide" UniqueName="PageSide" HeaderText="PageSide"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false" />
                                            <telerik:GridDropDownColumn DataField="FromPageNumberID" UniqueName="FromPageNumberID"
                                                HeaderText="From Page Number" HeaderStyle-Width="100px" DataType="System.String"
                                                ListTextField="Description" ListValueField="PageNumberID" DataSourceID="dsPageNumber">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="FromPageNumber" UniqueName="FromPageNumber" HeaderText="PageNumber"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Byte" Visible="false" />
                                            <telerik:GridDropDownColumn DataField="ToPageNumberID" UniqueName="ToPageNumberID"
                                                HeaderText="To Page Number" HeaderStyle-Width="100px" DataType="System.String"
                                                ListTextField="Description" ListValueField="PageNumberID" DataSourceID="dsPageNumber">
                                            </telerik:GridDropDownColumn>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                                <table class="OperationButton_Table" border="0">
                                    <tr>
                                        <td align="right" valign="middle">
                                            <asp:Panel ID="pnlOperationButton" runat="server">                                               
                                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                                                    Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="13" />
                                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                                    Width="45px" CommandName="Clear" TabIndex="14" OnClick="btnClear_Click" />
                                                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                                                    Width="45px" CommandName="Delete" TabIndex="15" Enabled="false" />
                                                <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                                                    Width="55px" CommandName="Refresh" TabIndex="16" OnClick="btnRefresh_Click" />
                                                
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </telerik:RadPageView>
                            <telerik:RadPageView ID="pgvScanDocumentInformation" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                <table class="PanelTable" >
                                    <tr>
                                        <td valign="top" style="width: 25%">
                                            <telerik:RadGrid ID="grdMSearchImage" runat="server" AutoGenerateColumns="false"
                                                SkinID="Pages_Grid_Without_Height_NoAddRow" AllowPaging="True" GridLines="None"
                                                AllowMultiRowEdit="true" OnNeedDataSource="grdMSearchImage_NeedDataSource" OnPreRender="grdMSearchImage_PreRender"
                                                OnItemCommand="grdMSearchImage_ItemCommand" OnItemDataBound="grdMSearchImage_ItemDataBound"
                                                 Height="500px">
                                                <MasterTableView CommandItemDisplay="None">
                                                    <Columns>
                                                        <%-- <telerik:GridBoundColumn DataField="" HeaderText="Sr. No"
                                                    DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true" 
                                                    UniqueName="SrNo" >
                                                </telerik:GridBoundColumn> --%>
                                                        <telerik:GridBoundColumn DataField="ImageName" HeaderText="File Name" DataType="System.String"
                                                            HeaderStyle-Width="250px" ReadOnly="true" UniqueName="ImageName" HeaderStyle-HorizontalAlign="Center">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                                <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                                                    <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                                    <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                                </ClientSettings>
                                            </telerik:RadGrid>
                                        </td>
                                        <td style="width: 75%" valign="top">
                                            <telerik:RadBinaryImage ID="rdbiScanDocument" runat="server" AutoAdjustImageControlSize="false" 
                                                                Height="500px" AlternateText="No Image Found !!" ImageAlign="Top" ResizeMode="None"
                                                                EnableViewState="true" />
                                        </td>
                                    </tr>
                                </table>
                                <table class="OperationButton_Table" border="0">
                                    <tr>
                                    <td>
                                    <asp:Label ID="lblSelectFolder" runat="server" Text="Select Folder"></asp:Label>
                                    </td>
                                    <td>
                                      <telerik:RadComboBox ID="cmbFolderSelection" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                Width="250px" TabIndex="4" Height="250px">
                                <items>
                                    <telerik:RadComboBoxItem runat="server" Selected="True" Text="" Value="0" />
                                </items>
                                <itemtemplate>
                                    <div id="div2">
                                        <telerik:RadTreeView runat="server" ID="rdtrvwFolder" OnNodeClick="Node1Click_Click"
                                            Height="250px">
                                        </telerik:RadTreeView>
                                    </div>
                                </itemtemplate>
                            </telerik:RadComboBox></td>
                                        <td style="width: 50%">
                                            <asp:Button ID="btnDownload" runat="server" Text="Download" CssClass="btn_TurGreen"
                                                Width="55px" OnClick="btnDownload_Click"  />
                                        </td>
                                        <td align="center" valign="middle">
                                            <asp:Panel ID="pnlNavigationButton" runat="server">
                                                <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                                                    CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="18"></asp:LinkButton>
                                                <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                                                    DataType="System.Int32" TabIndex="19">
                                                    <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                                        AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                                                </telerik:RadNumericTextBox>
                                                <%-- <asp:TextBox ID="" runat="server" ></asp:TextBox> --%>
                                                <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                                                <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                                                <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                                                    CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="20"></asp:LinkButton>
                                                <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                                                    CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="21">
                                                </asp:LinkButton>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </telerik:RadPageView>
                        </telerik:RadMultiPage>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message">
                </asp:Label>
            </a>
        </h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="DentaSoft_vSummary" />
                        <telerik:RadWindow ID="RadWindow1" runat="server" ShowContentDuringLoad="true" Behaviors="Close, Move, Resize"
                            Title="Validation Errors" Height="300px" Width="300px" Font-Names="Lucida Fax"
                            Font-Size="Small" />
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
    <asp:HiddenField ID="hdfModuleID" runat="server" />
    <asp:HiddenField ID="hdfDocumentTemplateID" runat="server" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window" DestroyOnClose="true"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:SqlDataSource ID="dsMainMenu" runat="server" OnInit="dsMainMenu_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsPageSide" runat="server" OnInit="dsPageSide_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsPageNumber" runat="server" OnInit="dsPageNumber_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsConsiderFieldValue" runat="server" OnInit="dsConsiderFieldValue_Init">
    </asp:SqlDataSource>
    </form>
</body>
</html>
