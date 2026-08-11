<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_mm_Purchase.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_mm_Purchase" Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
    <form id="frmMMPurchase" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
        EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <ClientEvents OnRequestStart="centerLoadingPanel" OnResponseEnd="OnResponseEnd">
        </ClientEvents>
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdtrvwReport">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPendingPurchaseOrder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaytermAndSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseRequestRegisterInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlOrganizationtextchange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchasingOrganisation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlPurchaseorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItem_request" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPreferredSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupby" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />--%>
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlShowAdhocItem" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />--%>
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlIncludePurchase" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludePurchaseReturn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlforstockitem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlDisplayOnlyThosePurchaseWhenStockIsNegative"
                        UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReport">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtrvwReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReportType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPendingPurchaseOrder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaytermAndSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseRequestRegisterInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlOrganizationtextchange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchasingOrganisation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlPurchaseorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItem_request" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPreferredSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupby" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />--%>
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlShowAdhocItem" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />--%>
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlIncludePurchase" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludePurchaseReturn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlforstockitem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlDisplayOnlyThosePurchaseWhenStockIsNegative"
                        UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPendingPurchaseOrder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaytermAndSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchaseRequestRegisterInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlOrganizationtextchange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPurchasingOrganisation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlPurchaseorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItem_request" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPreferredSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupby" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />--%>
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlShowAdhocItem" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />--%>
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlIncludePurchase" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludePurchaseReturn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlforstockitem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlDisplayOnlyThosePurchaseWhenStockIsNegative"
                        UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReferenceDocumentTypeCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReferenceDocumentTypeCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPreferredSupplierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfPreferredSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPreferredSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPreferredSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbRefDocType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbRefDocType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblReferenceDocNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocdate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRefDocNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocdate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocdate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="txtCustomersaleorderCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomersaleorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomersaleorderCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomersaleorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtPPOSupplierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfPPOSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPPOSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPPOSupplierDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPPOSupplier">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfPPOSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPPOSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPPOSupplierDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPaytermsalesorderCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfPaytermsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPaytermsalesorderCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPaytermsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemTypeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeOUWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCodeOUWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitIDOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCodeOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCodeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCategoryCodeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemTypeCodeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemGroupCodeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeSupplier">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupplierGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierGroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSupplierInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupplierCategoryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSupplierInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailSupplier">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItemItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailOrganizationUnitOUWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCustomRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkIncludePurchaseReturn">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludePurchaseReturn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrgunitcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPurRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrgunitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrgunitcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrgunit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPurchasingOrganisationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrganisationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrganisationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrganisationDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReceivingOUCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingOUID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingWHDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingWHID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReceivingOUCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingOUID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingWHDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingWHID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReceivingWHCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingOUID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingWHDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingWHID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReceivingWHCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReceivingOUCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingOUID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReceivingWHCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingWHDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingWHID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRequisitioneremployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfRequisitioneremployeeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRequisitioneremployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRequisitioneremployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionOrderType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbSelectionOrderType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbRefDocType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblReferenceDocNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbPurRefDocType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbPurRefDocType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPurRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblPurReferenceDocNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPurRefDocNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPurRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPurRefDocNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPurRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="PURCHASE REPORT" CssClass="Screen_HeaderInformation"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder">
        <br />
        <asp:Panel ID="pnlReport" runat="server">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblReport" runat="server" Text="Report" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbReport" runat="server" SkinID="Logistic_Combo_Max" TabIndex="1"
                            AutoPostBack="true">
                            <Items>
                                <telerik:RadComboBoxItem runat="server" Selected="True" Text="" Value="0" />
                            </Items>
                            <ItemTemplate>
                                <div style="height: 550px">
                                    <telerik:RadTreeView ID="rdtrvwReport" runat="server" DataFieldID="SoftwareSubComponentID"
                                        DataFieldParentID="ParentReportGroupID" DataTextField="Description" DataValueField="SoftwareSubComponentID"
                                        OnNodeClick="NodeClick_Click">
                                        <DataBindings>
                                            <telerik:RadTreeNodeBinding TextField="Description" Expanded="true" Checked="true"
                                                Checkable="true" />
                                        </DataBindings>
                                    </telerik:RadTreeView>
                                </div>
                            </ItemTemplate>
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlReportType" runat="server">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblReportType" runat="server" Text="Report type"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbReportType" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="2">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlDocumentstatus" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblDocumentstatus" runat="server" Text="Document status" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbDocumentstatus" AutoPostBack="true" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="3">
                        </telerik:RadComboBox>
                        <%--OnSelectedIndexChanged="cmbDocumentstatus_SelectedIndexChanged"--%>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="PnlCurrency" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblcurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Logistic_Combo_Max"
                            HighlightTemplatedItems="true" DropDownWidth="470px" TabIndex="4" AutoPostBack="true">
                            <%--OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged"--%>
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
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="PnlOrganizationtextchange" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblOrgunit" runat="server" Text="Org. unit"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtOrgunitcode" runat="server" SkinID="Logistic_Text_Mid"
                            AutoCompleteType="Disabled" OnTextChanged="txtOrgunitcode_TextChanged" AutoPostBack="true"
                            TabIndex="5">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnOrgunit" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnOrgunit_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfOrgunitID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtOrgunit" runat="server" SkinID="Logistic_Text_ReadOnly"
                            AutoCompleteType="Disabled" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlItem_request" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblRequirementTrackingNumber" runat="server" Text="Req. tracking no. "></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" TabIndex="6" AutoCompleteType="Disabled"
                            ID="txtRequirementTrackingNumber" runat="server">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblRequisitioneremployee" runat="server" Text="Requisitioner employee"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtRequisitioneremployeeCode"
                            TabIndex="7" OnTextChanged="txtRequisitioneremployeeCode_TextChanged" AutoPostBack="true"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnRequisitioneremployeeCode" runat="server"
                            OnClick="imgbtnRequisitioneremployeeCode_Click" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfRequisitioneremployeeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtRequisitioneremployee" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlPreferredSupplier" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblPreferredSupplier" runat="server" Text="Preferred supplier"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPreferredSupplierCode" TabIndex="8"
                            AutoPostBack="true" OnTextChanged="txtPreferredSupplierCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnPreferredSupplier" runat="server" OnClick="imgbtnPreferredSupplier_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfPreferredSupplierID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtPreferredSupplier" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlPendingPurchaseOrder" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblOrdertype" runat="server" Text="Order type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionOrderType" AutoPostBack="true" runat="server"
                            OnSelectedIndexChanged="cmbSelectionOrderType_SelectedIndexChanged" SkinID="Logistic_Combo_Max"
                            TabIndex="9">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlPaytermAndSupplier" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblPayterm" runat="server" Text="Pay term"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPaytermsalesorderCode" TabIndex="10"
                            OnTextChanged="txtPaytermsalesorderCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnPaytermsalesorder" runat="server" OnClick="imgbtnPaytermsalesorder_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfPaytermsalesorder" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtPaytermsalesorder" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <%--<td>
                        <asp:Label ID="lblCustomerpendingsale" runat="server" Text="Customer"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCustomersaleorderCode" TabIndex="9"
                            OnTextChanged="txtCustomersaleorderCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnCustomersaleorder" runat="server" OnClick="imgbtnCustomersaleorder_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfCustomersaleorder" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCustomersaleorder" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>--%>
                    <td>
                        <asp:Label ID="lblPPOSupplier" runat="server" Text="Supplier"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtPPOSupplierCode" runat="server" AutoPostBack="true" OnTextChanged="txtPPOSupplierCode_TextChanged"
                            SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" TabIndex="9">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnPPOSupplier" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnPPOSupplier_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfPPOSupplierID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtPPOSupplierDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlPurchasingOrganisation" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblPurchasingOrganisation" runat="server" Text="Purchasing org."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtPurchasingOrganisationCode" runat="server" SkinID="Logistic_Text_Mid"
                            AutoPostBack="true" TabIndex="10" OnTextChanged="txtPurchasingOrganisationCode_TextChanged"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnPurchasingOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" OnClick="imgbtnPurchasingOrganization_Click" />
                        <asp:HiddenField ID="hdfPurchasingOrganisationID" runat="server" />
                        <asp:HiddenField ID="hdfPurchasingOrganizationLevelID" runat="server" />
                        <asp:HiddenField ID="hdfPO_CompanyID" runat="server" />
                        <asp:HiddenField ID="hdfPO_OrganizationUnitID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtPurchasingOrganisationDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1" AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblRefDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbRefDocType" AutoPostBack="true" OnSelectedIndexChanged="cmbRefDocType_SelectedIndexChanged"
                            TabIndex="11" runat="server" SkinID="Logistic_Combo" DropDownWidth="148">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblReferenceDocNo" runat="server" Text="Ref. doc. no."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" TabIndex="12" ID="txtRefDocNumber"
                            runat="server" OnTextChanged="txtRefDocNumber_TextChanged" AutoPostBack="true"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnReferenceDocNo" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnReferenceDocNo_click" />
                        <asp:HiddenField ID="hdfRefDocID" runat="server" />
                        <asp:HiddenField ID="hdfRefDocReferenceID" runat="server" />
                        <asp:HiddenField ID="hdfRefDocSoftwareSubComponentID" runat="server" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="PnlPurchaseorder" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblReceivingOUCode" runat="server" Text="Receiving OU"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtReceivingOUCode" AutoCompleteType="Disabled" runat="server"
                            AutoPostBack="true" OnTextChanged="txtReceivingOUCode_TextChanged" SkinID="Logistic_Text_Mid"
                            TabIndex="13">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnReceivingOUCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnReceivingOUCode_click" TabIndex="-1" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtReceivingOU" AutoCompleteType="Disabled" runat="server"
                            SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfReceivingOUID" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lblReceivingWHCode" runat="server" Text="Receiving WH" Visible="false"></asp:Label>
                    </td>
                    <td Visible="false">
                        <telerik:RadTextBox ID="txtReceivingWHCode" AutoCompleteType="Disabled" runat="server"
                            OnTextChanged="txtReceivingWHCode_TextChanged" AutoPostBack="true" SkinID="Logistic_Text_Mid"
                            TabIndex="14">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnReceivingWHCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnReceivingWHCode_click" TabIndex="-1" />
                    </td>
                    <td colspan="2" Visible="false">
                        <telerik:RadTextBox ID="txtReceivingWHDescription" AutoCompleteType="Disabled" runat="server"
                            SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfReceivingWHID" runat="server" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlBr1" runat="server" Visible="false">
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlPurchaseRequestRegisterInfo" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblPurRefDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbPurRefDocType" AutoPostBack="true" OnSelectedIndexChanged="cmbPurRefDocType_SelectedIndexChanged"
                            TabIndex="10" runat="server" SkinID="Logistic_Combo" DropDownWidth="148">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblPurReferenceDocNo" runat="server" Text="Ref. doc. no."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" TabIndex="11" ID="txtPurRefDocNumber"
                            runat="server" OnTextChanged="txtPurRefDocNumber_TextChanged" AutoPostBack="true"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnPurReferenceDocNo" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnPurReferenceDocNo_Click" />
                        <asp:HiddenField ID="hdfPurRefDocID" runat="server" />
                        <asp:HiddenField ID="hdfPurRefDocReferenceID" runat="server" />
                        <asp:HiddenField ID="hdfPurRefDocSoftwareSubComponentID" runat="server" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%-- <asp:Panel ID="pnlSupplierItemInformation" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblItemTypeItemWise" runat="server" Text="Item type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCodeItemWise" TabIndex="2"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemTypeItemWise" runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemType1" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemTypeItemWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSupplierGroup1" runat="server" Text="Supplier group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierGroupCode1" TabIndex="2"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnSupplierGroup1" runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfSupplierGroupID1" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplierGroup1" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItemGroupItemWise" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCodeItemWise" TabIndex="2"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroupItemWise" runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemGroupIDItemWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemGroupItemWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSupplierCategory1" runat="server" Text="Supplier category"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierCategoryCode1" TabIndex="2"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnSupplierCategory1" runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfSupplierCategoryID1" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplierCategory1" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItemCategoryItemWise" runat="server" Text="Item category"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCodeItemWise" TabIndex="2"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategoryItemWise" runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemCategoryIDItemWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemCategoryItemWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSelectionTypeSupplier1" runat="server" Text="Selection type"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeSupplier1" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="1">
                        </telerik:RadComboBox>
                    </td>
                     <td>
                        <asp:Label ID="lblSupplier1" runat="server" Text="Supplier"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierCode1" TabIndex="2"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnSupplier1" runat="server" ImageUrl="../Image/Component_Search.png"
                            />
                        <asp:HiddenField ID="hdfSupplierID1" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplier1" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td> 
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Selection type"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="RadComboBox1" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="1">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSupplier1" runat="server" Text="Supplier"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierCode1" TabIndex="2"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnSupplier1" runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfSupplierID1" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplier1" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItemItemWise" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCodeItemWise" TabIndex="2" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemItemWise" runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemIDItemWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemItemWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <telerik:RadGrid ID="grdSupplierInformation1" runat="server" SkinID="Logistic_Grid_Without_Height"
                            Height="250px" DataSourceID="SqlDataSource1" GridLines="None" AllowPaging="true"
                            PageSize="10" PagerStyle-Mode="NextPrev" PagerStyle-Visible="true" PagerStyle-Position="Bottom">
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="SupplierID" DataSourceID="SqlDataSource1">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="20px"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" TabIndex="3" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" TabIndex="2" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="SupplierID" UniqueName="SupplierID" HeaderText="SupplierID"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Int32" HeaderStyle-Font-Bold="true" ReadOnly="True" Visible="false"
                                        SortExpression="SupplierID">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" HeaderStyle-Width="150px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" SortExpression="Code">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Description" HeaderText="Description" HeaderStyle-Width="200px"
                                        SortExpression="Description" UniqueName="Description">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="<%$ ConnectionStrings:METACUBEConnectionString %>"
                            SelectCommand="SELECT [SupplierID], [Code], [Description] FROM [MM_msupplier]">
                        </asp:SqlDataSource>
                    </td>
                    <td colspan="4">
                        <telerik:RadGrid ID="RadGrid1" runat="server" SkinID="Logistic_Grid_Without_Height"
                            Height="250px" DataSourceID="SqlDataSource1" GridLines="None" AllowPaging="true"
                            PageSize="10" PagerStyle-Mode="NextPrev" PagerStyle-Visible="true" PagerStyle-Position="Bottom">
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="ItemID" DataSourceID="SqlDataSource2">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="20px"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" TabIndex="3" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" TabIndex="2" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="ItemID" UniqueName="ItemID" HeaderText="ItemID"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Int32" HeaderStyle-Font-Bold="true" ReadOnly="True" Visible="false"
                                        SortExpression="ItemID">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" HeaderStyle-Width="150px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" SortExpression="Code">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Description" HeaderText="Description" HeaderStyle-Width="200px"
                                        SortExpression="Description" UniqueName="Description">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <asp:SqlDataSource ID="SqlDataSource4" runat="server" ConnectionString="<%$ ConnectionStrings:METACUBEConnectionString %>"
                            SelectCommand="SELECT [ItemID], [Code], [Description] FROM [MM_mItem]"></asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="right" style="padding-right: 3%">
                        <asp:Button ID="Button2" runat="server" Text="Get Detail" CssClass="Button" ValidationGroup="GetValidation"
                            CommandName="GetDetail" TabIndex="23" />
                    </td>
                    <td colspan="4" align="right" style="padding-right: 3%">
                        <asp:Button ID="Button3" runat="server" Text="Get Detail" CssClass="Button" ValidationGroup="GetValidation"
                            CommandName="GetDetail" TabIndex="23" />
                    </td>
                </tr>
            </table>
        </asp:Panel>--%>
        <asp:Panel ID="pnlItemWiseOUWiseInformation" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblItemTypeItemWise" runat="server" Text="Item type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCodeItemWise" TabIndex="15"
                            AutoPostBack="true" OnTextChanged="txtItemTypeCodeItemWise_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemTypeItemWise" runat="server" OnClick="imgbtnItemTypeItemWise_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemTypeIDItemWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemTypeItemWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemGroupItemWise" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCodeItemWise" TabIndex="16"
                            AutoPostBack="true" OnTextChanged="txtItemGroupCodeItemWise_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroupItemWise" runat="server" OnClick="imgbtnItemGroupItemWise_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemGroupIDItemWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemGroupItemWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemCategoryItemWise" runat="server" Text="Item category"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCodeItemWise" TabIndex="17"
                            AutoPostBack="true" OnTextChanged="txtItemCategoryCodeItemWise_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategoryItemWise" runat="server" OnClick="imgbtnItemCategoryItemWise_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemCategoryIDItemWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemCategoryItemWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSelectionTypeItemWise" runat="server" Text="Selection type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeItemWise" runat="server" AutoPostBack="true"
                            SkinID="Logistic_Combo_Max" OnSelectedIndexChanged=" cmbSelectionTypeItemWise_SelectedIndexChanged"
                            TabIndex="18">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblSelectionTypeOUWise" runat="server" Text="Selection type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeOUWise" runat="server" AutoPostBack="true"
                            SkinID="Logistic_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeOUWise_SelectedIndexChanged"
                            TabIndex="19">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemItemWise" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCodeItemWise" TabIndex="20"
                            AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemCodeItemWise_TextChanged"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemItemWise" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnItem1_Click" />
                        <asp:HiddenField ID="hdfItemIDItemWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemItemWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblOrganizationUnitCodeOUWise" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtOrganizationUnitCodeOUWise" runat="server" SkinID="Logistic_Text_Mid"
                            AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCodeOUWise_TextChanged"
                            AutoPostBack="true" TabIndex="21">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnOrganizationUnitOUWise" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnOrganizationUnitOUWise_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfOrganizationUnitIDOUWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtOrganizationUnitOUWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            AutoCompleteType="Disabled" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlItemWiseOUWiseInformationGrid" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="4">
                        <telerik:RadGrid ID="grdItemInformationItemWise" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdItemInformationItemWise_PreRender" AllowMultiRowEdit="true" Height="300px"
                            TabIndex="23">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdItemInformationItemWise_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdItemInformationItemWise_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Item Code"
                                        DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Item"
                                        DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Item (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                    <td colspan="4">
                        <telerik:RadGrid ID="grdOrganizationUnitInformationOUWise" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdOrganizationUnitInformation_PreRender" AllowMultiRowEdit="true"
                            Height="300px" TabIndex="25">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdOrganizationUnitInformationOUWise_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdOrganizationUnitInformationOUWise_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                        Visible="false" NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Organization Unit Code"
                                        DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Organization Unit"
                                        DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Organization Unit (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailItemItemWise" runat="server" Text="Get Detail" CssClass="btn_LightBlue"
                            ValidationGroup="GetValidation" OnClick="btnGetDetailItemItemWise_Click" CommandName="GetDetail"
                            TabIndex="22" />
                    </td>
                    <td colspan="4" align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailOrganizationUnitOUWise" runat="server" Text="Get Detail"
                            CssClass="btn_LightBlue" ValidationGroup="GetValidation" OnClick="btnGetDetailOrganizationUnitOUWise_Click"
                            CommandName="GetDetail" TabIndex="24" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlCompanyReferenceDocument" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblCompanyCode" runat="server" Text="Company"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="Logistic_Text_Mid"
                            AutoPostBack="true" TabIndex="1" OnTextChanged="txtCompanyCode_TextChanged">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnCompanyCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" OnClick="imgbtnCompany_Click" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCompany" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfCompanyID" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lblRefDocCurrency" runat="server" Text="Currency"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbReferenceDocumentTypeCurrency" runat="server" SkinID="Logistic_Combo"
                            HighlightTemplatedItems="true" DropDownWidth="200px" TabIndex="4" AutoPostBack="true">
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
                        <asp:Label ID="lblReferenceDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbReferenceDocumentType" AutoPostBack="true" TabIndex="11"
                            runat="server" SkinID="Logistic_Combo" DropDownWidth="148">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlSupplierInformation" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblSupplierGroup" runat="server" Text="Supplier group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierGroupCode" TabIndex="26"
                            AutoPostBack="true" OnTextChanged="txtSupplierGroupCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnSupplierGroup" OnClick="imgbtnSupplierGroup_Click"
                            runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfSupplierGroupID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplierGroup" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblSupplierCategory" runat="server" Text="Supplier category"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierCategoryCode" TabIndex="27"
                            AutoPostBack="true" OnTextChanged="txtSupplierCategoryCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnSupplierCategory" runat="server" OnClick="imgbtnSupplierCategory_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfSupplierCategoryID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplierCategory" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSelectionTypeSupplier" runat="server" Text="Selection type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeSupplier" AutoPostBack="true" runat="server"
                            SkinID="Logistic_Combo_Max" TabIndex="28" OnSelectedIndexChanged="cmbSelectionTypeSupplier_SelectedIndexChanged">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblSupplier" runat="server" Text="Supplier"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierCode" TabIndex="29"
                            AutoPostBack="true" OnTextChanged="txtSupplierCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnSupplier" runat="server" OnClick="imgbtnSupplier_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfSupplierID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplier" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlSupplierInformationGrid" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="8">
                        <telerik:RadGrid ID="grdSupplierInformation" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdSupplierInformation_PreRender" AllowMultiRowEdit="true" Height="300px"
                            TabIndex="31">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdSupplierInformation_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdSupplierInformation_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="SupplierID" UniqueName="SupplierID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Supplier Code"
                                        DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Supplier"
                                        DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Supplier (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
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
                    <td align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailSupplier" runat="server" Text="Get Detail" CssClass="btn_LightBlue"
                            OnClick="btnGetDetailSupplier_Click" ValidationGroup="GetValidation" CommandName="GetDetail"
                            TabIndex="30" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlBr2" runat="server" Visible="false">
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlItemInformation" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblItemType" runat="server" Text="Item type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCode" TabIndex="32"
                            AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemType" runat="server" OnClick="imgbtnItemType_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemGroup" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCode" TabIndex="33"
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
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCode" TabIndex="34"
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
                <tr>
                    <td>
                        <asp:Label ID="lblSelectionTypeItem" runat="server" Text="Selection type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeItem" runat="server" AutoPostBack="true"
                            SkinID="Logistic_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeItem_SelectedIndexChanged"
                            TabIndex="35">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCode" TabIndex="36" AutoCompleteType="Disabled"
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
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlItemInformationGrid" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="8">
                        <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdItemInformation_PreRender" AllowMultiRowEdit="true" Height="300px"
                            TabIndex="38">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdItemInformation_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdItemInformation_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Item Code"
                                        DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Item"
                                        DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Item (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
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
                    <td align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailItem" runat="server" Text="Get Detail" CssClass="btn_LightBlue"
                            ValidationGroup="GetValidation" OnClick="btnGetDetailItem_Click" CommandName="GetDetail"
                            TabIndex="37" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlOrganizationUnitInformation" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblSelectionTypeOrganizationUnit" runat="server" Text="Selection type"
                            SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeOrganizationUnit" runat="server" AutoPostBack="true"
                            SkinID="Logistic_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeOrganizationUnit_SelectedIndexChanged"
                            TabIndex="39">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblOrganizationUnit" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Logistic_Text_Mid"
                            AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                            AutoPostBack="true" TabIndex="40">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Logistic_Text_ReadOnly"
                            AutoCompleteType="Disabled" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlOrganizationUnitInformationGrid" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="8">
                        <telerik:RadGrid ID="grdOrganizationUnitInformation" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdOrganizationUnitInformation_PreRender" AllowMultiRowEdit="true"
                            Height="300px" TabIndex="42">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdOrganizationUnitInformation_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdOrganizationUnitInformation_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                        Visible="false" NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Organization Unit Code"
                                        DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Organization Unit"
                                        DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Organization Unit (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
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
                    <td align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailOrganizationUnit" runat="server" Text="Get Detail" CssClass="btn_LightBlue"
                            ValidationGroup="GetValidation" OnClick="btnGetDetailOrganizationUnit_Click"
                            CommandName="GetDetail" TabIndex="41" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlBr3" runat="server" Visible="false">
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlGroupby" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblgroupby" runat="server" Text="Group by" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbgroupby" runat="server" SkinID="Logistic_Combo_Max" TabIndex="43"
                            AutoPostBack="true">
                            <%--OnSelectedIndexChanged="cmbgroupby_SelectedIndexChanged" --%>
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlDuration" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:RadioButton ID="optDuration" runat="server" GroupName="CallFromTo" Text="Duration"
                            AutoPostBack="true" OnCheckedChanged="optDurationOption_CheckedChanged" TextAlign="Right"
                            TabIndex="44" />
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbDuration" runat="server"
                            AutoPostBack="true" OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged"
                            TabIndex="45">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            OnCheckedChanged="optDurationOption_CheckedChanged" Text="Custom range" TextAlign="Right"
                            TabIndex="46" />
                    </td>
                    <td class="calendar">
						<asp:TextBox ID="txtStartingDate" runat="server" ValidationGroup="SavingValidation"
							AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
							TabIndex="47" />
						<asp:Calendar ID="calStartingDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
							OnSelectionChanged="calStartingDate_SelectionChanged"></asp:Calendar>
						<asp:PopupControlExtender ID="pceStartingDate" runat="server" TargetControlID="txtStartingDate"
							PopupControlID="calStartingDate" BehaviorID="StartingDate" />
					</td>
                    <td align="center">
                        <asp:Label ID="lblAND" runat="server" Text="And"></asp:Label>
                    </td>
                    <td class="calendar">
						<asp:TextBox ID="txtEndingDate" runat="server" ValidationGroup="SavingValidation"
							AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
							TabIndex="48" />
						<asp:Calendar ID="calEndingDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
							OnSelectionChanged="calEndingDate_SelectionChanged"></asp:Calendar>
						<asp:PopupControlExtender ID="pceEndingDate" runat="server" TargetControlID="txtEndingDate"
							PopupControlID="calEndingDate" BehaviorID="EndingDate" />
					</td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlAsOnDate" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAsOnDate" runat="server" Text="As on date"></asp:Label>
                    </td>
                    <td class="calendar">
						<asp:TextBox ID="txtAsOnDate" runat="server" ValidationGroup="SavingValidation"
							AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
							TabIndex="47" />
						<asp:Calendar ID="calAsOnDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
							OnSelectionChanged="calAsOnDate_SelectionChanged"></asp:Calendar>
						<asp:PopupControlExtender ID="pceAsOnDate" runat="server" TargetControlID="txtAsOnDate"
							PopupControlID="calAsOnDate" BehaviorID="AsOnDate" />
					</td>
                </tr>
            </table>
        </asp:Panel>
        <%--<asp:Panel ID="pnlIncludeAdhocItem" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="2">
                        <asp:CheckBox ID="chkIncludeAdhocItem" runat="server" Text="Include adhoc item" TabIndex="37" />
                    </td>
                </tr>
            </table>
        </asp:Panel>--%>
        <asp:Panel ID="pnlIncludeZeroInformation" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="2">
                        <asp:CheckBox ID="chkIncludeZeroInformation" runat="server" Text="Include zero information"
                            TabIndex="49" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlIndividualPages" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="2">
                        <asp:CheckBox ID="chkIndividualPages" runat="server" Text="Individual pages" TabIndex="50" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%--<asp:Panel ID="pnlIncludePurchase" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="3">
                        <asp:CheckBox ID="chkIncludePurchase" runat="server" Text="Include purchase"
                            TabIndex="40" />
                    </td>
                </tr>
            </table>
        </asp:Panel>--%>
        <asp:Panel ID="pnlIncludePurchaseReturn" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1" runat="server">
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
                    <td colspan="2">
                        <asp:CheckBox ID="chkIncludePurchaseReturn" runat="server" OnCheckedChanged="chkIncludePurchaseReturn_CheckedChanged"
                            AutoPostBack="true" Text="Include purchase return" TabIndex="51" />
                    </td>
                    <td colspan="3">
                        <asp:CheckBox ID="chkDisplayOnlyThosePurchaseWhenStockIsNegative" runat="server"
                            Text="Display only those purchase when stock is negative" TabIndex="52" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlforstockitem" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <td colspan="6">
                        <asp:CheckBox ID="ChkDspstk" runat="server" Text="Consider required date" AutoPostBack="true"
                            OnCheckedChanged="ChkDspstk_OnCheckedChanged" TabIndex="49" Visible="true" />
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbconsiderdays" runat="server"
                            AutoPostBack="true" TabIndex="53" Width="43%" Visible="false">
                        </telerik:RadComboBox>
                        &nbsp;
                        <asp:Label ID="lbldaysforconsideration" runat="server" Text="days" Visible="false">
                        </asp:Label>
                    </td>
                    <%--OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged"--%>
                </tr>
            </table>
        </asp:Panel>
        <%--<asp:Panel ID="pnlAsOnDate" runat="server" Visible="false">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                        <asp:Label ID="lblAsOnDate" runat="server" Text="As on date"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadDatePicker ID="txtAsOnDate" runat="server" SkinID="Logistic_txt" TabIndex="43">
                        </telerik:RadDatePicker>
                    </td>
                </tr>
            </table>
        </asp:Panel>--%>
        <br />
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="54" ValidationGroup="SavingValidation" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="55" />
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
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvItem" runat="server" ControlToValidate="txtItemCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <%--<asp:RequiredFieldValidator ID="rqfvReportType" runat="server" ControlToValidate="cmbReportType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        <asp:RequiredFieldValidator ID="rqfvSupplier" runat="server" ControlToValidate="txtSupplierCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReport" runat="server" ControlToValidate="cmbReport"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvItem1" runat="server" ControlToValidate="txtItemCodeItemWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOrganizationunit" runat="server" ControlToValidate="txtOrganizationUnitCodeOUWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOrganizationunit2" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <%--<asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="txtEndingDate"
            ControlToCompare="txtStartingDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Operator="GreaterThanEqual"></asp:CompareValidator>--%>
    </asp:Panel>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
