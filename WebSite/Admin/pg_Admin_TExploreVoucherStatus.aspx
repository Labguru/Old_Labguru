<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_TExploreVoucherStatus.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_TExploreVoucherStatus" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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
    <form id="frmTExploreVoucherStatus" runat="server" defaultbutton="btnrdwinClose">

        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlExploreVoucherStatusDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlExploreVoucherStatusDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlExploreVoucherStatusDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rdtrvwBusinessProcess">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbBusinessProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfScopeLevelID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentSSCID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtrvwBusinessProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrgUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPurchasingOrg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrgID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnPurchasingOrg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlExploreVoucherStatusDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblFromDate" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblToDate" />
                        <%-- <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtFromDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtToDate" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUrl" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbBusinessProcess">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbBusinessProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfScopeLevelID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentSSCID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtrvwBusinessProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrgUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPurchasingOrg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrgID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnPurchasingOrg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlExploreVoucherStatusDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblFromDate" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblToDate" />
                        <%-- <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtFromDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtToDate" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUrl" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtWarehouseCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPurchasingOrgCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrgID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDistributionChannelCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCompany">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrgUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnWarehouse">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPurchasingOrg">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrgID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSaleOrganization">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDistributionChannel">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlExploreVoucherStatusDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtFromNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtFromNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtToNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnToNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtToNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%----------------------------------ajax ends here----------------------------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EXPLORE VOUCHER STATUS"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Admin_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%---------------------------------------------pnlHeader-------------------------------------%>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlHeader" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblBusinessProcess" runat="server" Text="Business Process" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td colspan="7">
                                <telerik:RadComboBox ID="cmbBusinessProcess" runat="server" TabIndex="1" SkinID="Pages_Combo">
                                    <Items>
                                        <telerik:RadComboBoxItem runat="server" Selected="True" Text="" Value="0" />
                                    </Items>
                                    <ItemTemplate>
                                        <div style="height: 350px">
                                            <telerik:RadTreeView runat="server" ID="rdtrvwBusinessProcess" DataSourceID="dsMainMenu"
                                                DataFieldID="MenuItemID" DataFieldParentID="ParentMenuItemID" DataTextField="SoftwareSubComponent"
                                                DataValueField="SoftwareSubComponentID" OnNodeClick="OnNodeClick_Click">
                                                <DataBindings>
                                                    <telerik:RadTreeNodeBinding TextField="SoftwareSubComponent" Expanded="false" Checked="true"
                                                        Checkable="true" />
                                                </DataBindings>
                                            </telerik:RadTreeView>
                                        </div>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                                <asp:HiddenField ID="hdfScopeLevelID" runat="server" />
                                <asp:HiddenField ID="hdfSoftwareComponentID" runat="server" />
                                <asp:HiddenField ID="hdfParentSSCID" runat="server" />
                            </td>
                        </tr>
                    </table>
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
                                <asp:Label ID="lblCompanyCode" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="True"
                                    OnTextChanged="txtCompany_TextChanged" TabIndex="2" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCompany" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCompany_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCompanyDescription" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCompanyID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtOrganizationUnit_TextChanged" TabIndex="3"
                                    AutoCompleteType="Disabled" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrgUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrgUnit_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnitDescription" runat="server" TabIndex="-1"
                                    SkinID="Pages_Text_ReadOnly_Mid">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblWarehouse" runat="server" Text="Warehouse"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtWarehouseCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtWarehouseCode_TextChanged" TabIndex="4"
                                    AutoCompleteType="Disabled" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnWarehouse" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnWarehouse_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtWarehouseDescription" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfWarehouseID" runat="server" />
                                <asp:HiddenField ID="hdfWHCalendarStartingDate" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblPurchasingOrg" runat="server" Text="Purchasing org."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPurchasingOrgCode" runat="server" SkinID="Pages_Text_Mid"
                                    ReadOnly="true" AutoPostBack="True" OnTextChanged="txtPurchasingOrgCode_TextChanged"
                                    TabIndex="5" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPurchasingOrg" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnPurchasingOrg_click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfPurchasingOrgID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtPurchasingOrgDescription" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSaleOrganization" runat="server" Text="Sales org."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSaleOrganizationCode" SkinID="Pages_Text_Mid" TabIndex="6"
                                    runat="server" AutoPostBack="true" ReadOnly="true" AutoCompleteType="Disabled"
                                    OnTextChanged="txtSaleOrganization_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSaleOrganizationanization" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnSaleOrganization_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSaleOrganization" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSaleOrganizationID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblDistributionChannel" runat="server" Text="Dist. channel"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ReadOnly="true" ID="txtDistributionChannelCode"
                                    OnTextChanged="txtDistributionChannel_TextChanged" AutoCompleteType="Disabled"
                                    runat="server" AutoPostBack="true" TabIndex="7">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnDistributionChannel_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDistributionChannel" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDistributionChannelID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFromNo" Visible="true" runat="server" Text="From no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtFromNo" Visible="true" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtFromNo_TextChanged" TabIndex="8" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnFromNo" Visible="true" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnFromNo_click" TabIndex="-1" />
                            </td>
                            <td style="width: 10px">
                                <asp:Label ID="lblToNo" runat="server" Visible="true" Text="To no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtToNo" Visible="true" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtToNo_TextChanged" TabIndex="9" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnToNo" Visible="true" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnToNo_click" TabIndex="-1" />
                            </td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtFromDate" runat="server" ValidationGroup="SavingValidation" AutoPostBack="true"
                                OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Pages_TextBox_For_Date"
                                TabIndex="10" />
                            <asp:Calendar ID="calFromDate" runat="server" TabIndex="-1" SkinID="Pages_Calendar"
                                OnSelectionChanged="calFromDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceFromDate" runat="server" TargetControlID="txtFromDate"
                                PopupControlID="calFromDate" BehaviorID="FromDate" />
                        </td> --%>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="16">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtToDate" runat="server" ValidationGroup="SavingValidation" AutoPostBack="true"
                                OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Pages_TextBox_For_Date"
                                TabIndex="11" />
                            <asp:Calendar ID="calToDate" runat="server" TabIndex="-1" SkinID="Pages_Calendar"
                                OnSelectionChanged="calToDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceToDate" runat="server" TargetControlID="txtToDate"
                                PopupControlID="calToDate" BehaviorID="ToDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="16">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Pages_Combo" TabIndex="12">
                                </telerik:RadComboBox>
                                <asp:HiddenField ID="hdfUrl" runat="server" />
                                <asp:HiddenField ID="hdfConfirmMSG" runat="server" />
                            </td>
                            <td colspan="6" style="padding-right: 3%;" align="right">&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnGetDetails" runat="server" Text="Get Detail"
                                CssClass="Button" ValidationGroup="SavingValidation" OnClick="btnGetDetails_Click"
                                CommandName="GetDetail" TabIndex="13" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%-----------------------------------------------------pnl search criteria-----------------------%>
        <%---------------------------------------pnlTabStrip--------------------------------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSection3" runat="server" Text="Voucher Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <br />
            <asp:Panel ID="pnlExploreVoucherStatusDetail" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdExploreVoucherStatusDetail" runat="server" TabIndex="15"
                                SkinID="Pages_Grid_Without_Width_NoAddNewRow_Paging" OnPageIndexChanged="grdExploreVoucherStatusDetail_PageIndexChanged"
                                Height="300px" AllowMultiRowEdit="true" OnItemDataBound="grdExploreVoucherStatusDetail_ItemDataBound"
                                OnNeedDataSource="grdExploreVoucherStatusDetail_NeedDataSource"
                                OnPreRender="grdExploreVoucherStatusDetail_PreRender">
                                <MasterTableView TableLayout="Fixed">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="InvoiceNumber" ReadOnly="true" UniqueName="InvoiceNumber"
                                            HeaderText="Voucher Number" DataType="System.String" HeaderStyle-Width="100px" />
                                        <telerik:GridBoundColumn DataField="InvoiceDate" UniqueName="InvoiceDate"
                                            HeaderText="Voucher Date" DataType="System.String" HeaderStyle-Width="100px"
                                             DataFormatString="{0:dd-MM-yyyy}" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Party" ReadOnly="true" UniqueName="Party" HeaderText="Party"
                                            DataType="System.String" HeaderStyle-Width="200px" />
                                        <telerik:GridBoundColumn DataField="InvoiceAmount" UniqueName="InvoiceAmount"
                                            HeaderText="Invoice Amount" DataType="System.Decimal" HeaderStyle-Width="100px"
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" />
                                        <telerik:GridBoundColumn DataField="InvoiceCurrency" ReadOnly="true" UniqueName="InvoiceCurrency"
                                            HeaderText="Currency" DataType="System.String" HeaderStyle-Width="85px" />
                                        <telerik:GridBoundColumn DataField="InvoiceReferenceNumber" ReadOnly="true" UniqueName="InvoiceReferenceNumber"
                                            HeaderText="Ref. Entry No." DataType="System.String" HeaderStyle-Width="100px" />
                                        <telerik:GridBoundColumn DataField="InvoiceEntryDate" UniqueName="InvoiceEntryDate"
                                             DataFormatString="{0:dd-MM-yyyy}"  HeaderText="Ref. Entry Date" DataType="System.String"
                                            HeaderStyle-Width="100px" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="InvoiceStatus" ReadOnly="true" UniqueName="InvoiceStatus"
                                            HeaderText="Status" DataType="System.String" HeaderStyle-Width="60px" />
                                        <telerik:GridBoundColumn DataField="PartyType" ReadOnly="true" UniqueName="PartyType"
                                            HeaderText="Party Type" DataType="System.String" HeaderStyle-Width="10px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="OneTimeRegularID" UniqueName="OneTimeRegularID"
                                            HeaderText="OneTimeRegularID" DataType="System.Byte" HeaderStyle-Width="75px"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="OneTimeRegular" ReadOnly="true" UniqueName="OneTimeRegular"
                                            HeaderText="Party Nature" DataType="System.String" HeaderStyle-Width="80px" />
                                        <telerik:GridBoundColumn DataField="Remark" ReadOnly="true" UniqueName="Remark" HeaderText="Remark"
                                            DataType="System.String" HeaderStyle-Width="200px" />
                                        <telerik:GridBoundColumn DataField="PartyID" UniqueName="PartyID" HeaderText="PartyID"
                                            DataType="System.Int32" HeaderStyle-Width="10px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="PartyCode" ReadOnly="true" UniqueName="PartyCode"
                                            HeaderText="Party Code" DataType="System.String" HeaderStyle-Width="10px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="PartyTypeSoftwaresubcomponentID" UniqueName="PartyTypeSoftwaresubcomponentID"
                                            HeaderText="PartyTypeSoftwaresubcomponentID" Visible="false" DataType="System.Int16"
                                            HeaderStyle-Width="10px" />
                                        <telerik:GridBoundColumn DataField="InvoiceCurrencyID" UniqueName="InvoiceCurrencyID"
                                            HeaderText="InvoiceCurrencyID" Visible="false" DataType="System.Byte" HeaderStyle-Width="10px" />
                                        <telerik:GridBoundColumn DataField="InvoiceSoftwaresubCompoentID" UniqueName="InvoiceSoftwaresubCompoentID"
                                            HeaderText="InvoiceSoftwaresubCompoentID" DataType="System.Int32" Visible="false"
                                            HeaderStyle-Width="10px" />
                                        <telerik:GridBoundColumn DataField="InvoiceID" UniqueName="InvoiceID" HeaderText="InvoiceID"
                                            DataType="System.Int32" Visible="false" HeaderStyle-Width="10px" />
                                        <telerik:GridBoundColumn DataField="InvoiceReferenceID" UniqueName="InvoiceReferenceID"
                                            HeaderText="InvoiceReferenceID" DataType="System.Int32" Visible="false" HeaderStyle-Width="10px" />
                                        <telerik:GridBoundColumn DataField="InvoiceStatusID" UniqueName="InvoiceStatusID"
                                            HeaderText="InvoiceStatusID" DataType="System.String" Visible="false" HeaderStyle-Width="10px" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <ClientEvents OnRowDblClick="ViewVoucherDetail_RowClick" OnKeyPress="ViewVoucherDetail_KeyDown"
                                        OnActiveRowChanged="GetSelectedItemIndex"></ClientEvents>
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%----------------------------------------------navigation---------------------------------------------%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="55px" CommandName="Print" OnClick="btnPrint_Click" TabIndex="9" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="9" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Cancel" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%---------------------------------------------pnlMessage------------------------------------------------------%>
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
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:SqlDataSource ID="dsMainMenu" runat="server" OnInit="dsMainMenu_Init"></asp:SqlDataSource>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvBusinessProcess" runat="server" ControlToValidate="cmbBusinessProcess"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCompany" runat="server" ControlToValidate="txtCompanyCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Enabled="false">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" Enabled="false" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvWarehouse" runat="server" ControlToValidate="txtWarehouseCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Enabled="false">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvPurchasingOrg" runat="server" ControlToValidate="txtPurchasingOrgCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Visible="true" Enabled="false">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSaleOrg" runat="server" ControlToValidate="txtSaleOrganizationCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Visible="true" Enabled="false">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDistributionChannel" runat="server" ControlToValidate="txtDistributionChannelCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Visible="true" Enabled="false">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvFromDate" runat="server" ControlToValidate="dtpFromDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvToDate" runat="server" ControlToValidate="dtpToDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%-- <asp:RequiredFieldValidator ID="rqfvFromNo" runat="server" ControlToValidate="txtFromNo"
            Display="None" ErrorMessage="*" Enabled="false" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvToNo" Enabled="false" runat="server" ControlToValidate="txtToNo"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
