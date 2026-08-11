<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_TPurchaseQuotation.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_MM_TPurchaseQuotation" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
    <form id="frmPurchaseQuotation" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdItemInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReportType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReportType_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReportType_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReportType_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSuppliertype">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblSupplierName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbSuppliername" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSupplier">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                     <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupplierName">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSupplierName">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBranch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnGroupTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtGroupTCDCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbRefDocType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbRefDocType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblRefDocnumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferanceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpRefDocdate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRefDocNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferanceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dtpRefDocdate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtQuotationNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnQuotationNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAmendmentNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseQuotation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpScreenInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPayterm">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPayTermCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPurchasingOrganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrganizationLevelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblQuotationno" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPurchasingOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrganizationLevelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblQuotationno" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblQuotationno" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdInvoiceTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnCalculateTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCurrency">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtExchangerate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAddress">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                    Text="PURCHASE QUOTATION"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
                    <%--<telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true"
                        TabIndex="-1">
                        <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                            AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                    </telerik:RadNumericTextBox>--%>
                    <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        TabIndex="-1" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                        Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="-1"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                        CssClass="Operation_Button" CommandName="GoToRecord" TabIndex="-1"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton_Top" runat="server">
                    <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" EnableEmbeddedSkins="false"
                        ID="cmbReportType_Top" TabIndex="-1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbReportType_Top_SelectedIndexChanged">
                    </telerik:RadComboBox>
                    <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="-1" />
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="-1" />
                    <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="-1" />
                    <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="-1" />
                    <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="-1" />
                    <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." ValidationGroup="SavingValidation"
                        CssClass="Operation_Button" Width="87px" CommandName="SaveAndAuthorize" OnClick="btnSaveAndAuthorize_Click"
                        TabIndex="-1" />
                    <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="-1" OnClick="btnLanguage_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlPurchaseQuotation" runat="server">
                <table class="PanelTable">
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
                            <asp:Label ID="lblPurchasingOrganization" runat="server" Text="Purchasing org." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPurchasingOrganizationCode"
                                runat="server" AutoPostBack="true" SkinID="Logistic_Text_Mid" OnTextChanged="txtPurchasingOrganizationCode_TextChanged"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPurchasingOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPurchasingOrganization_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPurchasingOrganization" runat="server"
                                SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPurchasingOrganizationID" runat="server" />
                            <asp:HiddenField ID="hdfPurchasingOrganizationLevelID" runat="server" />
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingSystemType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingSystem" runat="server" SkinID="Logistic_Combo"
                                HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged"
                                TabIndex="2" Width="250px">
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                    Visible="false"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Logistic_Text_ReadOnly" ID="txtNumberingSystem" runat="server"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblQuotationno" runat="server" SkinID="RequiredAndUniqueField" Text="Quotation no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtQuotationNo" runat="server" AutoCompleteType="Disabled"
                                TabIndex="4" SkinID="Logistic_Text_Mid">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnQuotationNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnQuotationNo_click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfQuotationNo" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblQuotationDate" runat="server" SkinID="RequiredField" Text="Quotation date"></asp:Label>
                        </td>
                        <td class="calendar">
                            <asp:TextBox ID="txtQuotationDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                TabIndex="5" />
                            <asp:Calendar ID="calQuotationDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                OnSelectionChanged="calQuotationDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceQuotationDate" runat="server" TargetControlID="txtQuotationDate"
                                PopupControlID="calQuotationDate" BehaviorID="QuotationDate" />
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Logistic_Combo" TabIndex="6">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblAmendmendNo" runat="server" Text="Amendment no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbAmendmentNo" SkinID="Logistic_Combo" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbAmendmentNo_SelectedIndexChanged" TabIndex="7">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" AutoCompleteType="Disabled"
                                TabIndex="8" SkinID="Logistic_Text_Mid">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td class="calendar">
                            <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                TabIndex="9" />
                            <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                        </td>
                        <td>
                            <asp:Label ID="lbleffectiveFrom" runat="server" SkinID="RequiredField" Text="Effective from"></asp:Label>
                        </td>
                        <td class="calendar">
                            <asp:TextBox ID="txtEffectiveFrom" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                TabIndex="10" />
                            <asp:Calendar ID="calEffectiveFrom" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                OnSelectionChanged="calEffectiveFrom_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEffectiveFrom" runat="server" TargetControlID="txtEffectiveFrom"
                                PopupControlID="calEffectiveFrom" BehaviorID="EffectiveFrom" />
                        </td>
                        <td>
                            <asp:Label ID="lblEffectiveto" runat="server" Text="Effective to"></asp:Label>
                        </td>
                        <td class="calendar">
                            <asp:TextBox ID="txtEffectiveTo" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                TabIndex="11" />
                            <asp:Calendar ID="calEffectiveTo" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                OnSelectionChanged="calEffectiveTo_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEffectiveTo" runat="server" TargetControlID="txtEffectiveTo"
                                PopupControlID="calEffectiveTo" BehaviorID="EffectiveTo" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="7">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtRemark" runat="server" SkinID="Logistic_Text_Remark_SingleLine"
                                TabIndex="12" Width="96.5%">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <asp:Label ID="lblSectionHeader4" runat="server" Text="Supplier Information" SkinID="SectionHeaderLabel"
                CssClass="SectionHeaderLabel"></asp:Label></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSupplierDetails" runat="server">
                <table class="PanelTable">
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
                            <asp:Label ID="lblSupplierType" runat="server" Text="Supplier type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbSuppliertype" runat="server" SkinID="Logistic_Combo"
                                TabIndex="16" AutoPostBack="true" OnSelectedIndexChanged="cmbSuppliertype_SelectedIndexChanged" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSupplierCode" runat="server" Text="Supplier"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSupplierCode" runat="server" AutoCompleteType="Disabled"
                                AutoPostBack="true" TabIndex="17" SkinID="Logistic_Text_Mid" OnTextChanged="txtSupplierCode_TextChanged" />
                            <asp:ImageButton ID="imgbtnSupplier" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSupplier_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSupplier" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" />
                            <asp:HiddenField ID="hdfSupplierID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblSupplierName" runat="server" Text="Supplier name"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtSupplierName" runat="server" ReadOnly="true" SkinID="Logistic_Text"
                                TabIndex="18">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSupplierName" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSupplierName_Click" TabIndex="-1" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblBranch" runat="server" Text="Branch"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBranchCode" runat="server" AutoPostBack="true" TabIndex="19"
                                AutoCompleteType="Disabled" SkinID="Logistic_Text_Mid" OnTextChanged="txtBranchCode_TextChanged" />
                            <asp:ImageButton ID="imgbtnBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnBranch_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBranch" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" />
                            <asp:HiddenField ID="hdfBranchID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblSupplierAddress" runat="server" Text="Address template"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                SkinID="Logistic_Combo_Without_Width" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                DropDownWidth="300px" Width="90%" TabIndex="20">
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 60px; text-align: center;">
                                                <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                            </td>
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
                                            <td style="width: 60px; text-align: center;">
                                                <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                            </td>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                            </td>
                                            <td style="width: 250px; text-align: left;">
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                <%-- <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'>
                                                </asp:HiddenField>--%>
                                                <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'>
                                                </asp:HiddenField>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            <asp:Button ID="btnAddressDetail" Enabled="false" runat="server" Text="..." TabIndex="21" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCurrency" runat="server" TabIndex="22" HighlightTemplatedItems="true"
                                SkinID="Logistic_Combo" DropDownWidth="200px" AutoPostBack="true" OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged">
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
                        </td>
                        <td>
                            <asp:Label ID="lblExchangerateCap" runat="server" Text="Exchange rate" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadNumericTextBox ID="txtExchangerate" runat="server" AutoCompleteType="Disabled"
                                SkinID="Logistic_Text_Mid" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                MinValue="0" TabIndex="23">
                            </telerik:RadNumericTextBox>--%>
                            <telerik:RadTextBox ID="txtExchangerate" TabIndex="23" runat="server" SkinID="Logistic_Text_Mid_ExchangeRate"
                                EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfToleranceLimit" runat="server" />
                            <asp:HiddenField ID="hdfTolerancePercentage" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtGroupTCDCode" runat="server"
                                AutoPostBack="true" SkinID="Logistic_Text_Mid" OnTextChanged="txtGroupTCDCode_TextChanged"
                                TabIndex="24">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnGroupTCD_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtGroupTCD" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfGroupTCDID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPayterm" runat="server" Text="Pay term"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPayTermCode" runat="server"
                                TabIndex="25" AutoPostBack="true" SkinID="Logistic_Text_Mid" OnTextChanged="txtPayTerm_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPayterm" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPayterm_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPayTerm" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPayTermID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblContactPerson" runat="server" Text="Contact person"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtContactPerson" runat="server" SkinID="Logistic_Text_Mid_WithoutWidth"
                                AutoCompleteType="Disabled" Width="94%" TabIndex="26" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <asp:Label ID="SectionHeaderLabel3" runat="server" Text="Reference Document Information"
                SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReferenceDocument" runat="server">
                <table class="PanelTable">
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
                            <asp:Label ID="lblRefDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbRefDocType" runat="server" SkinID="Logistic_Combo" AutoPostBack="true"
                                TabIndex="13" OnSelectedIndexChanged="cmbReferenceDocType_SelectedIndexChanged"
                                DropDownWidth="200px">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblRefDocnumber" runat="server" Text="Ref. doc. no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtRefDocNumber" runat="server"
                                TabIndex="14" SkinID="Logistic_Text_Mid" OnTextChanged="txtRefDocNumber_TextChanged"
                                AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnRefDocNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnRefDocNumber_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfRefDocID" runat="server" />
                            <asp:HiddenField ID="hdfRefDocReferanceID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRefDocDate" runat="server" Text="Ref. doc. date"></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadDatePicker ID="dtpRefDocdate" runat="server" SkinID="Logistic_DTP" TabIndex="-1"
                                DatePopupButton-Enabled="false" DateInput-ReadOnly="true">
                            </telerik:RadDatePicker>--%>
                            <asp:TextBox ID="txtRefDocdate" runat="server" SkinID="Finance_TextBox_For_Date"
                                ReadOnly="true" TabIndex="-1" />
                        </td>
                        <td colspan="2" style="padding-right: 3%;" align="right">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" OnClick="btnGetDetail_Click" CommandName="GetDetail"
                                TabIndex="15" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <asp:Label ID="lblSectionHeader5" runat="server" Text="Item Information" SkinID="SectionHeaderLabel"
                CssClass="SectionHeaderLabel"></asp:Label></h3>
        <div class="Control_Holder">
            <br />
            <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="Logistic_Grid_Without_Height"
                Height="250px" ShowFooter="true" OnPreRender="grdItemInformation_PreRender" OnNeedDataSource="grdItemInformation_NeedDataSource"
                OnItemCreated="grdItemInformation_ItemCreated" OnItemDataBound="grdItemInformation_ItemDataBound"
                ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdItemInformation_ItemCommand"
                OnCustomAggregate="grdItemInformation_CustomAggregate">
                <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                    <%--<CommandItemTemplate>
                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                            onkeydown="AddNewRow(grdItemInformation)" TabIndex="27">
                        </asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblFixedColumnText" Text="Selected Item : " runat="server" SkinID="No_Skin"></asp:Label>
                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                    </CommandItemTemplate>--%>
                    <CommandItemTemplate>
                        <table id="tblCommandItem" runat="server">
                            <tr>
                                <td>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                </td>
                                <td>
                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                        onkeydown="AddNewRow(grdItemInformation)" TabIndex="27">
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Item: " runat="server" Font-Bold="true"
                                        SkinID="NoSkin"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                        </table>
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
                        <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                            HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                            HeaderStyle-Font-Italic="true" DataType="System.Int16" />
                        <telerik:GridNumericColumn DataField="PurchaseQuotationDetailID" UniqueName="PurchaseQuotationDetailID"
                            HeaderText="PurchaseQuotationDetailID" Visible="false" ReadOnly="true" HeaderStyle-Width="100px"
                            DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" HeaderText="ReferenceID"
                            Visible="false" HeaderStyle-Width="100px" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="PurchaseQuotationID" UniqueName="PurchaseQuotationID"
                            HeaderText="PurchaseQuotationID" Visible="false" HeaderStyle-Width="100px" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                            Visible="false" NumericType="Number" DataType="System.Int16" />
                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                            NumericType="Number" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridDropDownColumn DataField="ItemNatureID" UniqueName="ItemNatureID#" HeaderText="Item Nature"
                            DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsItemType" ListTextField="Description"
                            ListValueField="ItemNatureID" HeaderStyle-Font-Bold="true">
                        </telerik:GridDropDownColumn>
                        <telerik:GridBoundColumn DataField="ItemNature" UniqueName="ItemNature" HeaderText="Item Nature"
                            HeaderStyle-Width="100px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID#" HeaderText="ItemID"
                            Visible="false" DataType="System.Int32" NumericType="Number" />
                        <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="100px" />
                        <telerik:GridBoundColumn DataField="Item" UniqueName="Item#" HeaderText="Item" DataType="System.String"
                            ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="200px" />
                        <telerik:GridBoundColumn DataField="Item1" UniqueName="Item1#" HeaderText="Item(Org. Lang.)"
                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="200px"
                            Visible="false" />
                        <telerik:GridNumericColumn DataField="ClassManagementID" UniqueName="ClassManagementID"
                            DataType="System.Int32" HeaderText="Class Management ID" HeaderStyle-Width="150px"
                            Visible="false" />
                        <telerik:GridTemplateColumn UniqueName="ItemAttribute" HeaderStyle-Width="100px"
                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lnkbtnAttribute" runat="server" Text="Attribute" /></EditItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID#" Visible="false"
                            NumericType="Number" />
                        <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String" HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM$" HeaderText="UOM" HeaderStyle-Width="150px"
                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                        <telerik:GridCheckBoxColumn DataField="DecimalAllowed" UniqueName="DecimalAllowed"
                            DataType="System.Boolean" Visible="false">
                        </telerik:GridCheckBoxColumn>
                        <telerik:GridBoundColumn DataField="Units" UniqueName="Units#" HeaderText="Units"
                            DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                            HeaderStyle-Font-Bold="true" />
                        <telerik:GridNumericColumn DataField="PriceListID" UniqueName="PriceListID" Visible="false"
                            NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="PriceListCode" UniqueName="PriceListCode@" HeaderText="Price List Code"
                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String" Visible="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="PriceList" UniqueName="PriceList$$" HeaderText="Price List"
                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String"  >
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate#" HeaderText="Rate" HeaderStyle-Width="100px"
                            ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                            HeaderStyle-Font-Bold="true" />
                        <telerik:GridNumericColumn DataField="Cost" UniqueName="Cost" HeaderText="Cost" HeaderStyle-Width="150px"
                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                            NumericType="Number" HeaderStyle-Font-Italic="true" Visible="false" />
                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount#" HeaderText="Amount"
                            DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" Aggregate="Custom"
                            FooterText="Total : " FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"
                            FooterStyle-VerticalAlign="Top" />
                        <telerik:GridNumericColumn DataField="TCDAmount" UniqueName="TCDAmount" HeaderText="TCDAmount"
                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                        <telerik:GridNumericColumn DataField="ItemTCDAmount" Aggregate="Custom" UniqueName="ItemTCDAmount"
                            FooterText="Total ItemTCD: " HeaderText="Item TCD Amount" Visible="false" HeaderStyle-Width="100px"
                            DataType="System.Decimal" NumericType="Number" />
                        <telerik:GridNumericColumn DataField="ItemTCDDiscountAmount" Aggregate="Custom" UniqueName="ItemTCDDiscountAmount"
                            FooterText="Total ItemTCD Disc: " HeaderText="Item TCD Discount Amount" Visible="false"
                            HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                        <telerik:GridNumericColumn DataField="SuspenseAmount" UniqueName="SuspenseAmount"
                            HeaderText="SuspenseAmount" Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal"
                            NumericType="Number" />
                        <telerik:GridNumericColumn DataField="NetAmount" UniqueName="NetAmount" HeaderText="NetAmount"
                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                        <telerik:GridNumericColumn DataField="NetRate" UniqueName="NetRate" HeaderText="NetRate"
                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                        <telerik:GridDateTimeColumn DataField="RequiredDate" UniqueName="RequiredDate" HeaderText="Required Date"
                            HeaderStyle-Width="150px"  DataFormatString="{0:dd-MM-yyyy}"  DataType="System.DateTime" />
                        <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID" Visible="false"
                            NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="CompanyCode" UniqueName="CompanyCode" HeaderText="Company Code"
                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" Visible="false" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Company" UniqueName="Company" HeaderText="Company"
                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String" Visible="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                            HeaderText="Receiving Org. Unit Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit$$"
                            HeaderText="Receiving Org. Unit" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridNumericColumn DataField="WarehouseID" UniqueName="WarehouseID" Visible="false"
                            NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="WarehouseCode" UniqueName="WarehouseCode@" HeaderText="Rece. Warehouse Code"
                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Warehouse" UniqueName="Warehouse$$" HeaderText="Rece. Warehouse"
                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" Visible="false"
                            NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="GroupTCDCode" UniqueName="GroupTCDCode@" HeaderText="Group TCD Code"
                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String" Visible="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="GroupTCD" UniqueName="GroupTCD$$" HeaderText="Group TCD"
                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String" Visible="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridTemplateColumn UniqueName="ItemTCD" HeaderStyle-Width="100px" Visible="false"
                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lnkbtnItemTCD" runat="server" Text="TCD Detail" Visible="false" /></EditItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                            DataType="System.String" HeaderStyle-Width="500px" />
                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                            DataType="System.String" HeaderStyle-Width="500px" />
                        <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                            HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                             ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" HeaderStyle-Width="100px"
                            HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                              HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader6" runat="server" Text="TCD Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlTCDInformation" runat="server">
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
                        <td class="TD7">
                        </td>
                        <td class="TD8">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" valign="top">
                            <telerik:RadGrid ID="grdInvoiceTCD" TabIndex="26" runat="server" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                                AllowMultiRowEdit="true" Height="200px" OnNeedDataSource="grdInvoiceTCD_NeedDataSource"
                                OnPreRender="grdInvoiceTCD_PreRender" OnItemDataBound="grdInvoiceTCD_ItemDataBound"
                                OnItemCreated="grdInvoiceTCD_ItemCreated" ShowFooter="true" OnCustomAggregate="grdInvoiceTCD_CustomAggregate">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" HeaderText="GroupTCDID"
                                            ReadOnly="true" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID" HeaderText="TCDID"
                                            ReadOnly="true" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode@" ReadOnly="true"
                                            DataType="System.String" HeaderText="TCD Code" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD" DataType="System.String"
                                            ReadOnly="true" HeaderText="TCD" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="TCD1" UniqueName="TCD1" DataType="System.String"
                                            ReadOnly="true" HeaderText="TCD(Org. Lang.)" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="TCDType" HeaderText="TCD Type" DataType="System.String"
                                            HeaderStyle-Font-Italic="true" ReadOnly="true" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" UniqueName="TCDType">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridCheckBoxColumn DataField="HasEffectOnNetRate" HeaderText="Affecting Net Rate"
                                            DataType="System.Boolean" HeaderStyle-Width="75px" ReadOnly="true" ItemStyle-HorizontalAlign="Center"
                                            Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />
                                        <telerik:GridBoundColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%"
                                            DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                            Aggregate="Custom" FooterText="Total: " DataType="System.Decimal" HeaderStyle-Width="75px"
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" FooterStyle-VerticalAlign="Top"
                                            FooterStyle-HorizontalAlign="Right" />
                                        <telerik:GridNumericColumn DataField="SupplierID" UniqueName="SupplierID" HeaderText="SupplierID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="SupplierCode" UniqueName="SupplierCode" DataType="System.String"
                                            HeaderText="Supplier Code" HeaderStyle-Width="150px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier" DataType="System.String"
                                            HeaderText="Supplier" HeaderStyle-Width="250px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                            HeaderText="GeneralLedgerAccountID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" Visible="false" UniqueName="GeneralLedgerAccountCode"
                                            DataType="System.String" HeaderText="Account Code" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccount" Visible="false" UniqueName="GeneralLedgerAccount"
                                            DataType="System.String" HeaderText="Account" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="CommonGroupTCDDetailID" UniqueName="CommonGroupTCDDetailID"
                                            HeaderText="CommonGroupTCDDetailID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                            HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                            HeaderText="ModuleReferenceID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Fixed" HeaderText="Fixed" DataType="System.Boolean"
                                            ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                            Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="Fixed" />
                                        <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="TCDTypeID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDBasisID" UniqueName="TCDBasisID" HeaderText="TCDBasisID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDLevelID" UniqueName="TCDLevelID" HeaderText="TCDLevelID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="SerialNo"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" Visible="false" DataType="System.String"
                                            HeaderText="Remark" HeaderStyle-Width="250px" />
                                        <telerik:GridNumericColumn DataField="TCDAppliedOnID" UniqueName="TCDAppliedOnID"
                                            HeaderText="TCDAppliedOnID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDAccountRuleID" UniqueName="TCDAccountRuleID"
                                            HeaderText="TCDAccountRuleID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="RoundTypeID" UniqueName="RoundTypeID" HeaderText="RoundTypeID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="SupplierIsMandatory" HeaderText="SupplierIsMandatory"
                                            DataType="System.Boolean" ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                            Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="SupplierIsMandatory" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                        <%--<td colspan="4" valign="top">
                            <asp:Panel ID="pnlTCDAmount" runat="server">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblGrossAmount" runat="server" Text="Gross Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtGrossAmount" runat="server" SkinID="Logistic_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtDiscountAmount" runat="server" SkinID="Logistic_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTCDAmount" runat="server" Text="Tax & Charge Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtTCDAmount" runat="server" SkinID="Logistic_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblSuspenseAmount" runat="server" Text="Suspense Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtSuspenseAmount" runat="server" SkinID="Logistic_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAdjustmentAmount" runat="server" Text="Adjustment Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server"
                                                SkinID="Logistic_Text_Mid" NumberFormat-DecimalDigits="4" EnabledStyle-HorizontalAlign="Right"
                                                MinValue="0" MaxValue="1">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNetAmount" runat="server" Text="Net Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtNetAmount" runat="server" SkinID="Logistic_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnCalculateTCD" runat="server" Text="Calculate TCD" CssClass="Button"
                                                CommandName="btnCalculateTCD" TabIndex="23" OnClick="btnCalculateTCD_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTotalItemTCDAmount" runat="server" Visible="false" Text="Total Item TCD Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server"
                                                SkinID="Logistic_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                NumberFormat-DecimalDigits="4" ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTotalItemDiscountAmount" runat="server" Visible="false" Text="Total Item Discount Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtTotalItemDiscountAmount" Visible="false" runat="server"
                                                SkinID="Logistic_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                NumberFormat-DecimalDigits="4" ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>--%>
                        <td colspan="4" valign="top">
                            <asp:Panel ID="pnlTCDAmount" runat="server">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblGrossAmount" runat="server" Text="Gross Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtGrossAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled"
                                                ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtDiscountAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled"
                                                ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTCDAmount" runat="server" Text="Tax and charges Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtTCDAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled"
                                                ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr style="display:none">
                                        <td>
                                            <asp:Label ID="lblSuspenseAmount" runat="server" Text="Suspense Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtSuspenseAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled"
                                                ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAdjustmentAmount" runat="server" Text="Adjustment Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                EnabledStyle-HorizontalAlign="Right" MinValue="0" MaxValue="1" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNetAmount" runat="server" Text="Net Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtNetAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled"
                                                ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnCalculateTCD" runat="server" Text="Calculate TCD" CssClass="Button"
                                                CommandName="btnCalculateTCD" TabIndex="-1" OnClick="btnCalculateTCD_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTotalItemTCDAmount" runat="server" Visible="false" Text="Total Item TCD Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTotalItemDiscountAmount" runat="server" Visible="false" Text="Total Item Discount Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtTotalItemDiscountAmount" Visible="false" runat="server"
                                                SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                ReadOnly="true" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                </table>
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
                <asp:Label ID="lblSectionHeader7" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlAdditionalInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 20%">
                            <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                TabIndex="27" CssClass="Operation_Button"></asp:LinkButton>
                        </td>
                        <td style="width: 20%">
                        </td>
                        <td style="width: 20%">
                        </td>
                        <td style="width: 20%">
                        </td>
                        <td style="width: 20%">
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="39"></asp:LinkButton>
                    <%--<telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="40">
                    </telerik:RadNumericTextBox>--%>
                    <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        TabIndex="40" AutoCompleteType="Disabled">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="41"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="42"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" EnableEmbeddedSkins="false"
                        ID="cmbReportType" TabIndex="-1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbReportType_SelectedIndexChanged">
                    </telerik:RadComboBox>
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="27" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="27" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="33" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="34" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="36" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" CommandName="SaveAndAuthorize" ValidationGroup="SavingValidation"
                        OnClick="btnSaveAndAuthorize_Click" TabIndex="37" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="38" OnClick="btnLanguage_Click" />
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
                        <asp:ValidationSummary ID="vSummaryGetDetail" runat="server" ValidationGroup="GetValidation"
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
            <tr>
                <td align="right">
                    <asp:Label ID="lblAuthorizedByCap" runat="server" Text="Authorized by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblAuthorizedBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblAuthorizationDateCap" runat="server" Text="Authorization date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblAuthorizationDate" runat="server"></asp:Label>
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
                    <asp:Label ID="lblUserInformation" runat="server" Text=" Information regarding supplier item "></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfDefaultPriceListID" runat="server" />
    <asp:HiddenField ID="hdfDefaultPriceListCode" runat="server" />
    <asp:HiddenField ID="hdfDefaultPriceList" runat="server" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfModuleDetailID" runat="server" />
    <asp:HiddenField ID="hdfModuleReferenceID" runat="server" />
    <asp:HiddenField ID="hdfModuleID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="2-3" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:SqlDataSource ID="dsStockStatusID" runat="server" OnInit="dsStockStatusID_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsItemType" runat="server" OnInit="dsItemType_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init">
    </asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvPurchasingOrganization" runat="server" ControlToValidate="txtPurchasingOrganizationCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingSystem"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvQuotationNo" runat="server" ControlToValidate="txtQuotationNo"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvQuotationDate" runat="server" ControlToValidate="txtQuotationDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStatusID" runat="server" ControlToValidate="cmbStatus"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="txtEntryDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEffectiveFrom" runat="server" ControlToValidate="txtEffectiveFrom"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
       <%-- <asp:RequiredFieldValidator ID="rqfvRefDocType_GetDetail" runat="server" ControlToValidate="cmbRefDocType"
            Display="None" ErrorMessage="*" SetFocusOnError="True"   Visible="false" ></asp:RequiredFieldValidator>--%>
       <%-- <asp:RequiredFieldValidator ID="rqfvRefDocNumber" runat="server" ControlToValidate="txtRefDocNumber"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>--%>
        <asp:RequiredFieldValidator ID="rqfvSuppliertype" runat="server" ControlToValidate="cmbSuppliertype"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSupplier" runat="server" ControlToValidate="txtSupplierCode"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSupplierName" runat="server" ControlToValidate="txtSupplierName"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvExchangerate" runat="server" ControlToValidate="txtExchangerate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>

    <script src="../scripts/collapsible_div.js" type="text/javascript"></script>

</body>
</html>
