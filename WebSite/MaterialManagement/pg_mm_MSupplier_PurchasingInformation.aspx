<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MSupplier_PurchasingInformation.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MSupplier_PurchasingInformation"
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

            function centerLoadingPanel(sender, args) {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMSupplierPurchasingInformation" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                        LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPurchasingOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPurchasingOrganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierPurchasingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeadlineMonitoringInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlControlData" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultDataItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPriceListCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPriceListCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbOrderCurrency">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="SUPPLIER PURCHASING INFORMATION"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlSupplierPurchasingInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblSupplierCodeCap" runat="server" Text="Supplier" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Logistic_Text_Mid" OnTextChanged="txtCode_TextChanged"
                                AutoPostBack="true" TabIndex="1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCode_Click" TabIndex="-1" />
                            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSupplierID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblPurchasingOrganization" runat="server" Text="Purchasing org." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPurchasingOrganizationCode"
                                runat="server" AutoPostBack="true" OnTextChanged="txtPurchasingOrganizationCode_TextChanged"
                                TabIndex="2" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvPurchasingOrganization" runat="server" ControlToValidate="txtPurchasingOrganizationCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            <asp:ImageButton ID="imgbtnPurchasingOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPurchasingOrganization_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPurchasingOrganizationDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPurchasingOrganizationID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" CssClass="SectionHeaderLabel" SkinID="SectionHeaderLabel"
                    Text="Deadline Monitoring"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlDeadlineMonitoringInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReminder1" runat="server" Text="1<sup> st</sup> reminder" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReminder1" runat="server" SkinID="Logistic_Tiny_TextBox"
                                EnabledStyle-HorizontalAlign="Right" DataType="Decimal" AutoCompleteType="Disabled"
                                TabIndex="3">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblDays1" runat="server" Text="Days"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblReminder2" runat="server" Text=" 2<sup> nd</sup> reminder" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReminder2" runat="server" SkinID="Logistic_Tiny_TextBox"
                                EnabledStyle-HorizontalAlign="Right" DataType="Decimal" TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblDays2" runat="server" Text="Days"></asp:Label>
                        </td>
                        <%--<td>
                            <asp:Label ID="lblReminder3" runat="server" Text=" 3rd reminder"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtReminder3" runat="server" SkinID="Logistic_Tiny_TextBox"
                                Type="Number" DataType="Int32" TabIndex="5">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                            <asp:Label ID="lblDays3" runat="server" Text="Days"></asp:Label>
                        </td>--%>
                        <td>
                            <asp:Label ID="lblReminder3" runat="server" Text=" 3<sup> rd</sup> reminder" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReminder3" runat="server" SkinID="Logistic_Tiny_TextBox"
                                EnabledStyle-HorizontalAlign="Right" DataType="Decimal" TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblDays3" runat="server" Text="Days"></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Conditions" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlConditions" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPayTerm" runat="server" Text="Pay term" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPayTermCode" runat="server"
                                OnTextChanged="txtPayTermCode_TextChanged" AutoPostBack="true" TabIndex="6" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPayTermCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPayTermCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPayTermDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPayTermID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblOrderCurrency" runat="server" Text="Order currency" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbOrderCurrency" runat="server">
                            </telerik:RadComboBox>
                        </td>--%>
                        <td>
                            <telerik:RadComboBox ID="cmbOrderCurrency" runat="server" HighlightTemplatedItems="true"
                                SkinID="Logistic_Combo" TabIndex="7" DropDownWidth="210px" AutoPostBack="true"
                                                    OnSelectedIndexChanged="cmbOrderCurrency_SelectedIndexChanged">
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblISOCodeCap" runat="server" Text="ISO code"></asp:Label>
                                            </td>
                                            <td style="width: 150px; text-align: left;">
                                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblISOCode" runat="server" Text='<%# Eval("ISOCode")%>'></asp:Label>
                                            </td>
                                            <td style="width: 150px; text-align: left;">
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            <%--<asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblIncoterms" runat="server" Text="Incoterms" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbIncoterms" runat="server" TabIndex="8">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblMinimumOrderValue" runat="server" Text="Minimum order value" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtMinimumOrderValue" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_2"
                                runat="server" EnabledStyle-HorizontalAlign="Right" DataType="Decimal" TabIndex="9">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Control Data" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlControlData" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:Label ID="lblShippingConditions" runat="server" Text="Shipping conditions" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox SkinID="Logistic_Text_Remark" ID="txtShippingConditionDescription"
                                runat="server" TabIndex="10" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:CheckBox ID="chkAcknowledgementRequired" runat="server" Text="Acknowledgement required"
                                SkinID="CheckBox_NotAvalilableSearchFieldIndicator" TabIndex="11" />
                        </td>
                        <td colspan="2">
                            <asp:CheckBox ID="chkGRBasedInvoiceVerification" runat="server" Text="GR based invoice verification"
                                SkinID="CheckBox_NotAvalilableSearchFieldIndicator" TabIndex="12" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader4" runat="server" Text="Default Data Item" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlDefaultDataItem" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtGroupTCDCode" runat="server" SkinID="Logistic_Text_Mid"
                                OnTextChanged="txtGroupTCDCode_TextChanged" AutoPostBack="true" TabIndex="13"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnGroupTCDCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnGroupTCDCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtGroupTCDDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfGroupTCDID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPriceList" runat="server" Text="Price list" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPriceListCode" runat="server" SkinID="Logistic_Text_Mid"
                                OnTextChanged="txtPriceListCode_TextChanged" AutoPostBack="true" TabIndex="14"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPriceListCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPriceListCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPriceListDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPriceListID" runat="server" />
                            <asp:RequiredFieldValidator ID="rqfvPriceListCode" runat="server" ControlToValidate="txtPriceListCode"
                                Display="None" ErrorMessage="Please Provide Price list." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblPlannedDeliveryTime" runat="server" Text="Planned delivery time"
                                SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Tiny_TextBox" ID="txtPlannedDeliveryTime" runat="server"
                                DataType="System.Int16" EnabledStyle-HorizontalAlign="Right" TabIndex="15">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblDays" runat="server" Text="Days"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <%-- <td>
                            <asp:Label ID="lblPurchasingGroup" runat="server" Text="Purchasing group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPurchasingGroupCode" runat="server"
                                AutoPostBack="true" OnTextChanged="txtPurchasingGroupCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPurchasingGroupCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPurchasingGroupDescription" runat="server" SkinID="Logistic_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPurchasingGroupID" runat="server" />
                        </td>--%>
                        <%-- <td>
                            <asp:Label ID="lblPlannedDeliveryTime" runat="server" Text="Planned delivery time"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox SkinID="Logistic_Tiny_TextBox" ID="txtPlannedDeliveryTime"
                                runat="server" DataType="System.Int32" EnabledStyle-HorizontalAlign="Right">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                            <asp:Label ID="lblDays" runat="server" Text="Days"></asp:Label>
                        </td>--%>
                    </tr>
                    <%--<tr>
                        
                        <td align="right">
                            <asp:Label ID="lblConfirmationControl" runat="server" Text="Confirmation control"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Mid_Combo" ID="cmbConfirmationControl" runat="server">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblUnitOfMeasureGroup" runat="server" Text="Unit of measure group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Mid_Text" ID="txtUnitOfMeasureGroup" runat="server">
                            </telerik:RadTextBox>
                            &nbsp;
                            <asp:ImageButton ID="imgbtnUnitOfMeasureGroup" runat="server" ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td align="right" style="width: 200px">
                            <asp:Label ID="lblUnitOfMeasureGroupDescriptionCap" runat="server" Text="Description"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblUnitOfMeasureGroupDescription" runat="server" SkinID="Logistic_ReadOnly_Mid_Label"></asp:Label>
                        </td>
                    </tr>--%>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <%-- <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="18"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="19">
                        <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                            AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="20"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="21"></asp:LinkButton>
                </asp:Panel>
            </td>--%>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save_Granted"
                        TabIndex="16" />
                    <%--<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="6" />--%>
                    <%--OnClientClick="ShowConfirmation()"--%>
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="17" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" OnClick="btnDelete_Click" CommandName="Delete_Granted" TabIndex="18" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="19" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="20" />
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
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="MetaCube_vSummary" />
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
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>

    <script type="text/javascript" src="../scripts/collapsible_div.js"></script>

</body>
</html>
