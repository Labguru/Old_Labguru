<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_TSalesQuotation.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_TSalesQuotation" Theme="MetaCubeSkin"
    StylesheetTheme="SalesDistributionSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
    <form id="frmTSalesQuotation" runat="server" defaultbutton="btnrdwinclose">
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
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTermDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPaytermID" UpdatePanelRenderMode="Inline" />
                     <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtGroupTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnGroupTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerBranch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" /> 
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReportType_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbReportType_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReportType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbReportType_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblQuotationNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblQuotationNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbBillingAddress">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbBillingAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnBillingAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkSameAsBillingAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbDeliveryAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeliveryAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkSameAsBillingAdd">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbDeliveryAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeliveryAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbDeliveryAdd">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbDeliveryAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeliveryAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblQuotationNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSaleOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSaleOrganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSaleOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDistributionChannelCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDistributionChannel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnQuotationNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtQuotationNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReasonTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReasonType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReasonTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReasonType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblReasonType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAmendmentNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesQuotationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShortCloseReasonInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMgrInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesMan">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSalesMan" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesManID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesMan">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSalesMan" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesMan" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesManID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDirectorOfSalesCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDirectorOfSalesCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDirectorOfSales" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDirectorOfSalesID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDirectorOfSales">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDirectorOfSales" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDirectorOfSalesCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDirectorOfSales" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDirectorOfSalesID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesMgrCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSalesMgrCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesMgr" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesMgrID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesMgr">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSalesMgr" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesMgrCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesMgr" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesMgrID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOfficeMgrCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOfficeMgrCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOfficeMgr" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOfficeMgrID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOfficeMgr">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnOfficeMgr" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOfficeMgrCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOfficeMgr" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOfficeMgrID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerName">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerName">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbRefDocType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbRefDocType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblRefDocNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnRefDocNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDecDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferanceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCustomerType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkSameAsBillingAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbBillingAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnBillingAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbDeliveryAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeliveryAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRefDocNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDecDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferanceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCustomerType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkSameAsBillingAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbBillingAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnBillingAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbDeliveryAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeliveryAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbCustomerType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkSameAsBillingAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbBillingAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnBillingAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbDeliveryAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeliveryAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCustomerType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbCustomerType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkSameAsBillingAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbBillingAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnBillingAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbDeliveryAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeliveryAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCurrency">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPayTerm">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTermDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPaytermID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPayTerm">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTermDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPaytermID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdItemInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdInvoiceTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnCalculateTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReasonTypeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtReasonTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReasonType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReasonTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReasonType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtReasonTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReasonType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReasonTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRecord_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRecord_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRecord" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRecord">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRecord_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRecord" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="SALES QUOTATION" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="SalesDistribution_Tiny_TextBox_For_RecordCount"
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
                    <telerik:RadComboBox SkinID="SalesDistribution_Combo_Without_Width" EnableEmbeddedSkins="false"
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
                    <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        ValidationGroup="SavingValidation" OnClick="btnSaveAndAuthorize_Click" Width="87px"
                        CommandName="SaveAndAuthorize" TabIndex="-1" />
                    <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="-1" OnClick="btnLanguage_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlSalesQuotationInformation" runat="server">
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
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" SkinID="RequiredField" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrganizationUnitCode" AutoCompleteType="Disabled" runat="server"
                                OnTextChanged="txtOrganizationUnitCode_TextChanged" AutoPostBack="true" SkinID="SalesDistribution_Text_Mid"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnOrganizationUnitCode_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnitDescription" AutoCompleteType="Disabled"
                                runat="server" SkinID="SalesDistribution_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingSystemType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="SalesDistribution_Combo"
                                HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged"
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
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_ReadOnly" ID="txtNumberingSystem"
                                runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSaleOrganization" runat="server" Text="Sales org." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSaleOrganizationCode" SkinID="SalesDistribution_Text_Mid"
                                TabIndex="3" runat="server" AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtSaleOrganization_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSaleOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSaleOrganization_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSaleOrganization" runat="server" SkinID="SalesDistribution_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSaleOrganizationID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblDistributionChannel" runat="server" Text="Dist. channel" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtDistributionChannelCode"
                                AutoCompleteType="Disabled" runat="server" AutoPostBack="true" OnTextChanged="txtDistributionChannel_TextChanged"
                                TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDistributionChannel_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDistributionChannel" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDistributionChannelID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblQuotationNo" runat="server" Text="Quotation no." SkinID="RequiredAndUniqueField"></asp:Label>
                            <asp:HiddenField ID="hdfQuotationNo" runat="server" />
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtQuotationNo" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnQuotationNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnQuotationNo_Click" TabIndex="-1" />
                        </td>
                        <td>
                            <asp:Label ID="lblQuotationDate" runat="server" Text="Quotation date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td class="calendar">
                            <asp:TextBox ID="txtQuotationDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="6" />
                            <asp:Calendar ID="calQuotationDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calQuotationDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceQuotationDate" runat="server" TargetControlID="txtQuotationDate"
                                PopupControlID="calQuotationDate" BehaviorID="QuotationDate" />
                        </td>--%>
                        <td> 
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpQuotationDate" runat="server"
                                    TabIndex="6" Enabled="true">
                                </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="SalesDistribution_Combo"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" TabIndex="7">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblAmendmentNo" runat="server" Text="Amendment no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbAmendmentNo" runat="server" SkinID="SalesDistribution_Combo"
                                AutoPostBack="True" OnSelectedIndexChanged="cmbAmendmentNo_SelectedIndexChanged"
                                TabIndex="8">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtReferenceEntryNumber"
                                runat="server" TabIndex="9">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerInquiryValidTill" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                       <%-- <td class="calendar">
                            <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="10" />
                            <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                        </td>--%>
                        <td> 
                        <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpEntryDate" runat="server"
                                    TabIndex="10" Enabled="true">
                                </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblEffectiveTo" runat="server" Text="Effective till"></asp:Label>
                        </td>
                       <%-- <td class="calendar">
                            <asp:TextBox ID="txtEffectiveTill" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="11" />
                            <asp:Calendar ID="calEffectiveTill" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calEffectiveTill_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEffectiveTill" runat="server" TargetControlID="txtEffectiveTill"
                                PopupControlID="calEffectiveTill" BehaviorID="EffectiveTill" />
                        </td>--%>
                        <td> 
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpEffectiveTill" runat="server"
                                    TabIndex="11" Enabled="true">
                                </telerik:RadDatePicker>
                            </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSalesMan" runat="server" Text="Sales Person"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSalesMan" runat="server"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtSalesMan_TextChanged"
                                TabIndex="12">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesMan" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesMan_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesManDescription" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalesManID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSubject" runat="server" Text="Subject"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtSubject" runat="server"
                                TabIndex="13" Width="90%">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Remark_SingleLine_Without_Width"
                                ID="txtRemarks" Width="90%" runat="server" TabIndex="13">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%--          all the multiview tabs end here--%>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Reference Document Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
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
                            <telerik:RadComboBox ID="cmbRefDocType" runat="server" SkinID="SalesDistribution_Combo"
                                OnSelectedIndexChanged="cmbRefDocType_OnSelectedIndexChanged" AutoPostBack="True"
                                TabIndex="14">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblRefDocNo" runat="server" Text="Ref. doc. no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtRefDocNo" SkinID="SalesDistribution_Text_Mid" runat="server"
                                OnTextChanged="txtRefDocNo_TextChanged" AutoCompleteType="Disabled" AutoPostBack="True"
                                TabIndex="15">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnRefDocNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgRefDocNo_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfRefDocID" runat="server" />
                            <asp:HiddenField ID="hdfRefDocReferanceID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblRefDocDate" runat="server" Text="Ref. doc. date"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtRefDocDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" SkinID="SalesDistribution_TextBox_For_Date" TabIndex="-1"
                                ReadOnly="true" />
                        </td>
                        <td colspan="2" style="padding-right: 3%;" align="right">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" autopostback="True" OnClick="btnGetDetail_Click"
                                CommandName="GetDetail" TabIndex="17" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Customer Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlCustomerInformation" runat="server">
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
                            <asp:Label ID="lblCustomerType" runat="server" Text="Customer type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCustomerType" runat="server" SkinID="SalesDistribution_Combo"
                                OnSelectedIndexChanged="cmbCustomerType_SelectedIndexChanged" AutoPostBack="true"
                                TabIndex="18">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"
                                TabIndex="19">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerName" runat="server" Text="Customer name"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtCustomerName" runat="server"
                                AutoCompleteType="Disabled" TabIndex="20">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerName" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomerName_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerBranch" runat="server" Text="Customer branch"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerBranchCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtCustomerBranchCode_OnTextChanged" AutoCompleteType="Disabled"
                                TabIndex="21">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomerBranch_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerBranchDescription" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerBranchID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblContactPerson" runat="server" Text="Contact person"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtContactPerson" runat="server"
                                AutoCompleteType="Disabled" TabIndex="22">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustBillAddress" runat="server" Text="Address template"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbBillingAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbBillingAddress_SelectedIndexChanged"
                                SkinID="SalesDistribution_Combo" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                DropDownWidth="350%" TabIndex="23">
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
                                                <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'>
                                                </asp:HiddenField>
                                                <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'>
                                                </asp:HiddenField>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            &nbsp;
                            <asp:Button ID="btnBillingAddressDetail" Enabled="false" runat="server" Text=".."
                                CssClass="Button_Small" TabIndex="24" />
                        </td>
                        <td colspan="2">
                            <asp:CheckBox ID="chkSameAsBillingAdd" Visible="false" runat="server" Text="Delivery add. same as billing add."
                                AutoPostBack="true" OnCheckedChanged="chkSameAsBillingAdd_CheckedChanged" TabIndex="25" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustDeliveryAdd" Visible="false" runat="server" Text="Cust. delivery add."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbDeliveryAdd" Visible="false" runat="server" AutoPostBack="true"
                                SkinID="SalesDistribution_Combo" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                DropDownWidth="350%" OnSelectedIndexChanged="cmbDeliveryAdd_SelectedIndexChanged"
                                TabIndex="26">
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
                                                <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'>
                                                </asp:HiddenField>
                                                <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'>
                                                </asp:HiddenField>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            &nbsp;
                            <asp:Button ID="btnDeliveryAddressDetail" Visible="false" Enabled="false" runat="server"
                                Text=".." TabIndex="27" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Sales Terms" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlPaymentInformation" runat="server">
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
                            <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="SalesDistribution_Combo"
                                HighlightTemplatedItems="true" DropDownWidth="200px" TabIndex="28" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged">
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblISOCodeCap" runat="server" Text="Code"></asp:Label>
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
                            <asp:Label ID="lblExchangeRate" runat="server" Text="Exchange rate" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadNumericTextBox ID="txtExchangeRate" runat="server" SkinID="SalesDistribution_Text_Mid"
                                EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalSeparator="." NumberFormat-DecimalDigits="4"
                                TabIndex="29">
                            </telerik:RadNumericTextBox>
                        </td>--%>
                        <td>
                            <telerik:RadTextBox ID="txtExchangeRate" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_2"
                                TabIndex="29" AutoPostBack="true" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfToleranceLimit" runat="server" />
                            <asp:HiddenField ID="hdfTolerancePercentage" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtGroupTCD" runat="server"
                                OnTextChanged="txtGroupTCD_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                TabIndex="30">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnGroupTCD_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtGroupTCDDescription" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfGroupTCDID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPayTerm" runat="server" Text="Pay term"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtPayTerm" runat="server"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtPayTerm_TextChanged"
                                TabIndex="31">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPayTerm" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPayTerm_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPayTermDescription" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPaytermID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblPriceList" runat="server" Text="Default price list"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtPriceList" runat="server"
                                AutoCompleteType="Disabled" AutoPostBack="True" OnTextChanged="txtPriceList_TextChanged"
                                TabIndex="32">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPriceList_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPriceListDescription" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPriceListID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDelivery" runat="server" Text="Delivery"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtDelivery" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="33">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPayment" runat="server" Text="Payment"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtPayment" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="34">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPrice" runat="server" Text="Price"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtPrice" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="35">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblValidity" runat="server" Text="Validity"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtValidity" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="36">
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
                <asp:Label ID="lblSectionHeader4" runat="server" Text="Item Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlItemInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="SalesDistribution_Grid"
                                OnPreRender="grdItemInformation_PreRender" OnNeedDataSource="grdItemInformation_NeedDataSource"
                                OnItemCreated="grdItemInformation_ItemCreated" OnItemDataBound="grdItemInformation_ItemDataBound"
                                ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdItemInformation_ItemCommand"
                                ShowFooter="true" OnCustomAggregate="grdItemInformation_CustomAggregate">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <table id="tblCommandItem" runat="server">
                                            <tr>
                                                <td>
                                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                </td>
                                                <td>
                                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                        onkeydown="AddNewRow(grdItemInformation)" TabIndex="37">
                                                    </asp:LinkButton>
                                                </td>
                                                <td>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:Label ID="lblFixedColumnText" Text="Selected Item : " runat="server" Font-Bold="true"
                                                        SkinID="NoSkin"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </CommandItemTemplate>
                                    <%--<CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdItemInformation)" TabIndex="37">
                                        </asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblFixedColumnText" Text="Selected Item : " runat="server" SkinID="No_Skin"></asp:Label>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                    </CommandItemTemplate>--%>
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
                                        <%--<telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" NumericType="Number"
                                            HeaderText="Sr. No" ReadOnly="true" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" />--%>
                                        <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No"
                                            DataType="System.Int16" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="50px" />
                                        <telerik:GridNumericColumn DataField="SaleQuotationDetailID" UniqueName="SaleQuotationDetailID"
                                            Visible="false" ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="SaleQuotationID" UniqueName="SaleQuotationID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridDropDownColumn DataField="ItemNatureID" HeaderText="Item Nature" UniqueName="ItemNatureID#"
                                            DataType="System.String" HeaderStyle-Width="100px" ListTextField="Description"
                                            ListValueField="ItemNatureID" DataSourceID="dsItemNature" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="ItemNature" UniqueName="ItemNature" HeaderText="Item Nature"
                                            HeaderStyle-Width="150px" DataType="System.String" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID#" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Item" UniqueName="Item#" HeaderText="Item" HeaderStyle-Width="200px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Item1" UniqueName="Item1#" HeaderText="Item Description (Org. Lang.)"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Top"
                                            DataType="System.String" />
                                        <telerik:GridCheckBoxColumn DataField="NA" UniqueName="NA" HeaderText="NA" HeaderStyle-Width="75px"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
                                        <telerik:GridBoundColumn DataField="AdditionalDescription" UniqueName="AdditionalDescription"
                                            HeaderText="Additional Description" HeaderStyle-Width="200px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="AdditionalDescription1" UniqueName="AdditionalDescription1"
                                            HeaderText="Additional Desc. (Org. Lan.)" HeaderStyle-Width="200px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID#" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                                            HeaderStyle-Font-Bold="true" HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM$" HeaderText="UOM" HeaderStyle-Width="200px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridCheckBoxColumn DataField="DecimalAllowed" UniqueName="DecimalAllowed"
                                            DataType="System.Boolean" Visible="false">
                                        </telerik:GridCheckBoxColumn>
                                        <%--<telerik:GridNumericColumn DataField="Units" UniqueName="Units#" HeaderText="Units"
                                            HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right" DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" />--%>
                                        <telerik:GridBoundColumn DataField="Units" UniqueName="Units#" HeaderText="Units"
                                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn DataField="PriceListID" UniqueName="PriceListID" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="PriceListCode" UniqueName="PriceListCode@" HeaderText="Price List Code"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="PriceList" UniqueName="PriceList$$" HeaderText="Price List"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="200px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <%--<telerik:GridNumericColumn DataField="Rate" UniqueName="Rate#" HeaderText="Rate"
                                            HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right" DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" />--%>
                                        <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate#" HeaderText="Rate" HeaderStyle-Font-Bold="true"
                                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="100px" />
                                        <telerik:GridNumericColumn DataField="Cost" UniqueName="Cost" HeaderText="Cost" DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                            Aggregate="Custom" FooterText="Total : " ItemStyle-HorizontalAlign="Right" DataType="System.Decimal"
                                            HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Right"
                                            HeaderStyle-Font-Italic="true" />
                                        <%--<telerik:GridBoundColumn DataField="Amount" UniqueName="Amount#" HeaderText="Amount"
                                            DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" Aggregate="Custom"
                                            FooterText="Total : " FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"
                                            FooterStyle-VerticalAlign="Top" />--%>
                                        <telerik:GridNumericColumn DataField="TCDAmount" UniqueName="TCDAmount" HeaderText="TCDAmount"
                                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ItemTCDAmount" Aggregate="Custom" UniqueName="ItemTCDAmount"
                                            FooterText="Total ItemTCD: " HeaderText="Item TCD Amount" Visible="false" HeaderStyle-Width="100px"
                                            DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ItemTCDDiscountAmount" Aggregate="Custom" UniqueName="ItemTCDDiscountAmount"
                                            FooterText="Total ItemTCD Disc: " HeaderText="Item TCD Discount Amount" Visible="false"
                                            HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="SuspenseAmount" UniqueName="SuspenseAmount"
                                            HeaderText="Suspense Amount" Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal"
                                            NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="NetAmount" UniqueName="NetAmount" HeaderText="Net Amount"
                                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="NetRate" UniqueName="NetRate" HeaderText="Net Rate"
                                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="GroupTCDCode" UniqueName="GroupTCDCode@" HeaderText="Group TCD Code"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="GroupTCD" UniqueName="GroupTCD$$" HeaderText="Group TCD"
                                            HeaderStyle-Width="200px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="false" />
                                        <telerik:GridDateTimeColumn DataField="RequiredDate" UniqueName="RequiredDate" HeaderText="Required Date"
                                            DataType="System.DateTime" HeaderStyle-Width="150px"  DataFormatString="{0:dd-MM-yyyy}" >
                                        </telerik:GridDateTimeColumn>
                                        <%--<telerik:GridTemplateColumn HeaderText="Required Date" DataField="RequiredDate" UniqueName="RequiredDate"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRequiredDate" runat="server" SkinID="SalesDistribution_TextBox_For_Date"
                                                    ReadOnly="true" Style="border: none;" Text='<%# Eval("RequiredDate")%>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:PopupControlExtender ID="pceRequiredDate" runat="server" PopupControlID="pnlRequiredDate"
                                                    TargetControlID="txtRequiredDate" BehaviorID="RequiredDate">
                                                </asp:PopupControlExtender>
                                                <asp:TextBox ID="txtRequiredDate" runat="server" MaxLength="10" SkinID="SalesDistribution_TextBox_For_Date"
                                                    OnTextChanged="txtRequiredDate_TextChanged" AutoPostBack="true" Text='<%# Eval("RequiredDate")%>'>
                                                </asp:TextBox>
                                                <asp:Panel ID="pnlRequiredDate" runat="server" Style="display: none">
                                                    <table>
                                                        <tr>
                                                            <td class="calendar">
                                                                <asp:Calendar ID="calRequiredDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                                                    OnSelectionChanged="calRequiredDate_SelectionChanged" OnVisibleMonthChanged="calRequiredDate_VisibleMonthChanged">
                                                                </asp:Calendar>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>--%>
                                        <telerik:GridNumericColumn DataField="CustomerBranchID" UniqueName="CustomerBranchID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="CustomerBranchCode" UniqueName="CustomerBranchCode@"
                                            HeaderText="Customer Branch Code" HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="CustomerBranch" UniqueName="CustomerBranch$$"
                                            HeaderText="Customer Branch" HeaderStyle-Width="250px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="500px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                                            HeaderStyle-Width="500px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                            HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                             ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" HeaderStyle-Width="250px"
                                            HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                             ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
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
        <div class="Control_Holder">
            <asp:Panel ID="pnlShortCloseReasonInformation" runat="server">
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
                            <asp:Label ID="lblReasonType" runat="server" Text="Short close reason"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReasonTypeCode" AutoCompleteType="Disabled" runat="server"
                                AutoPostBack="true" OnTextChanged="txtReasonTypeCode_TextChanged" SkinID="SalesDistribution_Text_Mid"
                                TabIndex="38" Enabled="false">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnReasonType" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnReasonType_click" TabIndex="-1" Enabled="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtReasonType" AutoCompleteType="Disabled" runat="server"
                                SkinID="SalesDistribution_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfReasonTypeID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader5" runat="server" Text="TCD Information" SkinID="SectionHeaderLabel"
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
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdInvoiceTCD" TabIndex="39" runat="server" SkinID="SalesDistribution_Grid_Without_Height_Max_Width_NoAddRow"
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
                                        <%--<telerik:GridNumericColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%"
                                            DataType="System.Decimal" HeaderStyle-Width="50px" NumericType="Percent" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                            Aggregate="Custom" FooterText="Total: " DataType="System.Decimal" NumericType="Number"
                                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                            FooterStyle-VerticalAlign="Top" FooterStyle-HorizontalAlign="Right" />--%>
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
                        <td colspan="4" valign="top">
                            <%--<asp:Panel ID="pnlTCDAmount" runat="server">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblGrossAmount" runat="server" Text="Gross Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtGrossAmount" runat="server" SkinID="SalesDistribution_Text_Mid"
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
                                            <telerik:RadNumericTextBox ID="txtDiscountAmount" runat="server" SkinID="SalesDistribution_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTCDAmount" runat="server" Text="Tax and charges Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtTCDAmount" runat="server" SkinID="SalesDistribution_Text_Mid"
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
                                            <telerik:RadNumericTextBox ID="txtSuspenseAmount" runat="server" SkinID="SalesDistribution_Text_Mid"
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
                                                SkinID="SalesDistribution_Text_Mid" NumberFormat-DecimalDigits="4" EnabledStyle-HorizontalAlign="Right"
                                                MinValue="0" MaxValue="1">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNetAmount" runat="server" Text="Net Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtNetAmount" runat="server" SkinID="SalesDistribution_Text_Mid"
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
                                                Enabled="true" CommandName="btnCalculateTCD" TabIndex="40" OnClick="btnCalculateTCD_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTotalItemTCDAmount" runat="server" Visible="false" Text="Total Item TCD Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server"
                                                SkinID="SalesDistribution_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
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
                                                SkinID="SalesDistribution_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                NumberFormat-DecimalDigits="4" ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>--%>
                            <asp:Panel ID="pnlTCDAmount" runat="server">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblGrossAmount" runat="server" Text="Gross Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtGrossAmount" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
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
                                            <telerik:RadTextBox ID="txtDiscountAmount" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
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
                                            <telerik:RadTextBox ID="txtTCDAmount" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled"
                                                ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblSuspenseAmount" runat="server" Text="Suspense Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtSuspenseAmount" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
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
                                            <telerik:RadTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
                                                EnabledStyle-HorizontalAlign="Right" MinValue="0" MaxValue="1" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNetAmount" runat="server" Text="Net Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtNetAmount" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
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
                                                ValidationGroup="GetValidation" CommandName="btnCalculateTCD" TabIndex="-1" OnClick="btnCalculateTCD_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTotalItemTCDAmount" runat="server" Visible="false" Text="Total Item TCD Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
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
                                                SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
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
                <asp:Label ID="lblSectionHeader7" runat="server" Text="Other Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlMgrInfo" runat="server">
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
                            <asp:Label ID="lblDirectorOfSales" runat="server" Text="Director of sales"  ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtDirectorOfSalesCode"
                                runat="server" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtDirectorOfSales_TextChanged"
                                TabIndex="41">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDirectorOfSales" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDirectorOfSales_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDirectorOfSales" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDirectorOfSalesID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblSalesMgr" runat="server" Text="Sales manager" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSalesMgrCode" runat="server"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtSalesMgr_TextChanged"
                                TabIndex="42">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesMgr" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesMgr_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesMgr" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalesMgrID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOfficeMgr" runat="server" Text="Office manager"  ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtOfficeMgrCode" runat="server"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtOfficeMgr_TextChanged"
                                TabIndex="43">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOfficeMgr" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOfficeMgr_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOfficeMgr" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOfficeMgrID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
   <%-- <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader6" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlAdditionalInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 20%">
                            <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                TabIndex="44" CssClass="Operation_Button"></asp:LinkButton>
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
    </div>--%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="53"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="SalesDistribution_Tiny_TextBox_For_RecordCount"
                        TabIndex="54" OnTextChanged="txtRecord_TextChanged" AutoPostBack="true">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="55"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="56"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <telerik:RadComboBox SkinID="SalesDistribution_Combo_Without_Width" EnableEmbeddedSkins="false"
                        ID="cmbReportType" TabIndex="-1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbReportType_SelectedIndexChanged">
                    </telerik:RadComboBox>
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="45" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="46" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="47" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="48" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" TabIndex="49" Visible="false" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="50" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        ValidationGroup="SavingValidation" OnClick="btnSaveAndAuthorize_Click" Width="87px"
                        CommandName="SaveAndAuthorize" TabIndex="51" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="52" OnClick="btnLanguage_Click" />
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
                        <asp:ValidationSummary ID="vGetDetailSummary" runat="server" ValidationGroup="GetValidation"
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
            <tr>
                <td align="right">
                    <asp:Label ID="lblShortCloseByCap" runat="server" Text="Short close by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblShortCloseBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblShortCloseDateCap" runat="server" Text="Short close date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblShortCloseDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="HiddenField1" runat="server" />
    <asp:HiddenField ID="hdfModuleID" runat="server" />
    <asp:HiddenField ID="HiddenField2" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:SqlDataSource ID="dsItemNature" runat="server" OnInit="dsItemNature_Init"></asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <table class="PanelTable">
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSaleOrganization" runat="server" ControlToValidate="txtSaleOrganizationCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDistributionChannel" runat="server" ControlToValidate="txtDistributionChannelCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvQuotationNo" runat="server" ControlToValidate="txtQuotationNo"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvQuotationDate" runat="server" ControlToValidate="dtpQuotationDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
          <%--  <asp:RequiredFieldValidator ID="rqfvDirectorOfSales" runat="server" ControlToValidate="txtDirectorOfSalesCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSalesMgr" runat="server" ControlToValidate="txtSalesMgrCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOfficeMgr" runat="server" ControlToValidate="txtOfficeMgrCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <%--<asp:RequiredFieldValidator ID="rqfvRefDocType_GetDetail" runat="server" ControlToValidate="cmbRefDocType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvRefDocNumber" runat="server" ControlToValidate="txtRefDocNo"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefDocNumber_GetDetail" runat="server" ControlToValidate="txtRefDocNo"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomertype" runat="server" ControlToValidate="cmbCustomerType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" Enabled="false"
                ControlToValidate="txtCustomerCode" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerName" runat="server" Enabled="false"
                ControlToValidate="txtCustomerName" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvExchangeRate" runat="server" ControlToValidate="txtExchangeRate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvReasonType" runat="server" ControlToValidate="txtReasonTypeCode"
                Display="None" Enabled="false" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </table>
    </asp:Panel>
    </form>
</body>
</html>
