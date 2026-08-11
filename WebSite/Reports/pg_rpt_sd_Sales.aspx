<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_sd_Sales.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_sd_Sales" Theme="MetaCubeSkin" StylesheetTheme="SalesDistributionSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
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
    <form id="frmSDSalesReports" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                     <telerik:AjaxUpdatedControl ControlID="hdfSalesManID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesMan" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdtrvwReport">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleNature" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesOrganizationTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDistributionChannelTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCommission" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPayTermTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocumentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOptionCustomerSalesManOUInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlParentSaleTerritory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCalenderInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemPriceListConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemRePricing" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr4" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCriticality" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSSC" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroSale" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCustomer_advance_information" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleValueIsInclusiveOfOverHead" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesTerritoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseItemWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseSalesManWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeBalanceUnderMainArea" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConsiderSaleInvoiceForSummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeInbuiltUnits" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDisplaySummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeDirectCommission" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeCommissionAsSeniorEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCombineReferenceDocumentWithSalesInvoice"
                        UpdatePanelRenderMode="Inline" />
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
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleNature" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesOrganizationTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDistributionChannelTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCommission" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPayTermTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocumentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOptionCustomerSalesManOUInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlParentSaleTerritory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCalenderInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemPriceListConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemRePricing" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr4" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCriticality" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroSale" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCustomer_advance_information" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleValueIsInclusiveOfOverHead" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesTerritoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseItemWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseSalesManWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSSC" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeBalanceUnderMainArea" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConsiderSaleInvoiceForSummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeInbuiltUnits" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDisplaySummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeDirectCommission" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeCommissionAsSeniorEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCombineReferenceDocumentWithSalesInvoice"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleNature" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesOrganizationTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDistributionChannelTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCommission" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPayTermTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocumentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOptionCustomerSalesManOUInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlParentSaleTerritory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCalenderInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemPriceListConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemRePricing" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr4" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCriticality" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroSale" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCustomer_advance_information" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleValueIsInclusiveOfOverHead" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesTerritoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseItemWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseSalesManWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeBalanceUnderMainArea" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSSC" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConsiderSaleInvoiceForSummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeInbuiltUnits" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDisplaySummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeDirectCommission" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeCommissionAsSeniorEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCombineReferenceDocumentWithSalesInvoice"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleNature" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesOrganizationTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDistributionChannelTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCommission" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPayTermTextChange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocumentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOptionCustomerSalesManOUInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlParentSaleTerritory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCalenderInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemPriceListConditions" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemRePricing" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr4" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCriticality" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroSale" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCustomer_advance_information" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleValueIsInclusiveOfOverHead" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesTerritoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseItemWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseSalesManWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeBalanceUnderMainArea" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSSC" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConsiderSaleInvoiceForSummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeInbuiltUnits" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDisplaySummary" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeDirectCommission" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeCommissionAsSeniorEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCombineReferenceDocumentWithSalesInvoice"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optItemGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optItemCategory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSaleTypeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSaleType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSaleType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCalenderDetailFromCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCalenderDetailFromID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCalenderDetailFromCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCalenderDetailFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCalenderDetailFrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCalenderDetailFromID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCalenderDetailFromCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCalenderDetailFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCalenderDetailToCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCalenderDetailToID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCalenderDetailToCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCalenderDetailTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCalenderDetailTo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCalenderDetailToID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCalenderDetailToCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCalenderDetailTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- Item --%>
            <telerik:AjaxSetting AjaxControlID="txtLoginCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfLoginCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtLoginCompanyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtLoginCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReferenceDocumentTypeCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnLoginCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfLoginCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtLoginCompanyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtLoginCompany" UpdatePanelRenderMode="Inline" />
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- Customer --%>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCategoryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerGroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- Company --%>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSOItemPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfIRPWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfIRPRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompany">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSOItemPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfIRPWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfIRPRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnICSalesOrganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfICSalesOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICSalesOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfICDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtICSalesOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfICSalesOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICSalesOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfICDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnICDistributionChannel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfICDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtICDistributionChannelCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfICDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtICDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- SalesMan --%>
            <telerik:AjaxSetting AjaxControlID="txtSalesManCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesManID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesMan" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesmanpendingsalesorderCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfsalesmanpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesmanpendingsalesorderCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesmanpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesmanpendingsalesorder">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfsalesmanpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesmanpendingsalesorderCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesmanpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPaytermsalesorderCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfPaytermsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPaytermsalesorderCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPaytermsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomersaleorderCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomersaleorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomersaleorderCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomersaleorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesManCodeSMWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesManIDSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManCodeSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesPersonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonCodeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesPersonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesPersonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonCodeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesPersonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeSalesManSMWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- Customer Wise & Item Wise --%>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCodeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCategoryCodeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerCategoryIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCategoryCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCategoryItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerInformationItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerGroupCodeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerGroupIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerGroupCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerGroupItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerInformationItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeCustomerItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerInformationItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailCustomerItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblItemItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailItemItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeOUWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblOrganizationUnitCodeOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitIDOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCodeOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdOrganizationUnitInformationOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailOrganizationUnitOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCodeCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCategoryCodeCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemTypeCodeCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemGroupCodeCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItemCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblItemCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailItemCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--Customer Wise & Supplier Wise--%>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCodeSalesManWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerIDSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCodeSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCategoryCodeSalesManWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerCategoryIDSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCategoryCodeSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCategorySalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerIDSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCodeSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerInformationSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerGroupCodeSalesManWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerGroupIDSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerGroupCodeSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerGroupSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerIDSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCodeSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerInformationSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeCustomerSalesManWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerIDSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCodeSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerInformationSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailCustomerSalesManWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCodeOUWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitIDOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCodeOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitOUWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCodeItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemItemWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesManCodeCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesManIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeSalesManCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblSalesManCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesManIDCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManCodeCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesManCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalesManInformationCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailSalesManCustomerWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- Get Detail --%>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailOrganizationUnitOUWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItemItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailSalesManSMWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailCustomerItemWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseItemWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailCustomerSalesManWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseSalesManWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailSalesManCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseSalesManWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemWiseOUWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlpendingsalesorder" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItemCustomerWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerWiseItemWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- Duration --%>
            <telerik:AjaxSetting AjaxControlID="optDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCustomRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCWDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCWCustomRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--SalesTerritory--%>
            <telerik:AjaxSetting AjaxControlID="txtSalesTerritoryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesTerritoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesTerritoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesTerritory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnParentSaleTerritory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfParentSaleTerritoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtParentSaleTerritoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtParentSaleTerritory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtParentSaleTerritoryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfParentSaleTerritoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtParentSaleTerritoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtParentSaleTerritory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailSalesTerritory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesTerritoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeSalesTerritory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesTerritoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemGroupCodeIGWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupIDIGWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCodeIGWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupIGWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemGroupInformationIGWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemGroupIGWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupIDIGWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCodeIGWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupIGWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemGroupInformationIGWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItemGroupIGWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItemGroupIGWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCategoryCodeICWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryIDICWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCodeICWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryICWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemCategoryInformationICWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemCategoryICWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryIDICWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCodeICWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryICWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemCategoryInformationICWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItemCategoryICWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItemCategoryICWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemCategoryInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optSalesMan">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation_Grid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesManInformationSMWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDistributionChannelCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkCommission">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSOItemPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblSOItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSOCodeItemPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSOItemPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSOItemPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSOItemPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSOItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDCCodeItemPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDCItemPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCCodeItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDCItemPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPayTermCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrgunitcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrgunitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrgunitcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrgunit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRefDocNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbRefDocType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbRefDocType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRetailPriceListCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtIRPRetailPriceListCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtIRPRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfIRPRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWholeSalePriceListCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtIRPWholeSalePriceListCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtIRPWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfIRPWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnRetailPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnIRPRetailPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtIRPRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfIRPRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWholeSalePriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnIRPWholeSalePriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtIRPWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtIRPWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfIRPWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkRetailPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkWholeSalePriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="SALES REPORT" CssClass="Screen_HeaderInformation"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlReport" runat="server">
                <table class="PanelTable_1">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblReport" runat="server" Text="Report" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbReport" runat="server" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="1" AutoPostBack="true">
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
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlReportType" runat="server">
                <table class="PanelTable_1">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblReportType" runat="server" Text="Report type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbReportType" runat="server" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="2" OnSelectedIndexChanged="cmbReportType_SelectedIndexChanged" AutoPostBack="true">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlSaleType" runat="server">
                <table class="PanelTable_1" width="100%">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblSaleType" runat="server" Text="Sales type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSaleTypeCode" TabIndex="3"
                                AutoPostBack="true" OnTextChanged="txtSaleTypeCode_TextChanged" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSaleType" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSaleType_Click" />
                            <asp:HiddenField ID="hdfSaleTypeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSaleType" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDocumentstatus" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDocumentstatus" runat="server" Text="Document status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbDocumentstatus" AutoPostBack="true" runat="server" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="4">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlBr1" runat="server" Visible="false">
                <br />
            </asp:Panel>
            <asp:Panel ID="pnlCurrency" runat="server">
                <table class="PanelTable_1">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblcurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="SalesDistribution_Combo_Max"
                                HighlightTemplatedItems="true" DropDownWidth="440px" TabIndex="4" AutoPostBack="true">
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
            <asp:Panel ID="pnlParentSaleTerritory" runat="server">
                <table class="PanelTable_1">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblParentSaleTerritory" runat="server" Text="Parent sales territory"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtParentSaleTerritoryCode"
                                TabIndex="4" AutoPostBack="true" OnTextChanged="txtParentSaleTerritoryCode_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnParentSaleTerritory" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnParentSaleTerritory_Click" />
                            <asp:HiddenField ID="hdfParentSaleTerritoryID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtParentSaleTerritory" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlOrganizationUnitTextChange" runat="server" Visible="false">
                <table class="PanelTable_1" width="100%">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblOrgunit" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrgunitcode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" OnTextChanged="txtOrgunitcode_TextChanged" AutoPostBack="true"
                                TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrgunit" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrgunit_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfOrgunitID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrgunit" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlSalesOrganizationTextChange" runat="server" Visible="false">
                <table class="PanelTable_1" width="100%">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblSalesOrganization" runat="server" Text="Sales organization"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalesOrganizationCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" OnTextChanged="txtSalesOrganizationCode_TextChanged"
                                AutoPostBack="true" TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesOrganization_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfSalesOrganizationID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesOrganization" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDistributionChannelTextChange" runat="server" Visible="false">
                <table class="PanelTable_1" width="100%">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDistributionChannel" runat="server" Text="Distribution channel"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDistributionChannelCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" OnTextChanged="txtDistributionChannelCode_TextChanged"
                                AutoPostBack="true" TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDistributionChannel_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfDistributionChannelID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDistributionChannel" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlpendingsalesorder" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSalesmanPendingsaleorder" runat="server" Text="Salesman"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSalesmanpendingsalesorderCode"
                                TabIndex="6" OnTextChanged="txtSalesmanpendingsalesorderCode_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSalesmanpendingsalesorder" runat="server"
                                OnClick="imgbtnSalesmanpendingsalesorder_Click" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfsalesmanpendingsalesorder" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesmanpendingsalesorder" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPayterm" runat="server" Text="Pay term"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtPaytermsalesorderCode"
                                TabIndex="7" OnTextChanged="txtPaytermsalesorderCode_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnPaytermsalesorder" runat="server" OnClick="imgbtnPaytermsalesorder_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfPaytermsalesorder" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPaytermsalesorder" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOrdertype" runat="server" Text="Order type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionOrderType" AutoPostBack="true" runat="server"
                                OnSelectedIndexChanged="cmbSelectionOrderType_SelectedIndexChanged" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="8">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerpendingsale" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomersaleorderCode"
                                TabIndex="9" OnTextChanged="txtCustomersaleorderCode_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomersaleorder" runat="server" OnClick="imgbtnCustomersaleorder_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomersaleorder" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomersaleorder" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlPayTermTextChange" runat="server" Visible="false">
                <table class="PanelTable_1" width="100%">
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
                            <asp:Label ID="Label1" runat="server" Text="Pay  term"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPayTermCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" OnTextChanged="txtPayTermCode_TextChanged" AutoPostBack="true"
                                TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPayTerm" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPayTerm_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfPayTermID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPayTerm" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlReferenceDocumentInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblRefDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbRefDocType" AutoPostBack="true" OnSelectedIndexChanged="cmbRefDocType_SelectedIndexChanged"
                                TabIndex="11" runat="server" SkinID="SalesDistribution_Combo" DropDownWidth="148">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblReferenceDocNo" runat="server" Text="Ref. doc. no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" TabIndex="12" ID="txtRefDocNumber"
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
            <%--<asp:Panel ID="pnlOptionButton" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:RadioButton ID="optItemGroup" runat="server" Text="Item group" GroupName="OptionItem"
                            TabIndex="29" AutoPostBack="true" OnCheckedChanged="optItemGroup_CheckedChanged" />
                    </td>
                    <td>
                        <asp:RadioButton ID="optItemCategory" runat="server" Text="Item category" GroupName="OptionItem"
                            TabIndex="30" AutoPostBack="true" OnCheckedChanged="optItemCategory_CheckedChanged" />
                    </td>
                    <td>
                        <asp:RadioButton ID="optItem" runat="server" Text="Item" GroupName="OptionItem" AutoPostBack="true"
                            TabIndex="31" OnCheckedChanged="optItem_CheckedChanged" />
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
        </asp:Panel>--%>
            <asp:Panel ID="pnlOptionCustomerSalesManOUInformation" runat="server" Visible="false">
                <table class="PanelTable_1" width="100%">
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
                            <asp:RadioButton ID="optOrganizationUnit" runat="server" Text="Organization unit"
                                GroupName="OptionCSO" TabIndex="29" AutoPostBack="true" OnCheckedChanged="optOrganizationUnit_CheckedChanged" />
                        </td>
                        <td>
                            <asp:RadioButton ID="optCustomer" runat="server" Text="Customer" GroupName="OptionCSO"
                                TabIndex="30" AutoPostBack="true" OnCheckedChanged="optCustomer_CheckedChanged" />
                        </td>
                        <td>
                            <asp:RadioButton ID="optSalesMan" runat="server" Text="Salesman" GroupName="OptionCSO"
                                AutoPostBack="true" TabIndex="31" OnCheckedChanged="optSalesMan_CheckedChanged" />
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCalenderInformation" runat="server">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblCalenderFrom" runat="server" Text="From calendar period" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCalenderDetailFromCode"
                                TabIndex="5" AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtCalenderDetailFromCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCalenderDetailFrom" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCalenderDetailFrom_Click" />
                            <asp:HiddenField ID="hdfCalenderDetailFromID" runat="server" />
                            <telerik:RadDatePicker ID="dtpCalendarPeriodFromStartDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="-1" Visible="false">
                            </telerik:RadDatePicker>
                            <telerik:RadDatePicker ID="dtpCalendarPeriodFromEndDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="-1" Visible="false">
                            </telerik:RadDatePicker>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCalenderDetailFrom" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCalenderTo" runat="server" Text="To calendar period" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCalenderDetailToCode"
                                TabIndex="5" AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtCalenderDetailToCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCalenderDetailTo" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCalenderDetailTo_Click" />
                            <asp:HiddenField ID="hdfCalenderDetailToID" runat="server" />
                            <telerik:RadDatePicker ID="dtpCalendarPeriodToStartDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="-1" Visible="false">
                            </telerik:RadDatePicker>
                            <telerik:RadDatePicker ID="dtpCalendarPeriodToEndDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="-1" Visible="false">
                            </telerik:RadDatePicker>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCalenderDetailTo" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlPenaltyType" runat="server">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblPenaltyType" runat="server" Text="Penalty type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbPenaltyType" runat="server" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="6">
                                <%--OnSelectedIndexChanged="cmbPenaltyType_SelectedIndexChanged" AutoPostBack="true"--%>
                            </telerik:RadComboBox>
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
                <br />
            </asp:Panel>
            <asp:Panel ID="pnlSSC" runat="server">
                <telerik:RadGrid ID="grdSSC" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                    AllowMultiRowEdit="true" Height="200px" TabIndex="7">
                    <MasterTableView EditMode="InPlace">
                        <Columns>
                            <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdSSC_ToggleRowSelection"
                                        AutoPostBack="True" />
                                </ItemTemplate>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdSSC_ToggleSelectedState"
                                        AutoPostBack="True" />
                                </HeaderTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridNumericColumn DataField="SoftwareSubComponentID" UniqueName="SoftwareSubComponentID"
                                Visible="false" NumericType="Number" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Business process"
                                DataType="System.String" HeaderStyle-Width="200px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn HeaderStyle-Width="200px" DataField="Buisnessprocess1" HeaderText="Business process(Org. Lang.)"
                                DataType="System.String" ReadOnly="true" UniqueName="Buisnessprocess1" HeaderStyle-Font-Italic="true"
                                Visible="false" />
                        </Columns>
                    </MasterTableView>
                    <ClientSettings>
                        <Scrolling SaveScrollPosition="true" />
                    </ClientSettings>
                </telerik:RadGrid>
                <%--<table class="PanelTable_1">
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
                        <td >
                            
                        </td>
                    </tr>
                </table>--%>
            </asp:Panel>
            <asp:Panel ID="pnlBr2" runat="server" Visible="false">
                <br />
            </asp:Panel>
            <asp:Panel ID="pnlCompanyReferenceDocument" runat="server" Visible="false">
                <table class="PanelTable_1" border="0">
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblLoginCompanyCode" runat="server" Text="Company"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtLoginCompanyCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoPostBack="true" TabIndex="2" OnTextChanged="txtLoginCompanyCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnLoginCompanyCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnLoginCompany_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtLoginCompany" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfLoginCompanyID" runat="server" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblRefDocCurrency" runat="server" Text="Currency"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbReferenceDocumentTypeCurrency" runat="server" SkinID="SalesDistribution_Combo"
                                HighlightTemplatedItems="true" DropDownWidth="200px" TabIndex="3" AutoPostBack="true">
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
                            <telerik:RadComboBox ID="cmbReferenceDocumentType" AutoPostBack="true" TabIndex="4"
                                runat="server" SkinID="SalesDistribution_Combo" DropDownWidth="148">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblSalesPersonCode" runat="server" Text="Salesman"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSalesPersonCode" TabIndex="5"
                                AutoPostBack="true" OnTextChanged="txtSalesPersonCode_TextChanged" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSalesPersonCode" OnClick="imgbtnSalesPerson_Click"
                                runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfSalesPersonCodeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesPerson" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCustomerInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblCustomerGroup" runat="server" Text="Customer group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerGroupCode"
                                TabIndex="6" OnTextChanged="txtCustomerGroupCode_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerGroup" runat="server" OnClick="imgbtnCustomerGroup_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerGroup" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerCategory" runat="server" Text="Customer category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerCategoryCode"
                                TabIndex="7" OnTextChanged="txtCustomerCategoryCode_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerCategory" runat="server" OnClick="imgbtnCustomerCategory_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerCategoryID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerCategory" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSelectionTypeCustomer" runat="server" Text="Selection type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeCustomer" AutoPostBack="true" runat="server"
                                OnSelectedIndexChanged="cmbSelectionTypeCustomer_SelectedIndexChanged" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="8">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerCode" TabIndex="9"
                                OnTextChanged="txtCustomerCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomer" runat="server" OnClick="imgbtnCustomer_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCustomerInformation_Grid" runat="server" Visible="false">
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
                            <telerik:RadGrid ID="grdCustomerInformation" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdCustomerInformation_PreRender" AllowMultiRowEdit="true" Height="300px"
                                TabIndex="10" AllowCustomPaging="true" AllowPaging="true" PageSize="10" OnPageIndexChanged="grdCustomerInformation_PageIndexChanged"
                                OnNeedDataSource="grdCustomerInformation_NeedDataSource" ClientSettings-Scrolling-EnableVirtualScrollPaging="true">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" Checked='<%# Eval("select")%>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Customer Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Customer"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Customer (Org. Lang)"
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
                            <asp:Button ID="btnGetDetailCustomer" runat="server" Text="Get Detail" CssClass="Button"
                                OnClick="btnGetDetailCustomer_Click" ValidationGroup="GetValidation" CommandName="GetDetail"
                                TabIndex="11" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlBr3" runat="server" Visible="false">
                <br />
            </asp:Panel>
            <asp:Panel ID="pnlItemGroupInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSelectionTypeItemGroupIGWise" runat="server" Text="Selection type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeItemGroupIGWise" runat="server" AutoPostBack="true"
                                SkinID="SalesDistribution_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeItemGroupIGWise_SelectedIndexChanged"
                                TabIndex="9">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemGroupIGWise" runat="server" Text="Item group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemGroupCodeIGWise"
                                TabIndex="10" OnTextChanged="txtItemGroupCodeIGWise_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroupIGWise" runat="server" OnClick="imgbtnItemGroupIGWise_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfItemGroupIDIGWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemGroupIGWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdItemGroupInformationIGWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdItemGroupInformationIGWise_PreRender" AllowMultiRowEdit="true"
                                Height="300px" TabIndex="11">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdItemGroupInformationIGWise_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdItemGroupInformationIGWise_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ItemGroupID" UniqueName="ItemGroupID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Item Group Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Item Group"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Item Group (Org. Lang.)"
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
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailItemGroupIGWise" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" OnClick="btnGetDetailItemGroupIGWise_Click" CommandName="GetDetail"
                                TabIndex="12" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlItemCategoryInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSelectionTypeItemCategoryICWise" runat="server" Text="Selection type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeItemCategoryICWise" runat="server" AutoPostBack="true"
                                SkinID="SalesDistribution_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeItemCategoryICWise_SelectedIndexChanged"
                                TabIndex="13">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemCategoryICWise" runat="server" Text="Item category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemCategoryCodeICWise"
                                TabIndex="14" AutoPostBack="true" OnTextChanged="txtItemCategoryCodeICWise_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategoryICWise" runat="server" OnClick="imgbtnItemCategoryICWise_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfItemCategoryIDICWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemCategoryICWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdItemCategoryInformationICWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdItemCategoryInformationICWise_PreRender" AllowMultiRowEdit="true"
                                Height="300px" TabIndex="15">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdItemCategoryInformationICWise_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdItemCategoryInformationICWise_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ItemCategoryID" UniqueName="ItemCategoryID"
                                            Visible="false" NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Item Category Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Item Category"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Item Category (Org. Lang.)"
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
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailItemCategoryICWise" runat="server" Text="Get Detail"
                                CssClass="Button" ValidationGroup="GetValidation" OnClick="btnGetDetailItemCategoryICWise_Click"
                                CommandName="GetDetail" TabIndex="16" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCompanyItemPriceList" runat="server" Visible="false">
                <table class="PanelTable_1" width="100%">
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
                            <asp:Label ID="lblCompany" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCompanyCode" TabIndex="15"
                                AutoPostBack="true" OnTextChanged="txtCompanyCode_TextChanged" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCompany" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCompany_Click" />
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompany" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlItemCommission" runat="server" Visible="false">
                <table class="PanelTable_1" width="100%">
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
                            <asp:Label ID="lblICSalesOrganization" runat="server" Text="Sales organization" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtICSalesOrganizationCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" OnTextChanged="txtICSalesOrganizationCode_TextChanged"
                                AutoPostBack="true" TabIndex="16">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnICSalesOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnICSalesOrganization_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfICSalesOrganizationID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtICSalesOrganization" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblICDistributionChannel" runat="server" Text="Distribution channel"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtICDistributionChannelCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" OnTextChanged="txtICDistributionChannelCode_TextChanged"
                                AutoPostBack="true" TabIndex="17">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnICDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnICDistributionChannel_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfICDistributionChannelID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtICDistributionChannel" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlItemInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemTypeCode" TabIndex="18"
                                AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemType" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemType_Click" />
                            <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemGroup" runat="server" Text="Item group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemGroupCode" TabIndex="19"
                                AutoPostBack="true" OnTextChanged="txtItemGroupCode_TextChanged" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemGroup_Click" />
                            <asp:HiddenField ID="hdfItemGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemGroup" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemCategory" runat="server" Text="Item category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemCategoryCode"
                                TabIndex="20" AutoPostBack="true" OnTextChanged="txtItemCategoryCode_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategory" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemCategory_Click" />
                            <asp:HiddenField ID="hdfItemCategoryID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemCategory" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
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
                                OnSelectedIndexChanged="cmbSelectionTypeItem_SelectedIndexChanged" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="21">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemCode" OnTextChanged="txtItemCode_TextChanged"
                                TabIndex="22" AutoCompleteType="Disabled" AutoPostBack="true" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItem" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItem_Click" />
                            <asp:HiddenField ID="hdfItemID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItem" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlItemInformationGrid" runat="server" Visible="false">
                <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                    OnPreRender="grdItemInformation_PreRender" AllowMultiRowEdit="true" Height="300px"
                    TabIndex="23" AllowCustomPaging="true" AllowPaging="true" PageSize="10" OnPageIndexChanged="grdItemInformation_PageIndexChanged"
                    OnNeedDataSource="grdItemInformation_NeedDataSource" ClientSettings-Scrolling-EnableVirtualScrollPaging="true">
                    <MasterTableView EditMode="InPlace">
                        <Columns>
                            <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                ItemStyle-HorizontalAlign="Center" HeaderText="Select">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" Checked='<%# Eval("select")%>' />
                                </ItemTemplate>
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
                <td colspan="8" align="right" style="padding-right: 3%">
                    <asp:Button ID="btnGetDetailItem" runat="server" Text="Get Detail" CssClass="Button"
                        ValidationGroup="GetValidation" OnClick="btnGetDetailItem_Click" CommandName="GetDetail"
                        TabIndex="22" />
                </td>
            </asp:Panel>
            <asp:Panel ID="pnlItemPriceListConditions" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkCost" runat="server" Text="Cost" TabIndex="24" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkCurrentStock" runat="server" Text="Current stock" TabIndex="25" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkActualStock" runat="server" Text="Actual stock" TabIndex="26" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:CheckBox ID="chkCommission" runat="server" Text="Commission %" OnCheckedChanged="chkCommission_CheckedChanged"
                                AutoPostBack="true" TabIndex="27" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSOItemPriceList" runat="server" Text="Sales org."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSOCodeItemPriceList"
                                TabIndex="28" ReadOnly="true" AutoPostBack="true" AutoCompleteType="Disabled"
                                OnTextChanged="txtSOCodeItemPriceList_textChanged" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSOItemPriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSOItemPriceList_Click" />
                            <asp:HiddenField ID="hdfSOItemPriceListID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSOItemPriceList" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDCItemPriceList" runat="server" Text="Dist. channel"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtDCCodeItemPriceList"
                                TabIndex="29" ReadOnly="true" AutoPostBack="true" AutoCompleteType="Disabled"
                                OnTextChanged="txtDCCodeItemPriceList_textChanged" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnDCItemPriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDCItemPriceList_Click" />
                            <asp:HiddenField ID="hdfDCItemPriceList" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDCItemPriceList" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:CheckBox ID="chkWholeSalePriceList" runat="server" Text="Wholesale price list"
                                AutoPostBack="true" OnCheckedChanged="chkWholeSalePriceList_CheckedChanged" TabIndex="30" />
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtWholeSalePriceListCode"
                                TabIndex="31" ReadOnly="true" AutoPostBack="true" AutoCompleteType="Disabled"
                                OnTextChanged="txtWholeSalePriceListCode_textChanged" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnWholeSalePriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnWholeSalePriceList_Clicked" />
                            <asp:HiddenField ID="hdfWholeSalePriceListID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtWholeSalePriceList" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkRetailPriceList" runat="server" Text="Retail price list" OnCheckedChanged="chkRetailSalePriceList_CheckedChanged"
                                AutoPostBack="true" TabIndex="32" />
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtRetailPriceListCode"
                                TabIndex="33" ReadOnly="true" AutoPostBack="true" AutoCompleteType="Disabled"
                                OnTextChanged="txtRetailPriceListCode_textChanged" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnRetailPriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnRetailPriceList_Clicked" />
                            <asp:HiddenField ID="hdfRetailPriceListID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtRetailPriceList" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlItemRePricing" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIncludeCostModificationInformation" runat="server" Text="Include cost modification information"
                                TabIndex="22" />
                        </td>
                        <td colspan="6">
                            <asp:CheckBox ID="chkIncludeCostModificationInformationDueToStockAdjustmentByUnits"
                                runat="server" Text="Include cost modification information due to stock adjustment by units"
                                TabIndex="23" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblIPRWholeSalePriceList" runat="server" Text="Wholesale price list"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtIRPWholeSalePriceListCode"
                                TabIndex="29" AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtIRPWholeSalePriceListCode_textChanged"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnIRPWholeSalePriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnIRPWholeSalePriceList_Clicked" />
                            <asp:HiddenField ID="hdfIRPWholeSalePriceListID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtIRPWholeSalePriceList" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblIPRRetailPriceList" runat="server" Text="Retail price list"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtIRPRetailPriceListCode"
                                TabIndex="31" AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtIRPRetailPriceListCode_textChanged"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnIRPRetailPriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnIRPRetailPriceList_Clicked" />
                            <asp:HiddenField ID="hdfIRPRetailPriceListID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtIRPRetailPriceList" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCompanyInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                    <%--<tr>
                <td>
                    <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCompanyCode" TabIndex="23"
                        AutoPostBack="true" OnTextChanged="txtCompanyCode_TextChanged" AutoCompleteType="Disabled"
                        runat="server">
                    </telerik:RadTextBox>
                    <asp:ImageButton TabIndex="-1" ID="imgbtnCompany" runat="server" ImageUrl="../Image/Component_Search.png"
                        OnClick="imgbtnCompany_click" />
                    <asp:HiddenField ID="hdfCompanyID" runat="server" />
                </td>
                <td colspan="2">
                    <telerik:RadTextBox ID="txtCompany" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                        TabIndex="-1">
                    </telerik:RadTextBox>
                </td>
            </tr>--%>
                    <tr>
                        <td>
                            <asp:Label ID="lblSelectionTypeOrganizationUnit" runat="server" Text="Selection type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeOrganizationUnit" AutoPostBack="true" runat="server"
                                OnSelectedIndexChanged="cmbSelectionTypeOrganizationUnit_SelectedIndexChanged"
                                SkinID="SalesDistribution_Combo_Max" TabIndex="24">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOrganizationUnit" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtOrganizationUnitCode"
                                TabIndex="25" OnTextChanged="txtOrganizationUnitCode_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationunit_Click" />
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdOrganizationUnitInformation" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdOrganizationUnitInformation_PreRender" AllowMultiRowEdit="true"
                                Height="300px" TabIndex="26">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="grdOrganizationUnitInformation_ToggleRowSelection" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdOrganizationUnitInformation_ToggleSelectedState" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                            Visible="false" NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Organization Unit Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Organization Unit"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="OrganizationUnit (Org. Lang)"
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
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailOrganizationUnit" runat="server" Text="Get Detail" CssClass="Button"
                                OnClick="btnGetDetailOrganizationUnit_Click" ValidationGroup="GetValidation"
                                CommandName="GetDetail" TabIndex="27" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlBr4" runat="server" Visible="false">
                <br />
            </asp:Panel>
            <asp:Panel ID="pnlSalesTerritoryInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSelectionTypeSalesTerritory" runat="server" Text="Selection type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeSalesTerritory" AutoPostBack="true" runat="server"
                                SkinID="SalesDistribution_Combo_Max" TabIndex="28" OnSelectedIndexChanged="cmbSelectionTypeSalesTerritory_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSalesTerritory" runat="server" Text="Sales territory"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSalesTerritoryCode"
                                OnTextChanged="txtSalesTerritoryCode_TextChanged" TabIndex="29" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSalesTerritory" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesTerritory_Click" />
                            <asp:HiddenField ID="hdfSalesTerritoryID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesTerritory" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdSalesTerritoryInformation" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdSalesTerritoryInformation_PreRender" AllowMultiRowEdit="true"
                                Height="300px" TabIndex="30">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="grdSalesTerritoryInformation_ToggleRowSelection" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdSalesTerritoryInformation_ToggleSelectedState" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="SalesTerritoryID" UniqueName="SalesTerritoryID"
                                            Visible="false" NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Sales Territory Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Sales Territory"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Sales Territory (Org. Lang.)"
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
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailSalesTerritory" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" CommandName="GetDetail" TabIndex="31" OnClick="btnGetDetailSalesTerritory_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCustomerWiseItemWiseInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblItemTypeCustomerWise" runat="server" Text="Item type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemTypeCodeCustomerWise"
                                TabIndex="38" AutoPostBack="true" OnTextChanged="txtItemTypeCodeCustomerWise_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemTypeCustomerWise" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemTypeCustomerWise_Click" />
                            <asp:HiddenField ID="hdfItemTypeIDCustomerWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemTypeCustomerWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerGroupItemWise" runat="server" Text="Customer group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerGroupCodeItemWise"
                                TabIndex="32" OnTextChanged="txtCustomerGroupCodeItemWise_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerGroupItemWise" runat="server" OnClick="imgbtnCustomerGroupItemWise_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerGroupIDItemWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerGroupItemWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemGroupCustomerWise" runat="server" Text="Item group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemGroupCodeCustomerWise"
                                TabIndex="39" AutoPostBack="true" OnTextChanged="txtItemGroupCodeCustomerWise_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroupCustomerWise" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemGroupCustomerWise_Click" />
                            <asp:HiddenField ID="hdfItemGroupIDCustomerWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemGroupCustomerWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerCategoryItemWise" runat="server" Text="Customer category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerCategoryCodeItemWise"
                                TabIndex="33" OnTextChanged="txtCustomerCategoryCodeItemWise_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerCategoryItemWise" runat="server"
                                OnClick="imgbtnCustomerCategoryItemWise_Click" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerCategoryIDItemWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerCategoryItemWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemCategoryCustomerWise" runat="server" Text="Item category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemCategoryCodeCustomerWise"
                                TabIndex="40" AutoPostBack="true" OnTextChanged="txtItemCategoryCodeCustomerWise_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategoryCustomerWise" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnItemCategoryCustomerWise_Click" />
                            <asp:HiddenField ID="hdfItemCategoryIDCustomerWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemCategoryCustomerWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSelectionTypeCustomerItemWise" runat="server" Text="Selection type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeCustomerItemWise" AutoPostBack="true" runat="server"
                                OnSelectedIndexChanged="cmbSelectionTypeCustomerItemWise_SelectedIndexChanged"
                                SkinID="SalesDistribution_Combo_Max" TabIndex="34">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSelectionTypeItemCustomerWise" runat="server" Text="Selection type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeItemCustomerWise" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbSelectionTypeItemCustomerWise_SelectedIndexChanged"
                                SkinID="SalesDistribution_Combo_Max" TabIndex="41">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerItemWise" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerCodeItemWise"
                                TabIndex="35" OnTextChanged="txtCustomerCodeItemWise_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerItemWise" runat="server" OnClick="imgbtnCustomerItemWise_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerIDItemWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerItemWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemCustomerWise" runat="server" Text="Item"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemCodeCustomerWise"
                                OnTextChanged="txtItemCodeCustomerWise_TextChanged" TabIndex="42" AutoCompleteType="Disabled"
                                AutoPostBack="true" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemCustomerWise" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemCustomerWise_Click" />
                            <asp:HiddenField ID="hdfItemIDCustomerWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemCustomerWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdCustomerInformationItemWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdCustomerInformationItemWise_PreRender" AllowMultiRowEdit="true"
                                Height="300px" TabIndex="36" AllowCustomPaging="true" AllowPaging="true" PageSize="10"
                                OnPageIndexChanged="grdCustomerInformationItemWise_PageIndexChanged" OnNeedDataSource="grdCustomerInformationItemWise_NeedDataSource"
                                ClientSettings-Scrolling-EnableVirtualScrollPaging="true">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" Checked='<%# Eval("select")%>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Customer Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Customer"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Customer (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdItemInformationCustomerWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdItemInformationCustomerWise_PreRender" AllowMultiRowEdit="true"
                                Height="300px" TabIndex="43" AllowCustomPaging="true" AllowPaging="true" PageSize="10"
                                OnPageIndexChanged="grdItemInformationCustomerWise_PageIndexChanged" OnNeedDataSource="grdItemInformationCustomerWise_NeedDataSource"
                                ClientSettings-Scrolling-EnableVirtualScrollPaging="true">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" Checked='<%# Eval("select")%>' />
                                            </ItemTemplate>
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
                        <td colspan="4" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailCustomerItemWise" runat="server" Text="Get Detail" CssClass="Button"
                                OnClick="btnGetDetailCustomerItemWise_Click" ValidationGroup="GetValidation"
                                CommandName="GetDetail" TabIndex="37" />
                        </td>
                        <td colspan="4" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailItemCustomerWise" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" OnClick="btnGetDetailItemCustomerWise_Click"
                                CommandName="GetDetail" TabIndex="44" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCustomerWiseSalesManWiseInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblCustomerGroupSalesManWise" runat="server" Text="Customer group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerGroupCodeSalesManWise"
                                TabIndex="32" OnTextChanged="txtCustomerGroupCodeSalesManWise_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerGroupSalesManWise" runat="server"
                                OnClick="imgbtnCustomerGroupSalesManWise_Click" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerGroupIDSalesManWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerGroupSalesManWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerCategorySalesManWise" runat="server" Text="Customer category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerCategoryCodeSalesManWise"
                                TabIndex="33" OnTextChanged="txtCustomerCategoryCodeSalesManWise_TextChanged"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerCategorySalesManWise" runat="server"
                                OnClick="imgbtnCustomerCategorySalesManWise_Click" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerCategoryIDSalesManWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerCategorySalesManWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSelectionTypeCustomerSalesManWise" runat="server" Text="Selection type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeCustomerSalesManWise" AutoPostBack="true"
                                runat="server" OnSelectedIndexChanged="cmbSelectionTypeCustomerSalesManWise_SelectedIndexChanged"
                                SkinID="SalesDistribution_Combo_Max" TabIndex="34">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSelectionTypeSalesManCustomerWise" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeSalesManCustomerWise" AutoPostBack="true"
                                runat="server" OnSelectedIndexChanged="cmbSelectionTypeSalesManCustomerWise_SelectedIndexChanged"
                                SkinID="SalesDistribution_Combo_Max" TabIndex="12">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerSalesManWise" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtCustomerCodeSalesManWise"
                                TabIndex="35" OnTextChanged="txtCustomerCodeSalesManWise_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCustomerSalesManWise" runat="server" OnClick="imgbtnCustomerSalesManWise_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCustomerIDSalesManWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerSalesManWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSalesManCustomerWise" runat="server" Text="Salesman"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSalesManCodeCustomerWise"
                                TabIndex="13" OnTextChanged="txtSalesManCodeCustomerWise_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSalesManCustomerWise" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesManCustomerWise_Click" />
                            <asp:HiddenField ID="hdfSalesManIDCustomerWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesManCustomerWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdCustomerInformationSalesManWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdCustomerInformationSalesManWise_PreRender" AllowMultiRowEdit="true"
                                Height="300px" TabIndex="36" AllowCustomPaging="true" AllowPaging="true" PageSize="10"
                                OnPageIndexChanged="grdCustomerInformationSalesManWise_PageIndexChanged" OnNeedDataSource="grdCustomerInformationSalesManWise_NeedDataSource"
                                ClientSettings-Scrolling-EnableVirtualScrollPaging="true">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" Checked='<%# Eval("select")%>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Customer Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Customer"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Customer (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdSalesManInformationCustomerWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                AllowMultiRowEdit="true" Height="300px" TabIndex="14">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="grdSalesManInformationCustomerWise_ToggleRowSelection" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdSalesManInformationCustomerWise_ToggleSelectedState" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Salesman Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Salesman"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Salesman (Org. Lang)"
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
                            <asp:Button ID="btnGetDetailCustomerSalesManWise" runat="server" Text="Get Detail"
                                CssClass="Button" OnClick="btnGetDetailCustomerSalesManWise_Click" ValidationGroup="GetValidation"
                                CommandName="GetDetail" TabIndex="37" />
                        </td>
                        <td colspan="4" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailSalesManCustomerWise" runat="server" Text="Get Detail"
                                CssClass="Button" ValidationGroup="GetValidation" OnClick="btnGetDetailSalesManCustomerWise_Click"
                                CommandName="GetDetail" TabIndex="44" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlItemWiseOUWiseInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemTypeCodeItemWise"
                                TabIndex="10" AutoPostBack="true" OnTextChanged="txtItemTypeCodeItemWise_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemTypeItemWise" runat="server" OnClick="imgbtnItemTypeItemWise_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfItemTypeIDItemWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemTypeItemWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemGroupItemWise" runat="server" Text="Item group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemGroupCodeItemWise"
                                TabIndex="11" AutoPostBack="true" OnTextChanged="txtItemGroupCodeItemWise_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroupItemWise" runat="server" OnClick="imgbtnItemGroupItemWise_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfItemGroupIDItemWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemGroupItemWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemCategoryItemWise" runat="server" Text="Item category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemCategoryCodeItemWise"
                                TabIndex="12" AutoPostBack="true" OnTextChanged="txtItemCategoryCodeItemWise_TextChanged"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategoryItemWise" runat="server" OnClick="imgbtnItemCategoryItemWise_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfItemCategoryIDItemWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemCategoryItemWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSelectionTypeItemWise" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeItemWise" runat="server" AutoPostBack="true"
                                SkinID="SalesDistribution_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeItemWise_SelectedIndexChanged"
                                TabIndex="13">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSelectionTypeOUWise" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeOUWise" runat="server" AutoPostBack="true"
                                SkinID="SalesDistribution_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeOUWise_SelectedIndexChanged"
                                TabIndex="14">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemItemWise" runat="server" Text="Item"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtItemCodeItemWise"
                                TabIndex="15" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemCodeItemWise_TextChanged"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemItemWise" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItem1_Click" />
                            <asp:HiddenField ID="hdfItemIDItemWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemItemWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOrganizationUnitCodeOUWise" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrganizationUnitCodeOUWise" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCodeOUWise_TextChanged"
                                AutoPostBack="true" TabIndex="16">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnitOUWise" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnitOUWise_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfOrganizationUnitIDOUWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnitOUWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdItemInformationItemWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdItemInformationItemWise_PreRender" AllowMultiRowEdit="true" Height="300px"
                                TabIndex="17" AllowCustomPaging="true" AllowPaging="true" PageSize="10" OnPageIndexChanged="grdItemInformationItemWise_PageIndexChanged"
                                OnNeedDataSource="grdItemInformationItemWise_NeedDataSource" ClientSettings-Scrolling-EnableVirtualScrollPaging="true">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" Checked='<%# Eval("select")%>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Item Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Item"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Item (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true"
                                            Visible="false" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdOrganizationUnitInformationOUWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                OnPreRender="grdOrganizationUnitInformationOUWisepending_PreRender" AllowMultiRowEdit="true"
                                Height="300px" TabIndex="18">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdOrganizationUnitInformationOUWisepending_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdOrganizationUnitInformationOUWisepending_ToggleSelectedState"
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
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true"
                                            Visible="false" />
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
                            <asp:Button ID="btnGetDetailItemItemWise" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" OnClick="btnGetDetailItemItemWise_Click" CommandName="GetDetail"
                                TabIndex="19" />
                        </td>
                        <td colspan="4" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailOrganizationUnitOUWise" runat="server" Text="Get Detail"
                                CssClass="Button" ValidationGroup="GetValidation" OnClick="btnGetDetailOrganizationUnitOUWise_Click"
                                CommandName="GetDetail" TabIndex="20" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlGroupby" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <telerik:RadComboBox ID="cmbgroupby" runat="server" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="46" AutoPostBack="true">
                                <%--OnSelectedIndexChanged="cmbgroupby_SelectedIndexChanged" --%>
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCriticality" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblCriticality" runat="server" Text="Criticality"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbCriticality" runat="server" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="46" AutoPostBack="true">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlPenaltyAmount" runat="server" Visible="false">
                <table class="PanelTable_1" width="100%">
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
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblPenaltyAmountFrom" runat="server" Text="Penalty amount from"></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadTextBox Width="95%" ID="txtPenaltyAmountFrom" TabIndex="40" AutoPostBack="false"
                                AutoCompleteType="Disabled" runat="server" SkinID="SalesDistribution_Text_Mid">
                            </telerik:RadTextBox>--%>
                            <telerik:RadTextBox ID="txtPenaltyAmountFrom" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
                                TabIndex="40" AutoPostBack="true" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPaymentAmountTo" runat="server" Text="Penalty amount to"></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadTextBox Width="95%" ID="txtPenaltyAmountTo" TabIndex="41" AutoPostBack="false"
                                AutoCompleteType="Disabled" runat="server" SkinID="SalesDistribution_Text_Mid">
                            </telerik:RadTextBox>--%>
                            <telerik:RadTextBox ID="txtPenaltyAmountTo" runat="server" SkinID="SalesDistribution_Text_Mid_AllowPositiveAndDecimal_4"
                                TabIndex="41" AutoPostBack="true" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDuration" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                                TabIndex="42" />
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox SkinID="SalesDistribution_Combo_Max" ID="cmbDuration" runat="server"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged"
                                TabIndex="43">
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
                                TabIndex="44" />
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker ID="txtStartingDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="45">
                            </telerik:RadDatePicker>
                        </td>--%>
                        <td class="calendar">
                            <asp:TextBox ID="txtStartingDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="45" />
                            <asp:Calendar ID="calStartingDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calStartingDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceStartingDate" runat="server" TargetControlID="txtStartingDate"
                                PopupControlID="calStartingDate" BehaviorID="StartingDate" />
                        </td>
                        <td align="center">
                            <asp:Label ID="lblAND" runat="server" Text="And"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker ID="txtEndingDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="46">
                            </telerik:RadDatePicker>
                        </td>--%>
                        <td class="calendar">
                            <asp:TextBox ID="txtEndingDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="46" />
                            <asp:Calendar ID="calEndingDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calEndingDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEndingDate" runat="server" TargetControlID="txtEndingDate"
                                PopupControlID="calEndingDate" BehaviorID="EndingDate" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlAsOnDate" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblAsOnDate" runat="server" Text="As on date"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker ID="txtAsOnDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="47">
                            </telerik:RadDatePicker>
                        </td>--%>
                        <td class="calendar">
                            <asp:TextBox ID="txtAsOnDate" runat="server" ValidationGroup="SavingValidation" AutoPostBack="true"
                                OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="47" />
                            <asp:Calendar ID="calAsOnDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calAsOnDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceAsOnDate" runat="server" TargetControlID="txtAsOnDate"
                                PopupControlID="calAsOnDate" BehaviorID="AsOnDate" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCompareWith" runat="server">
                <table class="PanelTable_1">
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
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblCompareWith" runat="server" Text="Compare with">
                            </asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbCompareWith" runat="server" SkinID="SalesDistribution_Combo_Max"
                                TabIndex="48">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <%--<asp:CheckBox ID="chkCompareWith" runat="server" Text="Compare with" TabIndex="50"
                            AutoPostBack="true" OnCheckedChanged="chkCompareWith_CheckedChanged" />--%>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:RadioButton ID="optCWDuration" runat="server" AutoPostBack="true" GroupName="CWCallFromTo"
                                OnCheckedChanged="optCWOption_CheckedChanged" Text="Duration" TextAlign="Right"
                                TabIndex="49" />
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox SkinID="SalesDistribution_Combo_Max" ID="cmbCWDuration" runat="server"
                                AutoPostBack="true" TabIndex="50" OnSelectedIndexChanged="cmbCWDuration_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:RadioButton ID="optCWCustomRange" runat="server" AutoPostBack="true" GroupName="CWCallFromTo"
                                Text="Custom range" TextAlign="Right" TabIndex="51" OnCheckedChanged="optCWOption_CheckedChanged" />
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker ID="txtCWFromDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="52">
                            </telerik:RadDatePicker>
                        </td>--%>
                        <td class="calendar">
                            <asp:TextBox ID="txtCWFromDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="52" />
                            <asp:Calendar ID="calCWFromDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calCWFromDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceCWFromDate" runat="server" TargetControlID="txtCWFromDate"
                                PopupControlID="calCWFromDate" BehaviorID="CWFromDate" />
                        </td>
                        <td align="center">
                            <asp:Label ID="lblCWAnd" runat="server" Text="And"></asp:Label>
                        </td>
                        <%--<td>--%>
                        <%--<telerik:RadDatePicker ID="txtCWToDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="53">
                            </telerik:RadDatePicker>--%>
                        <%-- <asp:CompareValidator ID="cvCWFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpToDate"
                                ControlToCompare="dtpFromDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Operator="GreaterThan"></asp:CompareValidator>--%>
                        <%--</td>--%>
                        <td class="calendar">
                            <asp:TextBox ID="txtCWToDate" runat="server" ValidationGroup="SavingValidation" AutoPostBack="true"
                                OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="53" />
                            <asp:Calendar ID="calCWToDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calCWToDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceCWToDate" runat="server" TargetControlID="txtCWToDate"
                                PopupControlID="calCWToDate" BehaviorID="CWToDate" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlSalesManInformation" runat="server">
                <table class="PanelTable_1" width="100%">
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
                            <asp:Label ID="lblSalesMan" runat="server" Text="Salesman"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSalesManCode" TabIndex="54"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtSalesManCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSalesMan" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesMan_Click" />
                            <asp:HiddenField ID="hdfSalesManID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesMan" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlSalesManInformationSMWise" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSelectionTypeSalesManSMWise" runat="server" Text="Selection type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeSalesManSMWise" AutoPostBack="true" runat="server"
                                OnSelectedIndexChanged="cmbSelectionTypeSalesManSMWise_SelectedIndexChanged"
                                SkinID="SalesDistribution_Combo_Max" TabIndex="55">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSalesManSMWise" runat="server" Text="Salesman"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtSalesManCodeSMWise"
                                TabIndex="56" OnTextChanged="txtSalesManCodeSMWise_TextChanged" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSalesManSMWise" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesManSMWise_Click" />
                            <asp:HiddenField ID="hdfSalesManIDSMWise" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesManSMWise" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdSalesManInformationSMWise" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow"
                                AllowMultiRowEdit="true" Height="300px" TabIndex="57">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="grdSalesManInformationSMWise_ToggleRowSelection" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdSalesManInformationSMWise_ToggleSelectedState" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Salesman Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Salesman"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Salesman (Org. Lang)"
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
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailSalesManSMWise" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" OnClick="btnGetDetailSalesManSMWise_Click" CommandName="GetDetail"
                                TabIndex="58" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIncludeZeroSale" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIncludeZeroSale" runat="server" Text="Include zero sale" TabIndex="60" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="PnlCustomer_advance_information" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="Chkcustomer_advance_information" runat="server" Text="Include Customer advance information"
                                TabIndex="61" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIncludeZeroInformation" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                                TabIndex="62" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIndividualPages" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIndividualPages" runat="server" Text="Individual pages" TabIndex="63" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlSaleValueIsInclusiveOfOverHead" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkSaleValueIsInclusiveOfOverHead" runat="server" Text="Sale value is inclusive of overhead"
                                TabIndex="64" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIncludeBalanceUnderMainArea" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIncludeBalanceUnderMainArea" runat="server" Text="Include balance under main area"
                                TabIndex="64" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlConsiderSaleInvoiceForSummary" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkConsiderSaleInvoiceForSummary" runat="server" Text="Consider sale invoice for summary"
                                TabIndex="65" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIncludeInbuiltUnits" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIncludeInbuiltUnits" runat="server" Text="Include unbilled units"
                                TabIndex="66" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDisplaySummary" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkDisplaySummary" runat="server" Text="Display summary" TabIndex="67" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIncludeDirectCommission" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIncludeDirectCommission" runat="server" Text="Include direct commission"
                                TabIndex="68" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIncludeCommissionAsSeniorEmployee" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIncludeCommissionAsSeniorEmployee" runat="server" Text="Include commission as senior employee"
                                TabIndex="69" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCombineReferenceDocumentWithSalesInvoice" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkCombineReferenceDocumentWithSalesInvoice" runat="server" Text="Combine reference document with sales invoice"
                                TabIndex="68" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        OnClick="btnPrint_Click" Width="45px" ValidationGroup="SavingValidation" CommandName="Print"
                        TabIndex="70" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="71" />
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
        <asp:RequiredFieldValidator ID="rqfvReport" runat="server" ControlToValidate="cmbReport"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReportType" runat="server" ControlToValidate="cmbReportType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomer" runat="server" ControlToValidate="txtCustomerCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvFromCalendarPeriod" runat="server" ControlToValidate="txtCalenderDetailFromCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvToCalendarPeriod" runat="server" ControlToValidate="txtCalenderDetailToCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSalesMan" runat="server" ControlToValidate="txtSalesManCodeSMWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCompany" runat="server" ControlToValidate="txtCompanyCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvItem" runat="server" ControlToValidate="txtItemCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvItem1" runat="server" ControlToValidate="txtItemCodeItemWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvItemCategoryICWise" runat="server" ControlToValidate="txtItemCategoryCodeICWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvItemGroupIGWise" runat="server" ControlToValidate="txtItemGroupCodeIGWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOrganizationunit" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOrganizationunitOUWISe" runat="server" ControlToValidate="txtOrganizationUnitCodeOUWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <%--<asp:RequiredFieldValidator ID="rqfvCriticality" runat="server" ControlToValidate="cmbCriticality"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        <asp:RequiredFieldValidator ID="rqfvSalesOrganization" runat="server" ControlToValidate="txtSOCodeItemPriceList"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDistributionChannel" runat="server" ControlToValidate="txtDCCodeItemPriceList"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvICSalesOrganization" runat="server" ControlToValidate="txtICSalesOrganizationCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvICDistributionChannel" runat="server" ControlToValidate="txtICDistributionChannelCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvWholeSalePriceList" runat="server" ControlToValidate="txtWholeSalePriceListCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvRetailPriceList" runat="server" ControlToValidate="txtRetailPriceListCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvParentSaleTerritory" runat="server" ControlToValidate="txtParentSaleTerritoryCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSalesTerritory" runat="server" ControlToValidate="txtSalesTerritoryCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvItemCustomerWise" runat="server" ControlToValidate="txtItemCodeCustomerWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerItemWise" runat="server" ControlToValidate="txtCustomerCodeItemWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerSalesManWise" runat="server" ControlToValidate="txtCustomerCodeSalesManWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSalesManCustomerWise" runat="server" ControlToValidate="txtSalesManCodeCustomerWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvGroupby" runat="server" ControlToValidate="cmbgroupby"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCompareWith" runat="server" ControlToValidate="cmbCompareWith"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <%-- <asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="txtEndingDate"
            ControlToCompare="txtStartingDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Operator="GreaterThanEqual"></asp:CompareValidator>--%>
        <%--<asp:CompareValidator ID="cvFromToDate2" runat="server" ErrorMessage="" ControlToValidate="txtCWToDate"
            ControlToCompare="txtCWFromDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Operator="GreaterThanEqual"></asp:CompareValidator>--%>
    </asp:Panel>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
