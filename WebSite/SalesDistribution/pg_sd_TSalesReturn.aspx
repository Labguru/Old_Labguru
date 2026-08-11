<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_TSalesReturn.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_TSalesReturn" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>


    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTSalesReturn" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDeleteAll">
                    <UpdatedControls>
                        <%--<telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnUndeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeleteAll" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="dtpSaleReturnDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRecord_Top" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRecord" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnUndeleteAll">
                    <UpdatedControls>
                        <%--<telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnUndeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSaleReturnNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbAddress">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCreditNoteNumSystem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCreditNoteNumSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCreditNoteNumSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo1" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDistributionChannelCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDistributionChannel">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInvoice_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoice_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInvoice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoice_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoice" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="txtCustomerBranchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerBranch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="imgbtnSaleReturnNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSaleReturnNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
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
                <%--<telerik:AjaxSetting AjaxControlID="imgbtnReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                       <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtRefDocNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomerType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="grdItemInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnDeleteAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnUnDeleteAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="txtSaleTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCostAsBenchMark" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPriceListAsBenchMark" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfParentPriceListID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSaleTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnSaleTypeCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCostAsBenchMark" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPriceListAsBenchMark" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfParentPriceListID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%><telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%>
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%>
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%>
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%>
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%>
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                        --%>
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="txtOtherGroupTCDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOtherGroupTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOtherGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGeneratePenalty">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSalesSalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSalesSalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalesSalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSalesSalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSalesSalesPerson">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSalesSalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalesSalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSalesSalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSalesPerson">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbRefDocType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbRefDocType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSalesSalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalesSalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSalesSalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefDocDate" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbRoundingOffTo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbPenaltyType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="CmbReplacementMode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPenaltySalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPenaltySalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SALES RETURN" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
                        <%--<telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true"
                        TabIndex="-1">
                        <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                            AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                    </telerik:RadNumericTextBox>--%>
                        <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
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
                        <telerik:RadComboBox SkinID="Finance_Combo_Without_Width" EnableEmbeddedSkins="false"
                            ID="cmbInvoice_Top" TabIndex="-1" runat="server" OnSelectedIndexChanged="cmbInvoice_Top_SelectedIndexChanged"
                            AutoPostBack="true">
                            <%--OnSelectedIndexChanged="cmbInvoice_SelectedIndexChanged" AutoPostBack="true"--%>
                        </telerik:RadComboBox>
                        <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnPrint_Click" CommandName="Print"
                            TabIndex="-1" />
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="-1" />
                        <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="-1" />
                        <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="-1" />
                        <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                            TabIndex="-1" Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="-1" />
                        <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            ValidationGroup="SavingValidation" Width="87px" CommandName="SaveAndAuthorize"
                            Visible="false" TabIndex="-1" />
                        <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="-1" OnClick="btnLanguage_Click" />
                        <asp:HiddenField ID="dtpOperationalDate_Top"  runat="server" /> 
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlHeader" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" SkinID="RequiredField" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrganizationUnitCode" AutoCompleteType="Disabled" runat="server"
                                    OnTextChanged="txtOrganizationUnitCode_TextChanged" AutoPostBack="true" SkinID="Finance_Text_Mid"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnOrganizationUnitCode_click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnitDescription" AutoCompleteType="Disabled"
                                    runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblNumberingSystemType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Combo"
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
                                <telerik:RadTextBox SkinID="Finance_Text_ReadOnly" ID="txtNumberingSystem" runat="server"
                                    TabIndex="-1">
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
                                <telerik:RadTextBox ID="txtSaleOrganizationCode" SkinID="Finance_Text_Mid" TabIndex="3"
                                    runat="server" AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtSaleOrganization_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSaleOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnSaleOrganization_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSaleOrganization" runat="server" SkinID="Finance_Text_ReadOnly">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSaleOrganizationID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblDistributionChannel" runat="server" Text="Dist. channel" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtDistributionChannelCode" AutoCompleteType="Disabled"
                                    runat="server" AutoPostBack="true" OnTextChanged="txtDistributionChannel_TextChanged"
                                    TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnDistributionChannel_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDistributionChannel" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDistributionChannel" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSaleReturnNumber" runat="server" Text="Sale return no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtSaleReturnNumber" AutoCompleteType="Disabled"
                                    runat="server" TabIndex="5">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSaleReturnNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSaleReturnNumber_Click" />
                            </td>
                            <td>
                                <asp:Label ID="lblSaleReturnDate" runat="server" Text="Sale return date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                            <asp:TextBox ID="txtSaleReturnDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="6" />
                            <asp:Calendar ID="calSaleReturnDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calSaleReturnDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceSaleReturnDate" runat="server" TargetControlID="txtSaleReturnDate"
                                PopupControlID="calSaleReturnDate" BehaviorID="SaleReturnDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpSaleReturnDate" runat="server" SkinID="Finance_DTP" TabIndex="6"
                                    OnSelectedDateChanged="dtpSaleReturnDate_SelectedDateChanged" AutoPostBack="true">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblStatusSet" runat="server"></asp:Label>
                            </td>
                             <td style="display:none;">
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo" Visible="false"
                                    TabIndex="7" >
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Reference entry no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtReferenceEntryNumber" TabIndex="8"
                                    AutoCompleteType="Disabled" runat="server">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--  <td class="calendar">
                            <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="9" />
                            <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_DTP" TabIndex="9">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox SkinID="Finance_Text_Remark_SingleLine" ID="txtRemarks" Width="90%"
                                    runat="server" TabIndex="10" AutoCompleteType="Disabled">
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
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Reference Document Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlReferenceDocument" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblRefDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbRefDocType" runat="server" SkinID="Finance_Combo" AutoPostBack="True"
                                    DropDownWidth="130px" OnSelectedIndexChanged="cmbRefDocType_OnSelectedIndexChanged"
                                    TabIndex="11">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocNo" runat="server" Text="Ref. doc. no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefDocNumber" SkinID="Finance_Text_Mid" runat="server"
                                    OnTextChanged="txtRefDocNumber_TextChanged" AutoCompleteType="Disabled" AutoPostBack="True"
                                    TabIndex="12">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRefDocNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgRefDocNo_Click" />
                                <asp:HiddenField ID="hdfRefDocID" runat="server" />
                                <asp:HiddenField ID="hdfRefDocReferenceID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocDate" runat="server" Text="Ref. doc. date"></asp:Label>
                            </td>
                            <%--<td>
                                <asp:TextBox ID="txtRefDocDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                    ReadOnly="false" TabIndex="-1" />
                            </td>--%>
                             <td>
                                <telerik:RadDatePicker ID="dtpRefDocDate" Enabled="false" runat="server" SkinID="Finance_DTP" TabIndex="-1" >
                                </telerik:RadDatePicker>
                            </td>
                            <td colspan="2" style="padding-right: 3%;" align="right">
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="Button"
                                    OnClick="btnGetDetail_Click" ValidationGroup="GetValidation" CommandName="GetDetail"
                                    TabIndex="13" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSalesInformation" runat="server" Text="Sales Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlSalesInformation" runat="server">
                    <table class="PanelTable">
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
                            <td style="display: none">
                                <asp:Label ID="lblSaleType" runat="server" Text="Sale type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td style="display: none">
                                <telerik:RadTextBox ID="txtSaleTypeCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtSaleTypeCode_TextChanged" TabIndex="14">
                                </telerik:RadTextBox>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnSaleTypeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSaleTypeCode_Click" />
                            </td>
                            <td colspan="2" style="display: none">
                                <telerik:RadTextBox ID="txtSaleTypeDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSaleTypeID" runat="server" />
                                <asp:HiddenField ID="hdfCostAsBenchMark" runat="server" />
                                <asp:HiddenField ID="hdfPriceListAsBenchMark" runat="server" />
                                <asp:HiddenField ID="hdfParentPricelistID" runat="server" />
                                <asp:HiddenField ID="hdfPriceListID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblSalesSalesPersonID" runat="server" Text="Sale sales person" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSalesSalesPersonCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtSalesSalesPersonCode_TextChanged" TabIndex="15">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSalesSalesPerson" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSalesSalesPerson_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSalesSalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSalesSalesPersonID" runat="server" />
                            </td>

                            <td>
                                <asp:Label ID="lblSalesPerson" runat="server" Text="Sale return sales person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSalesPersonCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtSalesPersonCode_TextChanged" TabIndex="15">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSalesPerson" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSalesPerson_Click" TabIndex="-1" />
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSalesPersonID" runat="server" />
                            </td>
                        </tr>
                        <%--  <tr>
                            <td colspan="4"></td>
                            
                        </tr>--%>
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
                                <asp:Label ID="lblCustomerType" runat="server" Text="Customer type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCustomerType" runat="server" SkinID="Finance_Combo" OnSelectedIndexChanged="cmbCustomerType_SelectedIndexChanged"
                                    AutoPostBack="true" TabIndex="16">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustAddress" runat="server" Text="Cust. address"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                    SkinID="Finance_Combo" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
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
                                                    <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                                &nbsp;
                            <asp:Button ID="btnAddressDetail" Enabled="false" runat="server" Text=".." TabIndex="24" />
                            </td>
                            <td>
                                <asp:Label ID="lblReplacementMode" runat="server" Text="Replacement Mode" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadComboBox ID="CmbReplacementMode" runat="server" OnSelectedIndexChanged="CmbReplacementMode_SelectedIndex"
                                    SkinID="Finance_Combo" AutoPostBack="true" TabIndex="17">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"
                                    TabIndex="17">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCustomer_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerName" runat="server" Text="Customer name"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox SkinID="Finance_Text" ID="txtCustomerName" runat="server" AutoCompleteType="Disabled"
                                    TabIndex="18">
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
                                <telerik:RadTextBox ID="txtCustomerBranchCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="true" OnTextChanged="txtCustomerBranchCode_OnTextChanged" AutoCompleteType="Disabled"
                                    TabIndex="19">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCustomerBranch_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerBranchDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerBranchID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblContactPerson" runat="server" Text="Contact person"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox SkinID="Finance_Text" ID="txtContactPerson" runat="server" AutoCompleteType="Disabled"
                                    TabIndex="20">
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
                    <asp:Label ID="lblSectionHeader3" runat="server" Text="Payment Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlPaymentInformation" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Finance_Combo" HighlightTemplatedItems="true"
                                    DropDownWidth="200px" TabIndex="21" AutoPostBack="true" OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged">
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
                            <td>
                                <%--<telerik:RadNumericTextBox ID="txtExchangeRate" runat="server" SkinID="Finance_Text_Mid"
                                NumberFormat-DecimalDigits="4" TabIndex="22" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0" MaxValue="922337203685477.5807">
                            </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtExchangeRate" TabIndex="22" runat="server" SkinID="Finance_Text_Mid_ExchangeRate"
                                    EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtGroupTCD" runat="server" OnTextChanged="txtGroupTCD_TextChanged"
                                    AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnGroupTCD_Click" Visible="false" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtGroupTCDDescription" runat="server" SkinID="Finance_Text_ReadOnly" Visible="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfGroupTCDID" runat="server" />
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
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr style="display: none;">
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtPenalty" runat="server" TabIndex="-1" ReadOnly="true"
                                    Height="10px" Width="10px" BorderColor="Red" BorderWidth="3px">
                                </telerik:RadTextBox>
                                <asp:Label ID="lblPenalty" runat="server" Text="Represents Penalty"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="Finance_Grid" OnPreRender="grdItemInformation_PreRender"
                                    OnNeedDataSource="grdItemInformation_NeedDataSource" OnItemCreated="grdItemInformation_ItemCreated"
                                    OnItemDataBound="grdItemInformation_ItemDataBound" OnItemCommand="grdItemInformation_ItemCommand" AutoGenerateColumn="false"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" ShowFooter="true" OnCustomAggregate="grdItemInformation_CustomAggregate">
                                    <MasterTableView CommandItemDisplay="None">
                                        <CommandItemTemplate>
                                            <table id="tblCommandItem" runat="server">
                                                <tr>
                                                    <td>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdItemInformation)" TabIndex="32">
                                                        </asp:LinkButton>
                                                    </td>
                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:Label ID="lblFixedColumnText" Text="Selected Item: " runat="server" Font-Bold="true" SkinID="NoSkin"></asp:Label>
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
                                            <telerik:GridNumericColumn NumericType="Number" DataField="SerialNo" UniqueName="SerialNo"
                                                ReadOnly="true" HeaderText="Sr. No." HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.Int16" HeaderStyle-Font-Italic="true">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="SaleReturnDetailID" UniqueName="SaleReturnDetailID"
                                                HeaderText="SaleReturnDetailID" DataType="System.Int32" HeaderStyle-Width="100px"
                                                NumericType="Number" Visible="false" />
                                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="SaleReturnID" UniqueName="SaleReturnID" HeaderText="SaleReturnID"
                                                DataType="System.Int32" HeaderStyle-Width="100px" NumericType="Number" Visible="false" />
                                            <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />

                                            <telerik:GridNumericColumn DataField="BarcodeID" UniqueName="BarcodeID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="BarcodeNo" UniqueName="BarcodeNo" HeaderText="Barcode No."
                                                HeaderStyle-Font-Bold="true" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" />
                                            <telerik:GridNumericColumn DataField="BarcodeDetailID" UniqueName="BarcodeDetailID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridDropDownColumn DataField="ItemNatureID" HeaderText="Item Nature" UniqueName="ItemNatureID#"
                                                DataType="System.String" HeaderStyle-Width="100px" ListTextField="Description"
                                                ListValueField="ItemNatureID" DataSourceID="dsItemNature" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="ItemNature" UniqueName="ItemNature" HeaderText="Item Nature"
                                                HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" DataType="System.String"
                                                Visible="false" />
                                            <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" HeaderStyle-Width="170px"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Item1" UniqueName="Item1" HeaderText="Item Description (Org. Lang.)"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Top"
                                                DataType="System.String" />
                                            <telerik:GridNumericColumn DataField="ClassManagementID" UniqueName="ClassManagementID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID#" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM$" HeaderText="UOM" HeaderStyle-Width="120px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridCheckBoxColumn DataField="DecimalAllowed" HeaderText="DecimalAllowed"
                                                DataType="System.Boolean" ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="ReturnUnits" UniqueName="ReturnUnits#" HeaderText="Return Units"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0}">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="AdhocCost" UniqueName="AdhocCost" HeaderText="Adhoc Rate"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="NetSaleRate" UniqueName="NetSaleRate" HeaderText="Net Sale Rate"
                                                HeaderStyle-Font-Bold="true" DataType="System.Decimal" HeaderStyle-Width="100px" DataFormatString="{0:#####0.00}"
                                                ItemStyle-HorizontalAlign="Right">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate" HeaderStyle-Font-Bold="false"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:#####0.00}">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="CompareRate" UniqueName="CompareRate" HeaderText="Compare Rate"
                                                Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="PenaltyAmount" UniqueName="PenaltyAmount" HeaderText="Penalty Amount"
                                                HeaderStyle-Width="100px" DataType="System.Decimal" FooterText="Total : " ItemStyle-HorizontalAlign="Right" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                                Aggregate="Custom" FooterText=" " ItemStyle-HorizontalAlign="Right" DataType="System.Decimal"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Right"
                                                HeaderStyle-Font-Italic="true" DataFormatString="{0:#####0.00}" />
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
                                            <telerik:GridNumericColumn DataField="NetSaleReturnRate" UniqueName="NetSaleReturnRate"
                                                HeaderText="Net Rate" Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal"
                                                NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="Cost" UniqueName="Cost" HeaderText="Cost" DataType="System.Decimal"
                                                HeaderStyle-Width="100px" NumericType="Number" Visible="false" ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridDropDownColumn DataField="StockTypeID" UniqueName="StockTypeID" HeaderText="Stock Type"
                                                DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockType" ListTextField="Description"
                                                ListValueField="StockTypeID" Visible="false">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="StockType" UniqueName="StockType" HeaderText="Stock Type"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDropDownColumn DataField="StockSubTypeID" UniqueName="StockSubTypeID"
                                                HeaderText="Stock SubType" DataType="System.Byte" HeaderStyle-Width="150px" DataSourceID="dsStockSubType"
                                                ListTextField="Description" ListValueField="StockSubTypeID" Visible="false">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="StockSubType" UniqueName="StockSubType" HeaderText="Stock SubType"
                                                DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                                                Visible="false" />
                                            <telerik:GridDropDownColumn DataField="StockStatusID" UniqueName="StockStatusID"
                                                HeaderText="Stock Status" DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockStatus"
                                                ListTextField="Description" ListValueField="StockStatusID" Visible="false">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="Stock Status"
                                                DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                                                Visible="false" />
                                            <telerik:GridDropDownColumn DataField="AcceptRejectID" UniqueName="AcceptRejectID"
                                                HeaderText="Accept/Reject" HeaderStyle-Width="200px" DataType="System.Byte" DataSourceID="dsAcceptReject"
                                                Visible="false" ListTextField="Description" ListValueField="AcceptRejectID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="AcceptReject" UniqueName="AcceptReject" HeaderText="Accept/Reject"
                                                HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDropDownColumn DataField="ReplacementModeID" UniqueName="ReplacementModeID"
                                                HeaderText="Replacement Mode" HeaderStyle-Width="200px" DataType="System.Byte"
                                                DataSourceID="dsReplacementMode" Visible="false" ListTextField="Description"
                                                ListValueField="ReplacementModeID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="ReplacementMode" UniqueName="ReplacementMode"
                                                HeaderText="Replacement Mode" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="CreditNoteUnits" UniqueName="CreditNoteUnits"
                                                HeaderText="Credit Note Units" DataType="System.Decimal" HeaderStyle-Width="100px"
                                                NumericType="Number" ItemStyle-HorizontalAlign="Right" Visible="false" />
                                            <telerik:GridNumericColumn DataField="ReasonUserDefineTypeID" UniqueName="ReasonUserDefineTypeID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ReasonUserDefineTypeCode" UniqueName="ReasonUserDefineTypeCode@"
                                                HeaderText="Reason Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ReasonUserDefineType" UniqueName="ReasonUserDefineType$$"
                                                HeaderText="Reason" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                                                HeaderText="Org. Unit Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit$$"
                                                HeaderText="Org. Unit" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="StorageLocationID" UniqueName="StorageLocationID#"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="StorageLocationCode" UniqueName="StorageLocationCode@"
                                                HeaderText="Storage Location Code" HeaderStyle-Width="125px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="StorageLocation" UniqueName="StorageLocation$$"
                                                HeaderText="Storage Location" HeaderStyle-Width="200px" DataType="System.String" />
                                            <telerik:GridNumericColumn DataField="WarehouseID" UniqueName="WarehouseID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="WarehouseCode" UniqueName="WarehouseCode@" HeaderText="Warehouse Code"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Warehouse" UniqueName="Warehouse$$" HeaderText="Warehouse"
                                                HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                                                HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridNumericColumn DataField="BaseUOMUnits" UniqueName="BaseUOMUnits" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="NetSaleReturnRateExcludingOtherTCD" UniqueName="NetSaleReturnRateExcludingOtherTCD"
                                                HeaderText="NetSaleReturnRateExcludingOtherTCD" Visible="false" HeaderStyle-Width="100px"
                                                DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                 ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                 ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridNumericColumn DataField="AutoAdjustedInvoiceAmount" UniqueName="AutoAdjustedInvoiceAmount"
                                                Visible="false" DataType="System.Decimal" NumericType="Number">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="CreditNoteAmount" UniqueName="CreditNoteAmount"
                                                Visible="false" DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="OldUnits" UniqueName="OldUnits" HeaderText="Original Units"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:#####0}">
                                            </telerik:GridBoundColumn>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                    <%--<asp:Panel ID="PnlDeleteAll" runat="server" Visible="false">--%>
                    <table class="PanelTable" runat="server">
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
                            <td colspan="2">
                                <asp:Button ID="btnDeleteAll" runat="server" Text="Delete All" CssClass="Button"
                                    OnClick="btnDeleteAll_Click" TabIndex="26" Enabled="false" Visible="false" />
                            </td>
                        </tr>
                    </table>
                    <%-- </asp:Panel>
                <asp:Panel ID="PnlUnDeleteAll" runat="server">--%>
                    <table class="PanelTable" runat="server" style="display: none;">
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
                            <td colspan="2">
                                <asp:Button ID="btnUnDeleteAll" runat="server" Text="Undelete all" CssClass="Button"
                                    OnClick="btnUnDeleteAll_Click" Enabled="false" />
                            </td>
                        </tr>
                    </table>
                    <%--</asp:Panel>--%>
                    <table class="PanelTable">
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
                        <tr style="display: none;">
                            <td>
                                <asp:Label ID="lblPenaltyType" runat="server" Text="Penalty type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPenaltyType" runat="server" SkinID="Finance_Combo" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbPenaltyType_SelectedIndexChanged" TabIndex="25">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPenaltyAmount" runat="server" Text="Penalty Amount"></asp:Label>
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox TabIndex="-1" ID="txtPenaltyAmount" runat="server" Enabled="false"
                                SkinID="Finance_Text_Mid" NumberFormat-DecimalDigits="4" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0">
                            </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox TabIndex="-1" ID="txtPenaltyAmount" runat="server" Enabled="false"
                                    SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr style="display: none;">
                            <td>
                                <asp:Label ID="lblPenaltySalesPerson" runat="server" Text="Sales person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPenaltySalesPersonCode" OnTextChanged="txtPenaltySalesPersonCode_TextChanged"
                                    runat="server" SkinID="Finance_Text_Mid" TabIndex="31" AutoPostBack="true" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPenaltySalesPersonCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" Enabled="false" OnClick="imgbtnPenaltySalesPersonCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtPenaltySalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfPenaltySalesPersonID" runat="server" />
                            </td>
                            <td colspan="2">
                                <asp:Button ID="btnGeneratePenalty" runat="server" Text="Generate Penalty" CssClass="Button"
                                    OnClick="btnGeneratePenalty_Click" TabIndex="26" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display: none">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Credit Note Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlCreditNoteDetail" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblCreditNoteNumSystem" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbCreditNoteNumSystem" runat="server"
                                    AutoPostBack="true" HighlightTemplatedItems="true" EnableLoadOnDemand="false "
                                    OnSelectedIndexChanged="cmbCreditNoteNumSystem_SelectedIndexChanged" TabIndex="27">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                        Visible="false"></asp:Label>
                                                    <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                                <asp:HiddenField ID="hdfEffectiveFrom1" runat="server" />
                                <asp:HiddenField ID="hdfEffectiveTo1" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCreditNoteNumSystem" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCreditNoteDate" runat="server" Text="Cr. note date"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                            <asp:TextBox ID="txtCreditDebitNoteDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" ReadOnly="true"
                                TabIndex="28" />
                            <asp:Calendar ID="calCreditDebitNoteDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calCreditDebitNoteDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceCreditDebitNoteDate" runat="server" TargetControlID="txtCreditDebitNoteDate"
                                PopupControlID="calCreditDebitNoteDate" BehaviorID="CreditDebitNoteDate">
                            </asp:PopupControlExtender>
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpCreditDebitNoteDate" runat="server" SkinID="Finance_DTP" TabIndex="28">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCreditNoteNumber" runat="server" Text="Cr. note no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCreditNoteNumber" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCreditNoteAmount" runat="server" Text="Cr. note amount"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCreditnoteamount" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td colspan="2">
                                <asp:Button ID="btnGenerateCreditNote" runat="server" Text="Generate Note" CssClass="Button"
                                    OnClick="btnGenerateCreditNote_Click" TabIndex="26" />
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
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <telerik:RadGrid ID="grdInvoiceTCD" TabIndex="29" runat="server" SkinID="Finance_Grid_Without_Height_Max_Width_NoAddRow"
                                    AllowMultiRowEdit="true" Height="220px" OnNeedDataSource="grdInvoiceTCD_NeedDataSource"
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
                                                DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                                Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />
                                            <telerik:GridBoundColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%" DataFormatString="{0:#####0.00}"
                                                DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Bottom" FooterText="Total: ">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                                Aggregate="Custom" FooterText=" " DataType="System.Decimal" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Bottom" FooterStyle-VerticalAlign="Top" FooterStyle-HorizontalAlign="Right">
                                            </telerik:GridBoundColumn>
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
                                <asp:Panel ID="pnlTCDAmount" runat="server">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblRoundingOffTo" runat="server" Text="Rounding off to"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbRoundingOffTo" runat="server" SkinID="Finance_Combo"
                                                    TabIndex="30" AutoPostBack="true" OnSelectedIndexChanged="cmbRoundingOffTo_SelectedIndexChanged">
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGrossAmount" runat="server" Text="Gross Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtGrossAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTCDAmount" runat="server" Text="TCD Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtTCDAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtDiscountAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblSuspenseAmount" runat="server" Text="Suspense Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtSuspenseAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAdjustmentAmount" runat="server" Text="Adjustment Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="Finance_Text_Mid_AllowNegativeValues"
                                                    EnabledStyle-HorizontalAlign="Right" ReadOnly="true" Width="80%">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblNetAmount" runat="server" Text="Net Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtNetAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblNetAmountIncludingOH" runat="server" Text="Net Amount (deducting OH in local currency)"
                                                    Visible="false"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtNetAmountIncludingOH" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" Visible="false" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:Button ID="btnCalculateTCD" runat="server" Text="Calculate TCD" CssClass="Button"
                                                    ValidationGroup="GetValidation" CommandName="btnCalculateTCD" TabIndex="31" OnClick="btnCalculateTCD_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTotalItemTCDAmount" runat="server" Visible="false" Text="Total Item TCD Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTotalItemDiscountAmount" runat="server" Visible="false" Text="Total Item Discount Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtTotalItemDiscountAmount" Visible="false" runat="server"
                                                    SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4" TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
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
                    <asp:Label ID="Label4" runat="server" Text="Other TCD Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" Visible="false"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server" Visible="false">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblOtherGroupTCD" runat="server" Text="Other Group TCD" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOtherGroupTCDCode" runat="server"
                                    TabIndex="32" SkinID="Finance_Text_Mid" AutoPostBack="true" OnTextChanged="txtOtherGroupTCDCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnOtherGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOtherGroupTCD_click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOtherGroupTCDDescription"
                                    runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOtherGroupTCDID" runat="server" />
                                <asp:HiddenField ID="hdfOtherGroupTCDAmount" runat="server" />
                            </td>
                            <td valign="middle" align="center">
                                <asp:LinkButton ID="lnkbtnOtherTCD" Enabled="false" TabIndex="33" runat="server"
                                    Text="Set Other Group TCD" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display: none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblReversalInformation" runat="server" Text="Reversal Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlReversalInfo" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblReversalNumber" runat="server" Text="Reversal number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReversalNumber" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" TabIndex="34" OnTextChanged="txtReversalNumber_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnReversalNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnReversalNumber_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfRevarsalSalesReturnID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                            <asp:TextBox ID="txtReversalDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="35" />
                            <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                PopupControlID="calReversalDate" BehaviorID="ReversalDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpReversalDate" runat="server" SkinID="Finance_DTP" TabIndex="-1">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                    Width="95%" TabIndex="36">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%--        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label5" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation1" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    TabIndex="37" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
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
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="45"></asp:LinkButton>
                        <%--<telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="46">
                    </telerik:RadNumericTextBox>
                        --%>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="46" OnTextChanged="txtRecord_TextChanged" AutoPostBack="true">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="47"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="48"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <telerik:RadComboBox SkinID="Finance_Combo_Without_Width" EnableEmbeddedSkins="false"
                            ID="cmbInvoice" TabIndex="37" runat="server" OnSelectedIndexChanged="cmbInvoice_SelectedIndexChanged"
                            AutoPostBack="true">
                            <%--OnSelectedIndexChanged="cmbInvoice_SelectedIndexChanged" AutoPostBack="true"--%>
                        </telerik:RadComboBox>
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnPrint_Click" CommandName="Print"
                            TabIndex="37" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="38" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="39" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="40" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            TabIndex="-1" Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="42" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            ValidationGroup="SavingValidation" Width="87px" CommandName="SaveAndAuthorize"
                            Visible="false" TabIndex="43" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="44" OnClick="btnLanguage_Click" />
                        <asp:HiddenField ID="dtpOperationalDate"  runat="server"   />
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
                <tr style="display:none;">
                    <td align="right">
                        <asp:Label ID="lblReversedByCap" runat="server" Text="Reversed by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblReversedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblReversedDateCap" runat="server" Text="Reversal date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblReversedDate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSaleOrganization" runat="server" ControlToValidate="txtSaleOrganizationCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDistributionChannel" runat="server" ControlToValidate="txtDistributionChannelCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSaleReturnNumber" runat="server" ControlToValidate="txtSaleReturnNumber"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSaleReturnDate" runat="server" ControlToValidate="dtpSaleReturnDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
<%--            <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefDocType" Enabled="false" runat="server" ControlToValidate="cmbRefDocType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefDocNumber" runat="server" ControlToValidate="txtRefDocNumber"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSaleTypeCode" runat="server" ControlToValidate="txtSaleTypeCode" Visible="false"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSalesSalesPerson" runat="server" ControlToValidate="txtSalesSalesPersonCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvSalesPersonCode" runat="server" ControlToValidate="txtSalesPersonCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvCustomertype" runat="server" ControlToValidate="cmbCustomerType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvReplacementMode" runat="server" ControlToValidate="CmbReplacementMode"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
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
            <asp:RequiredFieldValidator ID="rqfvCreditDebitNoteDate" runat="server" ControlToValidate="dtpCreditDebitNoteDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Enabled="false"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCreditDebitNumSystemID" runat="server" ControlToValidate="cmbCreditNoteNumSystem"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Enabled="false"></asp:RequiredFieldValidator>
            <%-- <asp:RequiredFieldValidator ID="rqfvReversalDate" Enabled="false" runat="server"
                ControlToValidate="dtpReversalDate" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:SqlDataSource ID="dsItemNature" runat="server" OnInit="dsItemNature_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsAcceptReject" runat="server" OnInit="dsAcceptReject_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsReplacementMode" runat="server" OnInit="dsReplacementMode_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStockType" runat="server" OnInit="dsStockType_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStockStatus" runat="server" OnInit="dsStockStatus_Init"></asp:SqlDataSource>
    </form>
</body>
</html>
