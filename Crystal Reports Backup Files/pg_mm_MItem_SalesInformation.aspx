<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MItem_SalesInformation.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MItem_SalesInformation" Theme="MetaCubeSkin"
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

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmItemSalesInformation" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesOrganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <%--
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />--%>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <%--
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />--%>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDistributionChannel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />--%>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDistributionChannelCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />--%>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optbtnFlatCommissionAmount">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="optbtnFlatCommissionAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtFlatCommissionAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="optbtnCommissionInPercent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCommissionInPercent" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="lblCommissionDependancy" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCommissionDependancy" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="optbtnFlatCommissionAmount">
            <UpdatedControls>
                <telerik:AjaxUpdatedControl ControlID="pnlCommissiongiven" UpdatePanelRenderMode="Inline" />
                <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="optbtnCommissionInPercent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="optbtnFlatCommissionAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtFlatCommissionAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="optbtnCommissionInPercent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCommissionInPercent" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="lblCommissionDependancy" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCommissionDependancy" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="optbtnCommissionInPercent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCommissionInPercent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="optbtnFlatCommissionAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtFlatCommissionAmount" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="lblCommissionDependancy" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCommissionDependancy" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtSalesUnitOfMeasureCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSalesUnitOfMeasureCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesUnitOfMeasureID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesUnitOfMeasureDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtMinDeliveryUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtMinDeliveryUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfMinDeliveryUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtMinDeliveryUnitDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="txtCommisiongroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCommisiongroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCommisionGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCommisiongroupDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtVolumeRebateGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtVolumeRebateGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfVolumeRebateGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtVolumeRebateGroupDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdItemInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdWarehouseIteminfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGeneralDataInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdWarehouseIteminfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="ITEM SALES INFORMATION"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
                <table class="PanelTable">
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
                        <td class="TD5">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblItemCodeCap" runat="server" Text="Item" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemCode" runat="server" AutoPostBack="true" SkinID="Logistic_Text_Mid"
                                TabIndex="1" OnTextChanged="txtItemCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnItem" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItem_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfItemID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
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
                            <asp:Label ID="lblSalesOrganizationCode" runat="server" Text="Sales organization"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalesOrganizationCode" AutoPostBack="true" runat="server"
                                SkinID="Logistic_Text_Mid" OnTextChanged="txtSalesOrganizationCode_TextChanged"
                                TabIndex="2">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesOrganization_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfSalesOrganizationID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesOrganization" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDistributionChannelCode" runat="server" Text="Dist. channel" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtDistributionChannelCode" AutoPostBack="true"
                                runat="server" OnTextChanged="txtDistributionChannelCode_TextChanged" TabIndex="3">
                            </telerik:RadTextBox>&nbsp;
                            <asp:ImageButton ID="imgbtnDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDistributionChannel_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfDistributionChannelID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDistributionChannel" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader" runat="server" Text="General Data">
                </asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlGeneralDataInformation" runat="server">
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
                        <td class="TD5">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblBaseUnitOfMeasureCap" runat="server" Text="Base UOM" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBaseUnitOfMeasureCode" runat="server" ReadOnly="true"
                                SkinID="Logistic_Text_Mid" AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnBaseUnitOfMeasure" Visible="false" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnBaseUnitOfMeasure_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfBaseUnitOfMeasureID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBaseUnitOfMeasureDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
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
                            <asp:Label ID="lblSalesUnitOfMeasure" runat="server" Text="Sales UOM"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSalesUnitOfMeasureCode" AutoPostBack="true"
                                runat="server" OnTextChanged="txtSalesUnitOfMeasure_TextChanged" TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesUnitOfMeasure" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesUnitOfMeasure_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfSalesUnitOfMeasureID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesUnitOfMeasureDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                        </td>
                        <td>
                            <asp:CheckBox ID="chkCashDiscount" runat="server" Text="Cash discount" TabIndex="6"
                                Visible="false" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%--<div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblsectionheader2" runat="server" Text="Units Stipulation">
                    </asp:Label></a></h3>
            <div class="Control_Holder">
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
                        <td class="TD5">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblMinOrderQuantity" runat="server" Text="Min. order units" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtMinOrderQuantity" runat="server" SkinID="Logistic_Text_Mid"
                                EnabledStyle-HorizontalAlign="Right" MinValue="0" MaxValue="922337203685477.5807"
                                Type="Number" DataType="Int32" TabIndex="7">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblMinDeliveryQuantity" runat="server" Text="Min. delivery units"
                                SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtMinDeliveryQuantity" runat="server" SkinID="Logistic_Text_Mid"
                                Type="Number" DataType="Int32" TabIndex="8" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0" MaxValue="922337203685477.5807">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblMinDeliveryUnit" runat="server" Text="Min. delivery UOM" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoPostBack="true" ID="txtMinDeliveryUnitCode"
                                runat="server" OnTextChanged="txtMinDeliveryUnitCode_TextChanged" TabIndex="9">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnMinDeliveryUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnMinDeliveryUnit_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfMinDeliveryUnitID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtMinDeliveryUnitDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>--%>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblsectionheader3" runat="server" Text="Grouping Terms">
                </asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlGroupingInformation" runat="server">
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
                        <td class="TD5">
                        </td>
                    </tr>
                    <%--<tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCommosionGroup" runat="server" Text="Commision Group" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoPostBack="true" ID="txtCommisiongroupCode"
                                runat="server" OnTextChanged="txtCommisiongroupCode_TextChanged" TabIndex="10">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCommisionGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCommisionGroup_Click" TabIndex="-1" />
                            <%--  <asp:RequiredFieldValidator ID="rqfvCommisionGroup" runat="server" ControlToValidate="txtCommisiongroupCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            <asp:HiddenField ID="hdfCommisionGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCommisiongroupDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                    </tr>--%>
                    <tr visible="false" runat="server">
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblVolumeRebate" runat="server" Text="Volume Rebate" SkinID="NotAvalilableSearchFieldIndicator"
                                Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoPostBack="true" ID="txtVolumeRebateGroupCode"
                                Visible="false" runat="server" OnTextChanged="txtVolumeRebateCodeGroup_TextChanged"
                                TabIndex="11">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnVolumeRebateGrp" runat="server" ImageUrl="../Image/Component_Search.png"
                                Visible="false" OnClick="imgbtnVolumeRebateGrp_Click" TabIndex="-1" />
                            <%--<asp:RequiredFieldValidator ID="rqfvVolumeRebateGroup" runat="server" ControlToValidate="txtVolumeRebateGroupCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                            <asp:HiddenField ID="hdfVolumeRebateGroupID" runat="server" Visible="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtVolumeRebateGroupDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                Visible="false" TabIndex="-1">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCommissionInPercent" runat="server" Text="Commission %"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCommissionInPercent" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                EnabledStyle-HorizontalAlign="Right" TabIndex="9">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:RadioButton ID="optbtnFlatCommissionAmount" runat="server" GroupName="grFlatPercentCommission"
                                Text="Comm. amt." OnCheckedChanged="FlatPercentCommission_CheckedChanged" TabIndex="6"
                                AutoPostBack="true" Visible="false" />
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtFlatCommissionAmount" runat="server" SkinID="Logistic_Text_Mid"
                                MinValue="0" MaxLength="20" MaxValue="922337203685477.0000" NumberFormat-DecimalDigits="4"
                                NumberFormat-KeepNotRoundedValue="true" NumberFormat-KeepTrailingZerosOnFocus="true"
                                TabIndex="7" EnabledStyle-HorizontalAlign="Right" ReadOnly="true" Visible="false">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:RadioButton ID="optbtnCommissionInPercent" runat="server" GroupName="grFlatPercentCommission"
                                Text="Comm. in %" OnCheckedChanged="FlatPercentCommission_CheckedChanged" TabIndex="8"
                                AutoPostBack="true" Checked="true" Visible="false" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label1" runat="server" Text="Sales Organization Unit Item Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel">
                </asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <br />
            <%--<asp:Panel ID="pnlItemInformation" runat="server">--%>
            <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="Logistic_Grid_Without_Height"
                Height="250" OnPreRender="grdItemInformation_PreRender" OnNeedDataSource="grdItemInformation_NeedDataSource"
                OnItemCreated="grdItemInformation_ItemCreated" OnItemDataBound="grdItemInformation_ItemDataBound"
                ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdItemInformation_ItemCommand">
                <MasterTableView CommandItemDisplay="Top">
                    <%--<CommandItemTemplate>
                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                            onkeydown="AddNewRow(grdItemInformation)" TabIndex="16">
                        </asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblFixedColumnText" Text="Selected Organization Unit : " runat="server"
                            SkinID="No_Skin"></asp:Label>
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
                                        onkeydown="AddNewRow(grdItemInformation)" TabIndex="16">
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Organization Unit :" runat="server"
                                        Font-Bold="true" SkinID="NoSkin"></asp:Label>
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
                        <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" HeaderText="ItemID"
                            DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                            ReadOnly="true" />
                        <telerik:GridNumericColumn DataField="SalesOrganizationID" UniqueName="SalesOrganizationID"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="DistributionChannelID" UniqueName="DistributionChannelID"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID#"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                            HeaderText="Organization Unit Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit$"
                            HeaderText="Organization Unit" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currency"
                            DataType="System.Int16" HeaderStyle-Width="150px" DataSourceID="dsCurrency" ListTextField="ISOCode"
                            ListValueField="CurrencyID" HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" ItemStyle-HorizontalAlign="Left"
                            HeaderText="Currency" HeaderStyle-Width="250px" DataType="System.String" Visible="false" />
                        <telerik:GridNumericColumn DataField="ParentPricelistID" UniqueName="ParentPricelistID#"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="ParentPricelistCode" UniqueName="ParentPricelistCode@"
                            HeaderText="Price List Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="ParentPricelist" UniqueName="ParentPricelist$"
                            HeaderText="Price List" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridCheckBoxColumn DataField="PricelistIsFix" UniqueName="PricelistIsFix"
                            HeaderText="Is Fix Pricelist" DataType="System.Boolean" ItemStyle-Width="75px"
                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                            ReadOnly="true"  DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                             ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                            HeaderStyle-Font-Italic="true" />
                        <telerik:GridNumericColumn DataField="OrganizationUnitID_Old" UniqueName="OrganizationUnitID_Old"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="ParentPricelistID_Old" UniqueName="ParentPricelistID_Old"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            <%--</asp:Panel>--%>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Sales Warehouse Item Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <br />
            <%--<asp:Panel ID="pnlCommissionInformation" runat="server">--%>
            <telerik:RadGrid ID="grdWarehouseIteminfo" runat="server" SkinID="Logistic_Grid_Without_Height"
                Height="250" OnPreRender="grdWarehouseIteminfo_PreRender" OnNeedDataSource="grdWarehouseIteminfo_NeedDataSource"
                OnItemCreated="grdWarehouseIteminfo_ItemCreated" OnItemDataBound="grdWarehouseIteminfo_ItemDataBound"
                ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdWarehouseIteminfo_ItemCommand">
                <MasterTableView CommandItemDisplay="Top">
                    <%--<CommandItemTemplate>
                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                            onkeydown="AddNewRow(grdWarehouseIteminfo)" TabIndex="17">
                        </asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblFixedColumnText" Text="Selected Warehouse: " runat="server" SkinID="No_Skin"></asp:Label>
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
                                        onkeydown="AddNewRow(grdWarehouseIteminfo)" TabIndex="17">
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Warehouse: " runat="server" Font-Bold="true"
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
                        <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" HeaderText="ItemID"
                            DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                            ReadOnly="true" />
                        <telerik:GridNumericColumn DataField="SalesOrganizationID" UniqueName="SalesOrganizationID"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="DistributionChannelID" UniqueName="DistributionChannelID"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="WarehouseID" UniqueName="WarehouseID#" Visible="false"
                            NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="WarehouseCode" UniqueName="WarehouseCode@" HeaderText="Warehouse Code"
                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String" HeaderStyle-Font-Bold="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Warehouse" UniqueName="Warehouse$" HeaderText="Warehouse"
                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                            DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currency"
                            DataType="System.Int16" HeaderStyle-Width="150px" DataSourceID="dsCurrency" ListTextField="ISOCode"
                            ListValueField="CurrencyID" HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" ItemStyle-HorizontalAlign="Left"
                            HeaderText="Currency" HeaderStyle-Width="250px" DataType="System.String" Visible="false" />
                        <telerik:GridNumericColumn DataField="ParentPricelistID" UniqueName="ParentPricelistID#"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridBoundColumn DataField="ParentPricelistCode" UniqueName="ParentPricelistCode@"
                            HeaderText="Price List Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="ParentPricelist" UniqueName="ParentPricelist$"
                            HeaderText="Price List" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridCheckBoxColumn DataField="PricelistIsFix" UniqueName="PricelistIsFix"
                            HeaderText="Is Fix Pricelist" DataType="System.Boolean" ItemStyle-Width="75px"
                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                             ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                              ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                            HeaderStyle-Font-Italic="true" />
                        <telerik:GridNumericColumn DataField="WarehouseID_Old" UniqueName="WarehouseID_Old"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                        <telerik:GridNumericColumn DataField="ParentPricelistID_Old" UniqueName="ParentPricelistID_Old"
                            Visible="false" NumericType="Number" DataType="System.Int32" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            <%--</asp:Panel>--%>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save_Granted" OnClick="btnSave_Click"
                        TabIndex="12" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="14" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete_Granted" OnClick="btnDelete_Click" TabIndex="15" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="16" />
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
        </table>
    </telerik:RadToolTip>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfModuleID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:SqlDataSource ID="dsCurrency" runat="server" OnInit="dsCurrency_Init"></asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvItemCode" runat="server" ControlToValidate="txtItemCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSalesOrganizationCode" runat="server" ControlToValidate="txtSalesOrganizationCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDistributionChannel" runat="server" ControlToValidate="txtDistributionChannelCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvBaseUnitOfMeasure" runat="server" ControlToValidate="txtBaseUnitOfMeasureCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <%--<asp:RequiredFieldValidator ID="rqfvSalesUnitOfMeasure" runat="server" ControlToValidate="txtSalesUnitOfMeasureCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        <asp:RequiredFieldValidator ID="rqfvFlatCommissionAmount" runat="server" ControlToValidate="txtFlatCommissionAmount"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Visible="false"></asp:RequiredFieldValidator>
        <%--<asp:RequiredFieldValidator ID="rqfvCommissionInPercent" runat="server" ControlToValidate="txtCommissionInPercent"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        <%--<asp:RequiredFieldValidator ID="rqfvMinDeliveryUnitCode" runat="server" ControlToValidate="txtMinDeliveryUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
    </asp:Panel>
    </form>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

</body>
</html>
