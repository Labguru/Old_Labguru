<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_USystemConfiguration.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_USystemConfiguration" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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
    <form id="frmUSystemConfiguration" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyPhaseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlREConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOULinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyPhaseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlREConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOULinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <%--  <telerik:AjaxUpdatedControl ControlID="cmbContacttemplate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWorkContact" UpdatePanelRenderMode="Inline" />
                   --%>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdPhaseinfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdAlertInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBankcashcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankcashcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankcash" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="grdPhaseinfo" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlreport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBankcash">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankcashcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankcash" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="grdPhaseinfo" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlreport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWHBankcashcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWHBankcashcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWHBankcash" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWHBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWHCashID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="grdPhaseinfo" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlreport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWHBankcash">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWHBankcashcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWHBankcash" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWHBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWHCashID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="grdPhaseinfo" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlreport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationunitcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyPhaseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlREConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOULinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationunit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyPhaseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlREConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOULinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWarehousecode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyPhaseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlREConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOULinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWarehouse">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyPhaseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlREConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOULinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanycode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyPhaseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlREConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOULinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompany">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationORG" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyPhaseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlREConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHRConfigurationCM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOULinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseLinkDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMMConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSDConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountConfigurationWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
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
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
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
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDistributionChannelCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDistributionChannel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDefaultWholeSalePriceListCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDefaultWholeSalePriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDefaultWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultWholeSalePriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultWholeSalePriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultWholeSalePriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDefaultRetailPriceListCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDefaultRetailPriceList">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDefaultRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultRetailPriceListCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultRetailPriceList" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultRetailPriceListID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtGroupTCD_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD_OUDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfGroupTCD_OUID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSalesTypeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalesTypeInformation_WH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdSalesTypeInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdSalesTypeInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdSalesTypeInformation_WH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdSalesTypeInformation_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnGroupTCD_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnGroupTCD_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD_OUDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfGroupTCD_OUID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPricelist_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist_OUDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPricelist_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnPricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist_OUDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCreditSaleGroupTCD_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditSaleGroupTCD_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditSaleGroupTCD_OUDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCreditSaleGroupTCD_OUID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCreditSaleGroupTCD_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCreditSaleGroupTCD_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditSaleGroupTCD_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditSaleGroupTCD_OUDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCreditSaleGroupTCD_OUID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCreditSalePricelist_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditSalePricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditSalePricelist_OUDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCreditSalePricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCreditSalePricelist_OU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCreditSalePricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditSalePricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditSalePricelist_OUDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCreditSalePricelist_OU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtGroupTCD_WH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD_WHDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfGroupTCD_WHID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnGroupTCD_WH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnGroupTCD_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD_WHDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfGroupTCD_WHID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPricelist_WH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist_WHDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPricelist_WH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnPricelist_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist_WHDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtTelephoneResCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfTelephoneResID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTelephoneResCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTelephoneRes" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnTelephoneRes" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnTelephoneRes">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfTelephoneResID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTelephoneResCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTelephoneRes" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnTelephoneRes" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtTelephoneOffCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTelephoneOffCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnTelephoneOff" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTelephoneOff" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfTelephoneOffID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnTelephoneOff">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTelephoneOffCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnTelephoneOff" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTelephoneOff" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfTelephoneOffID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtFaxCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtFaxCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnFax" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtFax" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfFaxID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnFax">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtFaxCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnFax" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtFax" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfFaxID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPackslipSignatureAuthorityCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPackslipSignatureAuthorityCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPackslipSignatureAuthority" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPackslipSignatureAuthorityID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPackslipSignatureAuthority">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnPackslipSignatureAuthority" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPackslipSignatureAuthorityCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPackslipSignatureAuthority" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPackslipSignatureAuthorityID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbWorkAddress">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbWorkAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWorkAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbContacttemplate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageSystemConfiguration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbContacttemplate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWorkContact" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOUPurchaseAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUPurchaseAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUPurchaseAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUPurchaseAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOUPurchaseAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUPurchaseAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUPurchaseAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUPurchaseAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOUSaleAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUSaleAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUSaleAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUSaleAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOUSaleAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUSaleAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUSaleAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUSaleAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWHPurchaseAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWHPurchaseAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHPurchaseAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHPurchaseAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWHPurchaseAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWHPurchaseAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHPurchaseAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHPurchaseAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWHSaleAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWHSaleAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHSaleAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHSaleAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWHSaleAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWHSaleAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHSaleAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHSaleAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllowZeroValuePurchase">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkAllowZeroValuePurchase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUPurchaseAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUPurchaseAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUPurchaseAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOUPurchaseAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllowZeroValueSale">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkAllowZeroValueSale" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUSaleAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUSaleAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOUSaleAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOUSaleAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllowZeroValuePurchase_WH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkAllowZeroValuePurchase_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWHPurchaseAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHPurchaseAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHPurchaseAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWHPurchaseAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllowZeroValueSale_WH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkAllowZeroValueSale_WH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWHSaleAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHSaleAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWHSaleAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWHSaleAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPhaseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPhase">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCMPhaseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCMPhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCMPhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCMPhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCMPhase">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCMPhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCMPhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCMPhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWeightUOMCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWeightUOMID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWeightUOMCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWeightUOM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWeightUOM">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWeightUOM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWeightUOMID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWeightUOMCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWeightUOM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupplierPhaseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSupplierPhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplierPhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplierPhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSupplierPhase">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSupplierPhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplierPhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplierPhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerPhaseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerPhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerPhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerPhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerPhase">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerPhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerPhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerPhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEmployeePhaseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEmployeePhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmployeePhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmployeePhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployeePhase">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEmployeePhaseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmployeePhaseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmployeePhase" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnReportConfigurationORG">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnReportConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOrganizationLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnSalesDistributionConfigurationORG">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnSalesDistributionConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOrganizationLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnHRConfigurationORG">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnHRConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOrganizationLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnAccountConfigurationORG">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnAccountConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOrganizationLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationORG" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnMMConfigurationOU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnMMConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOULinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnSDConfigurationOU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnSDConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOULinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnAccountConfigurationOU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnAccountConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOULinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationOU" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnMMConfigurationCM">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnMMConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyPhaseInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlREConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnSDConfigurationCM">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnSDConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyPhaseInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlREConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnREConfigurationCM">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnREConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyPhaseInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlREConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnReportConfigurationCM">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnReportConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyPhaseInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlREConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnHRConfigurationCM">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnHRConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCompanyPhaseInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlREConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReportConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHRConfigurationCM" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnMMConfigurationWH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnMMConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlWarehouseLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnSDConfigurationWH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnSDConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlWarehouseLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnAccountConfigurationWH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnAccountConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlWarehouseLinkDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMMConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSDConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAccountConfigurationWH" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPositiveStockAdjustmentValueAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPositiveStockAdjustmentValueAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentValueAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentValueAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPositiveStockAdjustmentValueAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPositiveStockAdjustmentValueAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentValueAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentValueAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtNegativeStockAdjustmentValueAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNegativeStockAdjustmentValueAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentValueAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentValueAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnNegativeStockAdjustmentValueAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNegativeStockAdjustmentValueAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentValueAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentValueAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPositiveStockAdjustmentUnitAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPositiveStockAdjustmentUnitAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentUnitAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentUnitAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPositiveStockAdjustmentUnitAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPositiveStockAdjustmentUnitAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentUnitAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentUnitAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtNegativeStockAdjustmentUnitAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNegativeStockAdjustmentUnitAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentUnitAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentUnitAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnNegativeStockAdjustmentUnitAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNegativeStockAdjustmentUnitAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentUnitAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentUnitAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllowPositiveStockAdjustmentUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkAllowPositiveStockAdjustmentUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPositiveStockAdjustmentUnitAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentUnitAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentUnitAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnPositiveStockAdjustmentUnitAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllowNegativeStockAdjustmentUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkAllowNegativeStockAdjustmentUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNegativeStockAdjustmentUnitAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentUnitAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentUnitAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnNegativeStockAdjustmentUnitAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllowPositiveStockAdjustmentValue">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkAllowPositiveStockAdjustmentValue" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPositiveStockAdjustmentValueAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentValueAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPositiveStockAdjustmentValueAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnPositiveStockAdjustmentValueAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllowNegativeStockAdjustmentValue">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkAllowNegativeStockAdjustmentValue" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNegativeStockAdjustmentValueAuthorizationGroupID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentValueAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNegativeStockAdjustmentValueAuthorizationGroupDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnNegativeStockAdjustmentValueAuthorizationGroupCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="SYSTEM CONFIGURATION" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Admin_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <telerik:RadTabStrip ID="rdTabSystemConfiguration" runat="server" SkinID="Pages_RadTabStrip"
                Width="90%" MultiPageID="rdMulPageSystemConfiguration">
                <Tabs>
                    <telerik:RadTab Text="Organization" PageViewID="pgvOrganization" TabIndex="2">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Company" PageViewID="pgvCompany" TabIndex="6" Selected="True">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Organization Unit" PageViewID="pgvOrganizationUnit" TabIndex="29">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Warehouse" PageViewID="pgvWarehouse" TabIndex="36" Visible="false">
                    </telerik:RadTab>
                    <%--<telerik:RadTab Text="Computer Wise Configuration" PageViewID="pgvComputerWiseConfiguration"
                        TabIndex="36">
                    </telerik:RadTab>--%>
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rdMulPageSystemConfiguration" runat="server" Height="460px"
                Width="90%" SkinID="Pages_MultiPage" SelectedIndex="1">
                <telerik:RadPageView ID="pgvOrganization" runat="server">
                    <asp:Panel ID="pnlReportinfo" runat="server">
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
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnReportConfigurationORG" Text="Report configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnReportConfigurationORG_Click"></asp:LinkButton>
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnSalesDistributionConfigurationORG" Text="SD configuration"
                                        runat="server" CssClass="Operation_Button" OnClick="lnkbtnSalesDistributionConfigurationORG_Click"></asp:LinkButton>
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnHRConfigurationORG" Text="HR configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnHRConfigurationORG_Click" Visible="false"></asp:LinkButton>
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnAccountConfigurationORG" Text="Account configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnAccountConfigurationORG_Click" Visible="false"></asp:LinkButton>
                                </td>
                                <%--<td colspan="2">
                                    <asp:Button ID="btnReportConfiguration" Text="Report configuration" runat="server"
                                        CssClass="Button" />
                                </td>
                                <td colspan="2">
                                    <asp:Button ID="btnSalesDistributionConfiguration" Text="Sales distribution configuration"
                                        runat="server" CssClass="Button" />
                                </td>
                                <td colspan="2">
                                    <asp:Button ID="btnHRConfiguration" Text="HR configuration" runat="server" CssClass="Button" />
                                </td>
                                <td colspan="2">
                                    <asp:Button ID="btnAccountConfiguration" Text="Account configuration" runat="server"
                                        CssClass="Button" />
                                </td>--%>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlOrganizationLinkDetail" runat="server">
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblHeader_Head1" runat="server" Text="" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlReportConfigurationORG" runat="server">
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
                                <td colspan="2">
                                    <asp:Label ID="lblgroupinfolevel" runat="server" Text="Represent group info upto level"></asp:Label>
                                </td>
                                <td align="left">
                                    <telerik:RadNumericTextBox ID="txtGroupinfolevel" runat="server" SkinID="Pages_Tiny_TextBox"
                                        DataType="System.Byte" TabIndex="3" MinValue="1" MaxValue="8" EnabledStyle-HorizontalAlign="Right">
                                        <NumberFormat DecimalDigits="0" AllowRounding="true" />
                                    </telerik:RadNumericTextBox>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSDConfigurationORG" runat="server">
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
                                    <asp:Label ID="lblCustomerName" runat="server" Text="Default customer name"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCustomername" runat="server" TabIndex="4"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlHRConfigurationORG" runat="server">
                        <div class="Control_Holder_Head">
                            <div class="Control_Holder">
                                <telerik:RadTabStrip ID="rdTabHRConfig" runat="server" SkinID="Pages_RadTabStrip"
                                    MultiPageID="rdMulPageHRConfiguration">
                                    <Tabs>
                                        <telerik:RadTab Text="Basic Information" PageViewID="pgvBasicInformation" TabIndex="1"
                                            Selected="True">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Alert Information" PageViewID="pgvAlertInfo" TabIndex="3">
                                        </telerik:RadTab>
                                    </Tabs>
                                </telerik:RadTabStrip>
                                <telerik:RadMultiPage ID="rdMulPageHRConfiguration" runat="server" Height="280px"
                                    SkinID="Pages_MultiPage" SelectedIndex="0">
                                    <telerik:RadPageView ID="pgvBasicInformation" runat="server">
                                        <asp:Panel runat="server">
                                            <table runat="server">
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
                                                        <asp:Label ID="lblDaysAllowed" runat="server" Text="Stamp valid for"></asp:Label>
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                        <telerik:RadNumericTextBox ID="txtStampvalidduration" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                                            DataType="System.Byte" TabIndex="2" MinValue="1" MaxValue="255" EnabledStyle-HorizontalAlign="Right">
                                                            <NumberFormat DecimalDigits="0" AllowRounding="true" />
                                                        </telerik:RadNumericTextBox>
                                                        &nbsp;&nbsp;
                                                        <asp:Label ID="Label3" runat="server" Text="Days"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="pgvAlertInfo" runat="server">
                                        <%-- <h3 class="trigger">
                                            <a>
                                                <asp:Label ID="lblAlertInformation" runat="server" Text="Alert Information" SkinID="SectionHeaderLabel"
                                                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                                        &nbsp;--%>
                                        <telerik:RadGrid ID="grdAlertInformation" runat="server" OnPreRender="grdAlertInformation_PreRender"
                                            OnNeedDataSource="grdAlertInformation_NeedDataSource" OnItemCreated="grdAlertInformation_ItemCreated"
                                            OnItemDataBound="grdAlertInformation_ItemDataBound" OnItemCommand="grdAlertInformation_ItemCommand"
                                            ClientSettings-Scrolling-SaveScrollPosition="false" SkinID="Pages_Grid_Without_Height"
                                            Height="278px">
                                            <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                                                <CommandItemTemplate>
                                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                        TabIndex="4" onkeydown="AddNewRow(grdAlertInformation)">
                                                    </asp:LinkButton>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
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
                                                    <telerik:GridNumericColumn DataField="ReminderConfigID" UniqueName="ReminderConfigID"
                                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                                    <telerik:GridNumericColumn DataField="IdentificationUserDefineTypeID" UniqueName="IdentificationUserDefineTypeID#"
                                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                                    <telerik:GridBoundColumn DataField="IdentificationUserDefineTypeCode" UniqueName="IdentificationUserDefineTypeCode@"
                                                        HeaderText="Identification Code" HeaderStyle-Width="140px" DataType="System.String"
                                                        ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Bold="true" />
                                                    <telerik:GridBoundColumn DataField="IdentificationUserDefineType" UniqueName="IdentificationUserDefineType$"
                                                        HeaderText="Identification" HeaderStyle-Width="170px" DataType="System.String"
                                                        ItemStyle-HorizontalAlign="Left" />
                                                    <telerik:GridNumericColumn DataField="AlertDays" UniqueName="AlertDays#" HeaderText="Alert Days"
                                                        NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Right" />
                                                    <telerik:GridCheckBoxColumn DataField="ConsiderForValidation" UniqueName="ConsiderForValidation" HeaderText="Consider For Validation"
                                                        DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                                        ItemStyle-VerticalAlign="Middle">
                                                    </telerik:GridCheckBoxColumn>
                                                    <telerik:GridBoundColumn DataField="Createdby" HeaderText="Created by" DataType="System.String"
                                                        UniqueName="CreatedBy" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                    <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                                        UniqueName="CreationDate" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                    <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" DataType="System.String"
                                                        UniqueName="ModifyBy" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                    <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                        DataType="System.DateTime" UniqueName="ModificationDate" ReadOnly="true" HeaderStyle-Width="150px"
                                                        HeaderStyle-Font-Italic="true" />
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </telerik:RadPageView>
                                </telerik:RadMultiPage>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAccountConfigurationORG" runat="server">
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
                                <td colspan="3">
                                    <asp:Label ID="lblPhaseCode" runat="server" Text="Use this phase for organization financial report consolidation"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPhaseCode" runat="server" AutoPostBack="true"
                                        OnTextChanged="txtPhaseCode_TextChanged" TabIndex="5" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnPhase" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnPhase_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtPhase" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfPhaseID" runat="server" />
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkBankcashinjv" runat="server" Text="Bank/Cash account available in jv" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                    <telerik:RadGrid ID="grdPhaseinfo" runat="server" OnPreRender="grdPhaseInformation_PreRender"
                                        OnNeedDataSource="grdPhaseInformation_NeedDataSource" OnItemCreated="grdPhaseInformation_ItemCreated"
                                        OnItemDataBound="grdPhaseInformation_ItemDataBound" OnItemCommand="grdPhaseInformation_ItemCommand"
                                        ClientSettings-Scrolling-SaveScrollPosition="false" SkinID="Pages_Grid_Without_Height"
                                        Height="220px" Visible="false">
                                        <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                                            <CommandItemTemplate>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    TabIndex="5" onkeydown="AddNewRow(grdPhaseinfo)">
                                                </asp:LinkButton>
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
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
                                                <telerik:GridNumericColumn DataField="PhaseID" HeaderText="PhaseID" UniqueName="PhaseID"
                                                    DataType="System.Int32" Visible="false" />
                                                <telerik:GridNumericColumn DataField="Fromphase" UniqueName="Fromphase#" HeaderText="From Phase"
                                                    DataType="System.Int16" ItemStyle-HorizontalAlign="Right" />
                                                <telerik:GridNumericColumn DataField="Tophase" UniqueName="Tophase" HeaderText="To Phase"
                                                    DataType="System.Int16" ItemStyle-HorizontalAlign="Right" ReadOnly="true" />
                                                <telerik:GridBoundColumn DataField="Createdby" HeaderText="Created by" DataType="System.String"
                                                    UniqueName="CreatedBy" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                                    UniqueName="CreationDate" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" DataType="System.String"
                                                    UniqueName="ModifyBy" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                    DataType="System.DateTime" UniqueName="ModificationDate" ReadOnly="true" HeaderStyle-Width="150px"
                                                    HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvCompany" runat="server">
                    <asp:Panel ID="pnlCompany" runat="server">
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
                                <td class="TD1_1">
                                </td>
                                <td class="TD1_1">
                                </td>
                                <td class="TD1_7">
                                </td>
                                <td class="TD1_8">
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblCompanycode" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCompanycode" runat="server" AutoPostBack="true"
                                        OnTextChanged="txtCompanycode_TextChanged" TabIndex="7" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnCompany" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnCompany_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtCompany" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfCompanyID" runat="server" />
                                    <asp:HiddenField ID="hdfNatureOfBusinessID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                            </tr>
                            <tr>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnMMConfigurationCM" Text="MM configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnMMConfigurationCM_Click" visible="false"/>
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnSDConfigurationCM" Text="SD configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnSDConfigurationCM_Click" />
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnREConfigurationCM" Text="RE configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnREConfigurationCM_Click" visible="false"/>
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnReportConfigurationCM" Text="Report configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnReportConfigurationCM_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnHRConfigurationCM" Text="HR configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnHRConfigurationCM_Click" visible="false"/>
                                </td>
                            </tr>
                            <%--<td colspan="2">
                                    <asp:Button ID="btnMMConfiguration" Text="MM configuration" runat="server" CssClass="Button" />
                                </td>
                                <td colspan="2">
                                    <asp:Button ID="AccountConfiguration" Text="Account configuration" runat="server"
                                        CssClass="Button" />
                                </td>
                                <td colspan="2">
                                    <asp:Button ID="SDConfiguration" Text="SD configuration" runat="server" CssClass="Button" />
                                </td>
                                <td colspan="2">
                                    <asp:Button ID="btnREConfiguration" Text="RE configuration" runat="server" CssClass="Button" />
                                </td>--%>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlCompanyLinkDetail" runat="server">
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblHeader_Head2" runat="server" Text="" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCompanyPhaseInformation" runat="server">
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
                                <td colspan="3">
                                    <asp:Label ID="lblCMPhaseCode" runat="server" Text="Use this phase for generating voucher searching list"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCMPhaseCode" runat="server" AutoPostBack="true"
                                        OnTextChanged="txtCMPhaseCode_TextChanged" TabIndex="14" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnCMPhase" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnCMPhase_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtCMPhase" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfCMPhaseID" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlMMConfigurationCM" runat="server">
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
                                <td colspan="3">
                                    <asp:Label ID="lblSupplierPhaseCode" runat="server" Text="Use this phase for supplier statement"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtSupplierPhaseCode" runat="server"
                                        AutoPostBack="true" OnTextChanged="txtSupplierPhaseCode_TextChanged" TabIndex="14"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnSupplierPhase" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnSupplierPhase_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtSupplierPhase" runat="server" SkinID="Pages_Text_ReadOnly"
                                        TabIndex="-1" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfSupplierPhaseID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowPositiveStockAdjustmentUnit" runat="server" Text="Allow +ve stock adjustment unit"
                                        AutoPostBack="true" OnCheckedChanged="chkAllowPositiveStockAdjustmentUnit_CheckedChanged"
                                        TabIndex="37" />
                                </td>
                                <td>
                                    <asp:Label ID="lblPositiveStockAdjustmentUnitAuthorizationGroup" runat="server" Text="Authorization group">
                                    </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtPositiveStockAdjustmentUnitAuthorizationGroupCode" runat="server"
                                        SkinID="Pages_Text_Mid" OnTextChanged="txtPositiveStockAdjustmentUnitAuthorizationGroupCode_TextChanged"
                                        AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="38">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnPositiveStockAdjustmentUnitAuthorizationGroupCode" runat="server"
                                        ImageUrl="../Image/Component_Search.png" OnClick="imgbtnPositiveStockAdjustmentUnitAuthorizationGroupCode_Click"
                                        TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtPositiveStockAdjustmentUnitAuthorizationGroupDescription"
                                        runat="server" SkinID="Pages_Text_ReadOnly" AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfPositiveStockAdjustmentUnitAuthorizationGroupID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowNegativeStockAdjustmentUnit" runat="server" Text="Allow -ve stock adjustment unit"
                                        AutoPostBack="true" OnCheckedChanged="chkAllowNegativeStockAdjustmentUnit_CheckedChanged"
                                        TabIndex="37" />
                                </td>
                                <td>
                                    <asp:Label ID="lblNegativeStockAdjustmentUnitAuthorizationGroup" runat="server" Text="Authorization group">
                                    </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtNegativeStockAdjustmentUnitAuthorizationGroupCode" runat="server"
                                        SkinID="Pages_Text_Mid" OnTextChanged="txtNegativeStockAdjustmentUnitAuthorizationGroupCode_TextChanged"
                                        AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="38">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnNegativeStockAdjustmentUnitAuthorizationGroupCode" runat="server"
                                        ImageUrl="../Image/Component_Search.png" OnClick="imgbtnNegativeStockAdjustmentUnitAuthorizationGroupCode_Click"
                                        TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtNegativeStockAdjustmentUnitAuthorizationGroupDescription"
                                        runat="server" SkinID="Pages_Text_ReadOnly" AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfNegativeStockAdjustmentUnitAuthorizationGroupID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowPositiveStockAdjustmentValue" runat="server" Text="Allow +ve stock adjustment Value"
                                        AutoPostBack="true" OnCheckedChanged="chkAllowPositiveStockAdjustmentValue_CheckedChanged"
                                        TabIndex="37" />
                                </td>
                                <td>
                                    <asp:Label ID="lblPositiveStockAdjustmentValueAuthorizationGroup" runat="server"
                                        Text="Authorization group">
                                    </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtPositiveStockAdjustmentValueAuthorizationGroupCode" runat="server"
                                        SkinID="Pages_Text_Mid" OnTextChanged="txtPositiveStockAdjustmentValueAuthorizationGroupCode_TextChanged"
                                        AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="38">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnPositiveStockAdjustmentValueAuthorizationGroupCode" runat="server"
                                        ImageUrl="../Image/Component_Search.png" OnClick="imgbtnPositiveStockAdjustmentValueAuthorizationGroupCode_Click"
                                        TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtPositiveStockAdjustmentValueAuthorizationGroupDescription"
                                        runat="server" SkinID="Pages_Text_ReadOnly" AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfPositiveStockAdjustmentValueAuthorizationGroupID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowNegativeStockAdjustmentValue" runat="server" Text="Allow -ve stock adjustment Value"
                                        AutoPostBack="true" OnCheckedChanged="chkAllowNegativeStockAdjustmentValue_CheckedChanged"
                                        TabIndex="37" />
                                </td>
                                <td>
                                    <asp:Label ID="lblNegativeStockAdjustmentValueAuthorizationGroup" runat="server"
                                        Text="Authorization group">
                                    </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtNegativeStockAdjustmentValueAuthorizationGroupCode" runat="server"
                                        SkinID="Pages_Text_Mid" OnTextChanged="txtNegativeStockAdjustmentValueAuthorizationGroupCode_TextChanged"
                                        AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="38">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnNegativeStockAdjustmentValueAuthorizationGroupCode" runat="server"
                                        ImageUrl="../Image/Component_Search.png" OnClick="imgbtnNegativeStockAdjustmentValueAuthorizationGroupCode_Click"
                                        TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtNegativeStockAdjustmentValueAuthorizationGroupDescription"
                                        runat="server" SkinID="Pages_Text_ReadOnly" AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfNegativeStockAdjustmentValueAuthorizationGroupID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblConsider" runat="server" Text="Consider"></asp:Label>
                                </td>
                                <td colspan="3">
                                    <telerik:RadNumericTextBox ID="txtConsiderMonthsSaleInformation" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                        TabIndex="27" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="0">
                                    </telerik:RadNumericTextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblMonthsSale" runat="server" Text="month(s) sale information for item reorder report"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowPurchaseReturnWithoutReference" runat="server" Text="Allow purchase return without reference"
                                        TabIndex="8" />
                                </td>
                                <td colspan="3">
                                    <asp:CheckBox ID="chkAllowSaleReturnWithoutReference" runat="server" Text="Allow sale return without reference"
                                        TabIndex="11" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="lblPaymentreceiptinstrumentexpiry" runat="server" Text="Payment / receipt instrument expiry"></asp:Label>
                                </td>
                                <td align="left" colspan="2">
                                    <telerik:RadNumericTextBox ID="txtPaymentreceiptinstrumentexp" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                        DataType="System.Byte" TabIndex="10" MinValue="1" MaxValue="255" EnabledStyle-HorizontalAlign="Right">
                                        <NumberFormat DecimalDigits="0" AllowRounding="true" />
                                    </telerik:RadNumericTextBox>
                                    <asp:Label ID="lblMonths" runat="server" Text="Month(s)"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowSaleReturnInDifferentOU" runat="server" Text="Allow sale return in diff. OU"
                                        TabIndex="9" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <%--</div>--%>
                    <asp:Panel ID="pnlSDConfigurationCM" runat="server">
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
                                <td colspan="3">
                                    <asp:Label ID="lblCustomerPhaseCode" runat="server" Text="Use this phase for customer statement"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCustomerPhaseCode" runat="server"
                                        AutoPostBack="true" OnTextChanged="txtCustomerPhaseCode_TextChanged" TabIndex="14"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnCustomerPhase" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnCustomerPhase_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtCustomerPhase" runat="server" SkinID="Pages_Text_ReadOnly"
                                        TabIndex="-1" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfCustomerPhaseID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkIgnoreZeroCreditLimit" runat="server" Text="Ignore zero credit limit"
                                        TabIndex="19" />
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkDeductPenaltyOnSaleReturn" runat="server" Text="Deduct penalty on sale return"
                                        TabIndex="20" />
                                </td>
                                <td colspan="2">
                                    <asp:Label ID="lblADHOCItemCommission" runat="server" Text="Adhoc item Comm. in % "></asp:Label>
                                </td>
                                <td colspan="2" align="left">
                                    <telerik:RadNumericTextBox ID="txtADHOCItemCommission" runat="server" SkinID="Pages_Text_Mid"
                                        TabIndex="21" MinValue="0" MaxLength="20" MaxValue="922337203685477.00" NumberFormat-DecimalDigits="4"
                                        NumberFormat-KeepNotRoundedValue="true" NumberFormat-KeepTrailingZerosOnFocus="true"
                                        EnabledStyle-HorizontalAlign="Right">
                                    </telerik:RadNumericTextBox>
                                </td>
                            </tr>
                        </table>
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="Label4" runat="server" Text="Default Pricing Information" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="PnlItemPricelist" runat="server">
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
                                                <asp:Label ID="lblSaleOrganization" runat="server" Text="Sales org."></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtSaleOrganizationCode" SkinID="Pages_Text_Mid" TabIndex="32"
                                                    runat="server" AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtSaleOrganization_TextChanged">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnSaleOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnSaleOrganization_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtSaleOrganization" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfSaleOrganizationID" runat="server" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDistributionChannel" runat="server" Text="Dist. channel"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDistributionChannelCode" AutoCompleteType="Disabled"
                                                    runat="server" AutoPostBack="true" OnTextChanged="txtDistributionChannel_TextChanged"
                                                    TabIndex="33">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnDistributionChannel_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtDistributionChannel" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfDistributionChannel" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDefaultWholeSalePriceList" runat="server" Text="Default wholesale price list"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDefaultWholeSalePriceListCode"
                                                    runat="server" AutoCompleteType="Disabled" AutoPostBack="True" OnTextChanged="txtDefaultWholeSalePriceListCode_TextChanged"
                                                    TabIndex="34">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnDefaultWholeSalePriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnDefaultWholeSalePriceList_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtDefaultWholeSalePriceList" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfDefaultWholeSalePriceListID" runat="server" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDefaultRetailPriceList" runat="server" Text="Default retail price list"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDefaultRetailPriceListCode" runat="server"
                                                    AutoCompleteType="Disabled" AutoPostBack="True" OnTextChanged="txtDefaultRetailPriceListCode_TextChanged"
                                                    TabIndex="35">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnDefaultRetailPriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnDefaultRetailPriceList_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtDefaultRetailPriceList" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfDefaultRetailPriceListID" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="Label2" runat="server" Text="Report Setting" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlPackslipReportSetting" runat="server">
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
                                            <td colspan="3">
                                                <asp:Label ID="lblPackSlipSignatureAuthority" runat="server" Text="Packslip signature authority"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtPackslipSignatureAuthorityCode" runat="server" SkinID="Pages_Text_Mid"
                                                    AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtPackslipSignatureAuthority_TextChanged"
                                                    TabIndex="36">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnPackslipSignatureAuthority" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnPackslipSignatureAuthority_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtPackslipSignatureAuthority" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfPackslipSignatureAuthorityID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="3">
                                                <asp:Label ID="lblWeightUOM" runat="server" Text="Weight UOM"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtWeightUOMCode" runat="server" SkinID="Pages_Text_Mid"
                                                    AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtWeightUOM_TextChanged"
                                                    TabIndex="36">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnWeightUOM" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnWeightUOM_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtWeightUOM" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfWeightUOMID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top">
                                                <asp:Label ID="lblItemRelatedRemark" runat="server" Text="Item related remark"></asp:Label>
                                            </td>
                                            <td colspan="5">
                                                <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtItemRelatedRemark" runat="server"
                                                    AutoPostBack="true" TabIndex="37" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                            </td>
                                            <td>
                                            </td>
                                            <td>
                                            </td>
                                            <%--<td colspan="3">
                                    <asp:CheckBox ID="chkShowDateInOtherLanguage" runat="server" Text="For real estate show date in arabic format."
                                        TabIndex="13" />
                                </td>--%>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlREConfigurationCM" runat="server">
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1_2">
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
                                <td colspan="1">
                                    <asp:Label ID="lblNoOfDaysForCollection" runat="server" Text="No. of days for collection"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtCollectiondays" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                        TabIndex="15" EnabledStyle-HorizontalAlign="Right" DataType="System.Byte" MinValue="0"
                                        MaxValue="255">
                                        <NumberFormat DecimalDigits="0" AllowRounding="true" />
                                    </telerik:RadNumericTextBox>
                                    <asp:Label ID="lbldays" runat="server" Text="day(s)"></asp:Label>
                                </td>
                                <td colspan="3">
                                    <asp:CheckBox ID="chkShowDateInOtherLanguage" runat="server" Text="For real estate show date in arabic format."
                                        TabIndex="13" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlReportConfigurationCM" runat="server">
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
                                <td colspan="2">
                                    <asp:CheckBox ID="Chkprptheader" runat="server" Text="Print report header on each page"
                                        TabIndex="16" />
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="Chkprptcompany" runat="server" Text="Print company information on each page"
                                        TabIndex="17" />
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkIncludeDeactiveInfoInReport" runat="server" Text="Include deactive info. in report"
                                        TabIndex="18" />
                                </td>
                                <td>
                                    <asp:Label ID="lblZoomlevel" runat="server" Text="Zoom level"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtZoomlevel" runat="server" SkinID="Pages_Text_Mid"
                                        MinValue="25" MaxValue="400" NumberFormat-DecimalDigits="0" EnabledStyle-HorizontalAlign="Right"
                                        TabIndex="19">
                                    </telerik:RadNumericTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top">
                                    <asp:Label ID="lblInvoicePrint" runat="server" Text="Invoice print"></asp:Label>
                                </td>
                                <td colspan="5">
                                    <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtInvoicePrint" runat="server"
                                        AutoPostBack="true" TabIndex="20" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                </td>
                                <td>
                                </td>
                                <%--<td colspan="3">
                                    <asp:CheckBox ID="chkShowDateInOtherLanguage" runat="server" Text="For real estate show date in arabic format."
                                        TabIndex="13" />
                                </td>--%>
                            </tr>
                        </table>
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblSectionHeader3" runat="server" Text="Report option" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlreport" runat="server">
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
                                                <asp:Label ID="lblContacttemplate" runat="server" Text="Contact template"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbContacttemplate" runat="server" SkinID="Pages_Combo"
                                                    TabIndex="22" HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbContacttemplate_SelectedIndexChanged"
                                                    AutoPostBack="true">
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblContactCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblContactDescription" runat="server" Text='<%# Eval("Description")%>'
                                                                        Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtWorkContact" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTelephoneRes" runat="server" Text="Telephone (Res.)"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTelephoneResCode" runat="server"
                                                    AutoPostBack="true" OnTextChanged="txtTelephoneResCode_TextChanged" TabIndex="23"
                                                    AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnTelephoneRes" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnTelephoneRes_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtTelephoneRes" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfTelephoneResID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAddressTemplate" runat="server" Text="Address template"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbWorkAddress" runat="server" SkinID="Pages_Combo" TabIndex="24"
                                                    HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbWorkAddress_SelectedIndexChanged"
                                                    AutoPostBack="true">
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtWorkAddress" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTelephoneOff" runat="server" Text="Telephone (Off.)"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTelephoneOffCode" runat="server"
                                                    AutoPostBack="true" OnTextChanged="txtTelephoneOffCode_TextChanged" TabIndex="25"
                                                    AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnTelephoneOff" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnTelephoneOff_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtTelephoneOff" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfTelephoneOffID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblFax" runat="server" Text="Fax"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtFaxCode" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="true"
                                                    AutoCompleteType="Disabled" OnTextChanged="txtFaxCode_TextChanged" TabIndex="26">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnFax" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnFax_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtFax" runat="server" SkinID="pages_Text_ReadOnly" TabIndex="-1"
                                                    AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfFaxID" runat="server" />
                                            </td>
                                            <%--<td>
                                                <asp:Label ID="lblPackSlipSignatureAuthority" runat="server" Text="Packslip signature authority"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtPackslipSignatureAuthorityCode" runat="server" SkinID="Admin_Text_Mid"
                                                    AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtPackslipSignatureAuthority_TextChanged"
                                                    TabIndex="15">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnPackslipSignatureAuthority" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnPackslipSignatureAuthority_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtPackslipSignatureAuthority" runat="server" SkinID="Admin_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfPackslipSignatureAuthorityID" runat="server" />
                                            </td>--%>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlHRConfigurationCM" runat="server">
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
                                <td colspan="3">
                                    <asp:Label ID="lblEmployeePhaseCode" runat="server" Text="Use this phase for employee statement"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtEmployeePhaseCode" runat="server"
                                        AutoPostBack="true" OnTextChanged="txtEmployeePhaseCode_TextChanged" TabIndex="14"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnEmployeePhase" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnEmployeePhase_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtEmployeePhase" runat="server" SkinID="Pages_Text_ReadOnly"
                                        TabIndex="-1" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfEmployeePhaseID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblDeductionRate" runat="server" Text="Deduction rate"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtDeductionRate" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                        TabIndex="16" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="0">
                                    </telerik:RadNumericTextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lbltimes" runat="server" Text="times"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblOverTimeRate" runat="server" Text="Overtime Rate"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtOverTimeRate" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                        TabIndex="17" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="0">
                                    </telerik:RadNumericTextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lbltimes1" runat="server" Text="times"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblAbsentDeduction" runat="server" Text="Absent deduction"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtAbsentDeduction" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                        TabIndex="18" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="0">
                                    </telerik:RadNumericTextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lbltimes2" runat="server" Text="times"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvOrganizationUnit" runat="server">
                    <asp:Panel ID="pnlOrganizationUnit" runat="server">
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
                                    <asp:Label ID="lblOrganizationunitcode" runat="server" Text="Org. unit"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationunitcode" runat="server"
                                        AutoPostBack="true" OnTextChanged="txtOrganizationunitcode_TextChanged" TabIndex="36"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnOrganizationunit" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnOrganizationunit_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtOrganizationunit" runat="server" SkinID="Pages_Text_ReadOnly"
                                        TabIndex="-1" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnMMConfigurationOU" Text="MM configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnMMConfigurationOU_Click" visible="false"/>
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnSDConfigurationOU" Text="SD configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnSDConfigurationOU_Click" />
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnAccountConfigurationOU" Text="Account configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnAccountConfigurationOU_Click" visible="false"/>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlOULinkDetail" runat="server">
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblHeader_Head3" runat="server" Text="" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlMMConfigurationOU" runat="server">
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
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowZeroValuePurchase" runat="server" Text="Allow zero value purchase"
                                        AutoPostBack="true" OnCheckedChanged="chkAllowZeroValuePurchase_CheckedChanged"
                                        TabIndex="37" />
                                </td>
                                <td>
                                    <asp:Label ID="lblOUPurchaseAuthorizationGroup" runat="server" Text="Authorization group">
                                    </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtOUPurchaseAuthorizationGroupCode" runat="server" SkinID="Pages_Text_Mid"
                                        OnTextChanged="txtOUPurchaseAuthorizationGroupCode_TextChanged" AutoPostBack="true"
                                        AutoCompleteType="Disabled" TabIndex="38">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnOUPurchaseAuthorizationGroupCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnOUPurchaseAuthorizationGroupCode_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtOUPurchaseAuthorizationGroupDescription" runat="server"
                                        SkinID="Pages_Text_ReadOnly" AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfOUPurchaseAuthorizationGroupID" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSDConfigurationOU" runat="server">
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
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowZeroValueSale" runat="server" Text="Allow zero value sale"
                                        AutoPostBack="true" OnCheckedChanged="chkAllowZeroValueSale_CheckedChanged" TabIndex="39" />
                                </td>
                                <td>
                                    <asp:Label ID="lblOUSaleAuthorizationGroup" runat="server" Text="Authorization group">
                                    </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtOUSaleAuthorizationGroupCode" runat="server" SkinID="Pages_Text_Mid"
                                        OnTextChanged="txtOUSaleAuthorizationGroupCode_TextChanged" AutoPostBack="true"
                                        AutoCompleteType="Disabled" TabIndex="40">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnOUSaleAuthorizationGroupCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnOUSaleAuthorizationGroupCode_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtOUSaleAuthorizationGroupDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                        AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfOUSaleAuthorizationGroupID" runat="server" />
                                </td>
                            </tr>
                        </table>
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblSectionHeader4" runat="server" Text="Sales Type Configuration"
                                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlOUSalesTypeInformation" runat="server">
                                    <table class="PanelTable">
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdSalesTypeInformation" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
                                                    Height="250px" AllowMultiRowEdit="true" OnPreRender="grdSalesTypeInformation_PreRender"
                                                    OnNeedDataSource="grdSalesTypeInformation_NeedDataSource" OnItemCreated="grdSalesTypeInformation_ItemCreated"
                                                    OnItemDataBound="grdSalesTypeInformation_ItemDataBound" TabIndex="47">
                                                    <MasterTableView EditMode="InPlace">
                                                        <Columns>
                                                            <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" DataType="System.Boolean"
                                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdSalesTypeInformation_ToggleRowSelection"
                                                                        Checked='<%# Eval("select")%>' AutoPostBack="True" />
                                                                </ItemTemplate>
                                                                <HeaderTemplate>
                                                                    <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdSalesTypeInformation_ToggleSelectedState"
                                                                        AutoPostBack="True" />
                                                                </HeaderTemplate>
                                                            </telerik:GridTemplateColumn>
                                                            <telerik:GridNumericColumn DataField="SoftwareSubComponentID" UniqueName="SoftwareSubComponentID"
                                                                NumericType="Number" Visible="false" DataType="System.Int16" />
                                                            <telerik:GridBoundColumn DataField="SoftwareSubComponent" UniqueName="SoftwareSubComponent"
                                                                HeaderText="Transaction Type" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true"
                                                                DataType="System.String" />
                                                            <telerik:GridNumericColumn DataField="SalesTypeID" UniqueName="SalesTypeID" Visible="false"
                                                                DataType="System.Int32" NumericType="Number" />
                                                            <telerik:GridBoundColumn DataField="SalesTypeCode" UniqueName="SalesTypeCode@" HeaderText="Sales Type Code"
                                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.String" />
                                                            <telerik:GridBoundColumn DataField="SalesType" UniqueName="SalesType$" HeaderText="Sales Type"
                                                                HeaderStyle-Width="250px" DataType="System.String" />
                                                            <telerik:GridBoundColumn DataField="SalesType1" UniqueName="SalesType1" HeaderText="Sales Type (Org. Lang.)"
                                                                ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" DataType="System.String" />
                                                            <telerik:GridCheckBoxColumn DataField="IsFixed" HeaderText="Is Fixed" HeaderStyle-Width="75px"
                                                                Visible="false" UniqueName="IsFixed" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                                        </Columns>
                                                    </MasterTableView>
                                                </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAccountConfigurationOU" runat="server">
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblScreenInformation3" runat="server" Text="Cash Sale / Cash Sale Return Information"
                                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlDirectSaleInformation" runat="server">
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
                                                <asp:Label ID="lblReceiptmode" runat="server" Text="Receipt route"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbReceiptmode" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                                    OnSelectedIndexChanged="cmbReceiptmode_SelectedIndexChanged" TabIndex="35">
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblReceipttype" runat="server" Text="Receipt mode"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbReceipttype" runat="server" SkinID="Pages_Combo" TabIndex="41">
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblBankcash" runat="server" Text="Bank / cash"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtBankcashcode" runat="server" AutoPostBack="true"
                                                    OnTextChanged="txtBankcashcode_TextChanged" TabIndex="42" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnBankcash" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnBankcash_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtBankcash" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfBankID" runat="server" />
                                                <asp:HiddenField ID="hdfCashID" runat="server" />
                                            </td>
                                            <td colspan="2">
                                                <asp:CheckBox ID="chkIsFixed_OU" runat="server" Text="Is fixed  (For bank/cash)"
                                                    TabIndex="38" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGroupTCD_OU" runat="server" Text="Default group tcd"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtGroupTCD_OU" runat="server" OnTextChanged="txtGroupTCD_OU_TextChanged"
                                                    AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="43">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnGroupTCD_OU" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnGroupTCD_OU_Click" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtGroupTCD_OUDescription" runat="server" SkinID="Pages_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfGroupTCD_OUID" runat="server" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPricelist_OU" runat="server" Text="Default pricelist"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtPricelist_OU" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="True"
                                                    OnTextChanged="txtPricelist_OU_TextChanged" TabIndex="44">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnPricelist_OU" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnPricelist_OU_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtPricelist_OUDesc" runat="server" SkinID="Pages_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfPricelist_OU" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="Label5" runat="server" Text="Credit Sale Information" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlCreditSaleInformation_OU" runat="server">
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
                                                <asp:Label ID="lblCreditSaleGroupTCD_OU" runat="server" Text="Default group tcd"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCreditSaleGroupTCD_OU" runat="server"
                                                    OnTextChanged="txtCreditSaleGroupTCD_OU_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                                    TabIndex="45">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnCreditSaleGroupTCD_OU" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnCreditSaleGroupTCD_OU_Click" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtCreditSaleGroupTCD_OUDescription" runat="server" SkinID="Pages_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfCreditSaleGroupTCD_OUID" runat="server" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCreditSalePricelist_OU" runat="server" Text="Default pricelist"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtCreditSalePricelist_OU" runat="server" SkinID="Pages_Text_Mid"
                                                    AutoPostBack="True" OnTextChanged="txtCreditSalePricelist_OU_TextChanged" TabIndex="46">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnCreditSalePricelist_OU" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnCreditSalePricelist_OU_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtCreditSalePricelist_OUDesc" runat="server" SkinID="Pages_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfCreditSalePricelist_OU" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                    </asp:Panel>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvWarehouse" runat="server">
                    <asp:Panel ID="pnlWarehouse" runat="server">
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
                                    <asp:Label ID="lblWarehousecode" runat="server" Text="Warehouse"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtWarehousecode" runat="server"
                                        AutoPostBack="true" OnTextChanged="txtWarehouseCode_TextChanged" TabIndex="48"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnWarehouse" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnWarehouseCode_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtWarehouse" runat="server" SkinID="Pages_Text_ReadOnly"
                                        TabIndex="-1" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfWarehouseID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnMMConfigurationWH" Text="MM configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnMMConfigurationWH_Click" />
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnSDConfigurationWH" Text="SD configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnSDConfigurationWH_Click" />
                                </td>
                                <td colspan="2">
                                    <asp:LinkButton ID="lnkbtnAccountConfigurationWH" Text="Account configuration" runat="server"
                                        CssClass="Operation_Button" OnClick="lnkbtnAccountConfigurationWH_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlWarehouseLinkDetail" runat="server">
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblHeader_Head4" runat="server" Text="" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlMMConfigurationWH" runat="server">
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
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowZeroValuePurchase_WH" runat="server" Text="Allow zero value purchase"
                                        AutoPostBack="true" OnCheckedChanged="chkAllowZeroValuePurchase_WH_CheckedChanged"
                                        TabIndex="49" />
                                </td>
                                <td>
                                    <asp:Label ID="lblWHPurchaseAuthorizationGroup" runat="server" Text="Authorization group">
                                    </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtWHPurchaseAuthorizationGroupCode" runat="server" SkinID="Pages_Text_Mid"
                                        OnTextChanged="txtWHPurchaseAuthorizationGroupCode_TextChanged" AutoPostBack="true"
                                        AutoCompleteType="Disabled" TabIndex="50">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnWHPurchaseAuthorizationGroupCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnWHPurchaseAuthorizationGroupCode_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtWHPurchaseAuthorizationGroupDescription" runat="server"
                                        SkinID="Pages_Text_ReadOnly" AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfWHPurchaseAuthorizationGroupID" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSDConfigurationWH" runat="server">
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
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowZeroValueSale_WH" runat="server" Text="Allow zero value sale"
                                        AutoPostBack="true" OnCheckedChanged="chkAllowZeroValueSale_WH_CheckedChanged"
                                        TabIndex="51" />
                                </td>
                                <td>
                                    <asp:Label ID="lblWHSaleAuthorizationGroup" runat="server" Text="Authorization group">
                                    </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtWHSaleAuthorizationGroupCode" runat="server" SkinID="Pages_Text_Mid"
                                        OnTextChanged="txtWHSaleAuthorizationGroupCode_TextChanged" AutoPostBack="true"
                                        AutoCompleteType="Disabled" TabIndex="52">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnWHSaleAuthorizationGroupCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnWHSaleAuthorizationGroupCode_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtWHSaleAuthorizationGroupDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                        AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfWHSaleAuthorizationGroupID" runat="server" />
                                </td>
                            </tr>
                        </table>
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="Label1" runat="server" Text="Sales Type Configuration" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="Panel2" runat="server">
                                    <table class="PanelTable">
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdSalesTypeInformation_WH" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
                                                    Height="250px" AllowMultiRowEdit="true" OnPreRender="grdSalesTypeInformation_WH_PreRender"
                                                    OnNeedDataSource="grdSalesTypeInformation_WH_NeedDataSource" OnItemCreated="grdSalesTypeInformation_WH_ItemCreated"
                                                    OnItemDataBound="grdSalesTypeInformation_WH_ItemDataBound" TabIndex="47">
                                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="None">
                                                        <Columns>
                                                            <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" DataType="System.Boolean"
                                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdSalesTypeInformation_WH_ToggleRowSelection"
                                                                        Checked='<%# Eval("select")%>' AutoPostBack="True" />
                                                                </ItemTemplate>
                                                                <HeaderTemplate>
                                                                    <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdSalesTypeInformation_WH_ToggleSelectedState"
                                                                        AutoPostBack="True" />
                                                                </HeaderTemplate>
                                                            </telerik:GridTemplateColumn>
                                                            <telerik:GridNumericColumn DataField="SoftwareSubComponentID" UniqueName="SoftwareSubComponentID"
                                                                NumericType="Number" Visible="false" DataType="System.Int16" />
                                                            <telerik:GridBoundColumn DataField="SoftwareSubComponent" UniqueName="SoftwareSubComponent"
                                                                HeaderText="Transaction Type" ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true"
                                                                DataType="System.String" />
                                                            <telerik:GridNumericColumn DataField="SalesTypeID" UniqueName="SalesTypeID" Visible="false"
                                                                DataType="System.Int32" NumericType="Number" />
                                                            <telerik:GridBoundColumn DataField="SalesTypeCode" UniqueName="SalesTypeCode@" HeaderText="Sales Type Code"
                                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.String" />
                                                            <telerik:GridBoundColumn DataField="SalesType" UniqueName="SalesType$" HeaderText="Sales Type"
                                                                HeaderStyle-Width="250px" DataType="System.String" />
                                                            <telerik:GridBoundColumn DataField="SalesType1" UniqueName="SalesType1" HeaderText="Sales Type (Org. Lang.)"
                                                                ReadOnly="true" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" DataType="System.String" />
                                                        </Columns>
                                                    </MasterTableView>
                                                </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAccountConfigurationWH" runat="server">
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblScreenInformation4" runat="server" Text="Cash Sale / Cash Sale Return Information"
                                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlDirectSaleInformation_Warehouse" runat="server">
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
                                                <asp:Label ID="lblReceiptmode_Warehouse" runat="server" Text="Receipt route"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbWHReceiptmode" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                                    OnSelectedIndexChanged="cmbWHReceiptmode_SelectedIndexChanged" TabIndex="53">
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblReceipttype_Warehouse" runat="server" Text="Receipt mode"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbWHReceipttype" runat="server" SkinID="Pages_Combo" TabIndex="54">
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblBankcash_Warehouse" runat="server" Text="Bank / cash"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtWHBankcashcode" runat="server"
                                                    AutoPostBack="true" OnTextChanged="txtWHBankcashcode_TextChanged" TabIndex="55"
                                                    AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnWHBankcash" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnWHBankcash_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtWHBankcash" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfWHBankID" runat="server" />
                                                <asp:HiddenField ID="hdfWHCashID" runat="server" />
                                            </td>
                                            <td colspan="2">
                                                <asp:CheckBox ID="chkIsFixed_WH" runat="server" Text="Is fixed  (For bank/cash)"
                                                    TabIndex="56" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGroupTCD_WH" runat="server" Text="Default group tcd"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtGroupTCD_WH" runat="server" OnTextChanged="txtGroupTCD_WH_TextChanged"
                                                    AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="57">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnGroupTCD_WH" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnGroupTCD_WH_Click" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtGroupTCD_WHDescription" runat="server" SkinID="Pages_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfGroupTCD_WHID" runat="server" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPricelist_WH" runat="server" Text="Default pricelist"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtPricelist_WH" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="True"
                                                    OnTextChanged="txtPricelist_WH_TextChanged" TabIndex="58">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnPricelist_WH" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnPricelist_WH_Click" TabIndex="-1" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtPricelist_WHDesc" runat="server" SkinID="Pages_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfPricelist_WH" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                    </asp:Panel>
                </telerik:RadPageView>
                <telerik:RadPageView ID="RadPageView2" runat="server">
                    <telerik:RadGrid ID="RadGrid1" runat="server" OnPreRender="grdPhaseInformation_PreRender"
                        OnNeedDataSource="grdPhaseInformation_NeedDataSource" OnItemCreated="grdPhaseInformation_ItemCreated"
                        OnItemDataBound="grdPhaseInformation_ItemDataBound" OnItemCommand="grdPhaseInformation_ItemCommand"
                        ClientSettings-Scrolling-SaveScrollPosition="false" SkinID="Pages_Grid_Without_Height_Max_Width"
                        Height="300px">
                        <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    TabIndex="3" onkeydown="AddNewRow(grdPhaseinfo)">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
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
                                <telerik:GridNumericColumn DataField="PhaseID" HeaderText="PhaseID" UniqueName="PhaseID"
                                    DataType="System.Int32" Visible="false" />
                                <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                    DataType="System.Int32" Visible="false" />
                                <telerik:GridNumericColumn DataField="Fromphase" UniqueName="Fromphase#" HeaderText="From Phase"
                                    DataType="System.Int16" ItemStyle-HorizontalAlign="Right" />
                                <telerik:GridNumericColumn DataField="Tophase" UniqueName="Tophase" HeaderText="To Phase"
                                    DataType="System.Int16" ItemStyle-HorizontalAlign="Right" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="Createdby" HeaderText="Created by" DataType="System.String"
                                    UniqueName="CreatedBy" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                    UniqueName="CreationDate" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" DataType="System.String"
                                    UniqueName="ModifyBy" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    DataType="System.DateTime" UniqueName="ModificationDate" ReadOnly="true" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
                <%--<telerik:RadPageView ID="pgvComputerWiseConfiguration" runat="server">
                    <asp:Panel ID="pnlComputerWiseConfiguration" runat="server">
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
                                <td class="TD1_1">
                                </td>
                                <td class="TD1_1">
                                </td>
                                <td class="TD1_7">
                                </td>
                                <td class="TD1_8">
                                </td>
                            </tr>
                            <tr>
                            
                            </tr>
                        </table>
                    </asp:Panel>
                </telerik:RadPageView>--%>
            </telerik:RadMultiPage>
            <%--</telerik:RadPageView> </telerik:RadMultiPage>--%>
        </div>
    </div>
    <%--<div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">--%>
    <asp:Panel ID="pnlAdditionalInformation" runat="server" Visible="false">
        <table class="PanelTable" border="0">
            <tr>
                <td class="TD5">
                </td>
                <td class="TD5">
                </td>
                <td class="TD5">
                </td>
                <td class="TD5">
                </td>
                <td class="TD5">
                </td>
                <td class="TD5">
                </td>
            </tr>
            <tr>
                <td>
                    <asp:LinkButton ID="lnkSDConfiguration" runat="server" Text="SD Configuration" CssClass="Operation_Button"
                        TabIndex="59"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton ID="lnkHrConfiguration" runat="server" Text="HR Configuration" CssClass="Operation_Button"
                        TabIndex="60" Visible="false">
                    </asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton ID="lnkMMConfiguraion" runat="server" Text="MM Configuration" CssClass="Operation_Button"
                        TabIndex="61" Visible="false"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton ID="lnkAdminConfiguration" runat="server" Text="Admin Configuration"
                        CssClass="Operation_Button" TabIndex="62" Visible="false"></asp:LinkButton>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <%--</div>
    </div>--%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="63" />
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
                            SkinID="Metacube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCompany" runat="server" ControlToValidate="txtCompanycode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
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
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
     <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="HiddenField1" runat="server" />
    </form>
</body>
</html>
