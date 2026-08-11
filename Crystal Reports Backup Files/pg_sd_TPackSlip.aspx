<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_TPackSlip.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_TPackSlip" Theme="MetaCubeSkin" StylesheetTheme="SalesDistributionSkin" %>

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
    <form id="frmTPackSlip" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdPackSlipDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbRefDocType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbRefDocType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblDocumentNoFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDocumentNoFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDocumentFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfFromRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblDocumentNoTO" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDocumentNoTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDocumentTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfToRefDocID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtDocumentDateFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDocumentDateTo" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCustomerType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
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
            <telerik:AjaxSetting AjaxControlID="imgbtnPackSlipNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPackSlipNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDocumentFrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDocumentNoFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfFromRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtDocumentDateFrom" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDocumentNoFrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDocumentNoFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfFromRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtDocumentDateFrom" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDocumentTo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDocumentNoTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfToRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtDocumentDateTo" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDocumentNoTo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDocumentNoTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfToRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtDocumentDateTo" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSODesc" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblPackSlipNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPackSlipNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSODesc" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblPackSlipNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPackSlipNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSODesc" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannelID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSOcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSOcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesOrganizationCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSODesc" UpdatePanelRenderMode="Inline" />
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
            <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblPackSlipNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPackSlipNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerBranch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCurrency">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbBillingAddress">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbBillingAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnBillingAddressDetail" UpdatePanelRenderMode="Inline" />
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
            <telerik:AjaxSetting AjaxControlID="chkSameAsBillingAdd">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="chkSameAsBillingAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbDeliveryAdd" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnDeliveryAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkShowDetailInfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="chkShowDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReversalNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPackSlipDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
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
            <telerik:AjaxSetting AjaxControlID="txtBankCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBankCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBank" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBank">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnBank" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBank" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtManufacturerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtManufacturerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtManufacturer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfManufacturerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnManufacturer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnManufacturer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtManufacturerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtManufacturer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfManufacturerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDocumentDateTo">
                <UpdatedControls>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDocumentDateFrom">
                <UpdatedControls>
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="PACK SLIP"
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
                    <asp:Label ID="Label3" Height="16px" runat="server" Text="/"></asp:Label>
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
                    <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" TabIndex="-1" Visible="false" />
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
        <asp:Panel ID="pnlHeader" runat="server">
            <div class="Control_Holder">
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
                            <asp:Label ID="lblOrganizatonUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox TabIndex="1" ID="txtOrganizationUnitCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnitCode_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox TabIndex="-1" ID="txtOrganizationUnit" runat="server" SkinID="SalesDistribution_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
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
                            <asp:HiddenField ID="hdfNumberingID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingSystem" runat="server" Width="225px" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSalesOrganization" runat="server" Text="Sales org." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalesOrganizationCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtSalesOrganizationCode_TextChanged" TabIndex="3"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSOcode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSOcode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSODesc" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSoID" runat="server" />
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
                            <asp:Label ID="lblPackSlipNumber" runat="server" Text="Packslip no." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtPackSlipNumber" runat="server"
                                TabIndex="5" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPackSlipNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPackSlipNumber_click" TabIndex="-1" />
                        </td>
                        <td>
                            <asp:Label ID="lblPackSlipDate" runat="server" Text="Packslip date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="txtPackSlipDate" runat="server"
                                TabIndex="6">
                            </telerik:RadDatePicker>
                            <asp:HiddenField ID="hdfPackSlipNumber" runat="server" />
                        </td>--%>
                        <asp:HiddenField ID="hdfPackSlipNumber" runat="server" />
                       <%-- <td class="calendar">
                            <asp:TextBox ID="txtPackSlipDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="6" />
                            <asp:Calendar ID="calPackSlipDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calPackSlipDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pcePackSlipDate" runat="server" TargetControlID="txtPackSlipDate"
                                PopupControlID="calPackSlipDate" BehaviorID="PackSlipDate" />
                        </td>--%>
                        <td>
                        <telerik:RadDatePicker ID="dtpPackSlipDate" runat="server" SkinID="SalesDistribution_DTP" TabIndex="6">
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
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtReferenceEntryNumber"
                                runat="server" TabIndex="8" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" SkinID="RequiredField" Text="Entry date"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="txtEntryDate" runat="server"
                                TabIndex="9">
                            </telerik:RadDatePicker>
                        </td>--%>
                        <%--<td class="calendar">
                            <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="9" />
                            <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="SalesDistribution_DTP" TabIndex="9">
                            </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblCarrier" runat="server" Text="Carrier info."></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtCarrier" runat="server"
                                TabIndex="10" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lbldetail" runat="server" Text="Packing info."></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtPackingInfo" runat="server"
                                TabIndex="11" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid_WithoutWidth" ID="txtRemark"
                                runat="server" TabIndex="12" AutoCompleteType="Disabled" Width="92.5%">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
    </div>
    <%-- <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label2" runat="server" Text="Customer Information" SkinID="SectionHeaderLabel"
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
                                TabIndex="11">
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
                                TabIndex="12">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerName" runat="server" Text="Customer name"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtCustomerName" runat="server"
                                TabIndex="13">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerBranch" runat="server" Text="Customer branch" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerBranchCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtCustomerBranchCode_TextChanged" AutoCompleteType="Disabled"
                                TabIndex="14">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomerBranch_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerBranch" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerBranchID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblContactPerson" runat="server" Text="Contact person"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtContactPerson" runat="server"
                                TabIndex="15">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>--%>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label2" runat="server" Text="Customer Information" SkinID="SectionHeaderLabel"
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
                                TabIndex="13">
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
                                TabIndex="14">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerName" runat="server" Text="Customer name"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtCustomerName" runat="server"
                                TabIndex="15">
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
                                AutoPostBack="true" OnTextChanged="txtCustomerBranchCode_TextChanged" AutoCompleteType="Disabled"
                                TabIndex="16">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomerBranch_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerBranch" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerBranchID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblContactPerson" runat="server" Text="Contact person"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="SalesDistribution_Text" ID="txtContactPerson" runat="server"
                                TabIndex="17">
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
                                DropDownWidth="350%" TabIndex="18">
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
                                CssClass="Button_Small" TabIndex="19" />
                        </td>
                        <td colspan="2">
                            <asp:CheckBox ID="chkSameAsBillingAdd" Visible="false" runat="server" Text="Delivery add. same as billing add."
                                AutoPostBack="true" OnCheckedChanged="chkSameAsBillingAdd_CheckedChanged" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustDeliveryAdd" Visible="false" runat="server" Text="Cust. delivery add."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbDeliveryAdd" Visible="false" runat="server" AutoPostBack="true"
                                SkinID="SalesDistribution_Combo" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                DropDownWidth="350%" OnSelectedIndexChanged="cmbDeliveryAdd_SelectedIndexChanged"
                                TabIndex="20">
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
                                Text=".." CssClass="Button_Small" TabIndex="21" />
                        </td>
                    </tr>
                    <%--<tr>
                        <td>
                            <asp:Label ID="lblCustRefDocType" runat="server" Text="Cust. ref. doc. type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCustRefDocType" runat="server" SkinID="SalesDistribution_Combo"
                                AutoPostBack="true" TabIndex="26">
                            </telerik:RadComboBox>
                            <%--OnSelectedIndexChanged="cmbCustRefDocType_SelectedIndexChanged" 
                        </td>
                        <td>
                            <asp:Label ID="lblCustRefDocNo" runat="server" Text="Cust. ref. doc. no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Remark_SingleLine_Without_Width" ID="txtCustRefDocNo"
                                runat="server" TabIndex="27" Width="80%">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCustRefDocDate" runat="server" Text="Cust. ref. doc. dt."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpCustRefDocDate" runat="server"
                                TabIndex="28">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblCustRefDocDetail" runat="server" Text="Cust. ref. doc. detail"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Remark_SingleLine_Without_Width"
                                ID="txtCustRefDocDetail" runat="server" Width="80%" TabIndex="29">
                            </telerik:RadTextBox>
                        </td>
                    </tr>--%>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Reference Document Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSearchCriteria" runat="server">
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
                            <asp:Label ID="lblRefDocType" runat="server" Text="Ref. doc. type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbRefDocType" runat="server" SkinID="SalesDistribution_Combo"
                                TabIndex="22" OnSelectedIndexChanged="cmbRefDocType_SelectedIndexChanged" AutoPostBack="true">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="SalesDistribution_Combo"
                                EnableLoadOnDemand="false" HighlightTemplatedItems="true" DropDownWidth="230px"
                                TabIndex="23" OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged" AutoPostBack="true">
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
                            <asp:Label ID="lblDocumentNoFrom" runat="server" Text="Doc. no. from"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtDocumentNoFrom" runat="server"
                                OnTextChanged="txtDocumentNoFrom_TextChanged" AutoPostBack="true" TabIndex="24"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDocumentFrom" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDocumentFrom_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfFromRefDocID" runat="server" />
                            <asp:HiddenField ID="hdfRefDocReferenceID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblDocumentNoTO" runat="server" Text="Doc. no. to"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtDocumentNoTo" runat="server"
                                OnTextChanged="txtDocumentNoTo_TextChanged" AutoPostBack="true" TabIndex="25"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDocumentTo" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDocumentTo_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfToRefDocID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDocumentDateFrom" runat="server" Text="Doc. date from"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="txtDocumentDateFrom" runat="server"
                                TabIndex="26">
                            </telerik:RadDatePicker>
                        </td>--%>
                       <%-- <td class="calendar">
                            <asp:TextBox ID="txtDocumentDateFrom" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="26" />
                            <asp:Calendar ID="calDocumentDateFrom" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calDocumentDateFrom_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceDocumentDateFrom" runat="server" TargetControlID="txtDocumentDateFrom"
                                PopupControlID="calDocumentDateFrom" BehaviorID="DocumentDateFrom" />
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpDocumentDateFrom" runat="server" SkinID="SalesDistribution_DTP" TabIndex="26">
                            </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblDocumentDateTo" runat="server" Text="Doc. date to"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="txtDocumentDateTo" runat="server"
                                TabIndex="27">
                            </telerik:RadDatePicker>
                        </td>--%>
                        <%--<td class="calendar">
                            <asp:TextBox ID="txtDocumentDateTo" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="27" />
                            <asp:Calendar ID="calDocumentDateTo" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calDocumentDateTo_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceDocumentDateTo" runat="server" TargetControlID="txtDocumentDateTo"
                                PopupControlID="calDocumentDateTo" BehaviorID="DocumentDateTo" />
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpDocumentDateTo" runat="server" SkinID="SalesDistribution_DTP" TabIndex="27">
                            </telerik:RadDatePicker>
                            </td>
                        <td colspan="2">
                        </td>
                        <td colspan="2" style="padding-right: 3.5%;" align="right">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get detail" CssClass="Button"
                                OnClick="btnGetDetail_Click" TabIndex="28" ValidationGroup="GetDetailValidation" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Document Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:CheckBox ID="chkShowDetailInfo" Text="Show Detail Information" runat="server"
                            AutoPostBack="true" OnCheckedChanged="chkShowDetailInfo_CheckedChanged" TabIndex="29" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdPackSlipDetail" runat="server" SkinID="SalesDistribution_Grid_Without_Height_NoAddRow_WithUpdate_Delete"
                            OnPreRender="grdPackSlipDetail_PreRender" OnNeedDataSource="grdPackSlipDetail_NeedDataSource"
                            OnItemCreated="grdPackSlipDetail_ItemCreated" OnItemDataBound="grdPackSlipDetail_ItemDataBound"
                            ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdPackSlipDetail_ItemCommand"
                            OnCustomAggregate="grdPackSlipDetail_CustomAggregate" ShowFooter="true" Height="260px"
                            TabIndex="30">
                            <MasterTableView CommandItemDisplay="None">
                                <%--<CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                        onkeydown="AddNewRow(grdPackSlipDetail)" TabIndex="-1">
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
                                        HeaderText="Sr. No" ReadOnly="true" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />--%>
                                    <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                                        DataType="System.Int16" HeaderStyle-Width="75px" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="PackSlipDetailID" UniqueName="PackSlipDetailID"
                                        HeaderText="PackSlipDetailID" DataType="System.Int32" HeaderStyle-Width="150px"
                                        NumericType="Number" Visible="false" ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="PackSlipID" UniqueName="PackSlipID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID$"
                                        HeaderText="RefDocSoftwareSubComponentID" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="RefDocInvoiceNo" UniqueName="RefDocInvoiceNo"
                                        HeaderText="Ref. Doc. No." HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                    <%--<telerik:GridDateTimeColumn DataField="RefDocInvoiceDate" UniqueName="RefDocInvoiceDate"
                                        HeaderText="Ref. Doc. Date" HeaderStyle-Width="100px"  DataFormatString="{0:dd-MM-yyyy}" 
                                        DataType="System.DateTime" HeaderStyle-Font-Italic="true" />--%>
                                    <telerik:GridBoundColumn DataField="RefDocInvoiceDate" UniqueName="RefDocInvoiceDate"
                                        HeaderText="Ref. Doc. Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" />
                                    <%--<telerik:GridTemplateColumn HeaderText="Ref. Doc. Date" DataField="RefDocInvoiceDate"
                                        UniqueName="RefDocInvoiceDate" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" HeaderStyle-Font-Italic="true">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRefDocInvoiceDate" runat="server" SkinID="SalesDistribution_TextBox_For_Date"
                                                Style="border: none;" Text='<%# Eval("RefDocInvoiceDate")%>'>
                                            </asp:TextBox>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:PopupControlExtender ID="pceRefDocInvoiceDate" runat="server" PopupControlID="pnlRefDocInvoiceDate"
                                                TargetControlID="txtRefDocInvoiceDate" BehaviorID="RefDocInvoiceDate">
                                            </asp:PopupControlExtender>
                                            <asp:TextBox ID="txtRefDocInvoiceDate" runat="server" MaxLength="10" SkinID="SalesDistribution_TextBox_For_Date"
                                                Text='<%# Eval("RefDocInvoiceDate")%>' OnTextChanged="txtRefDocInvoiceDate_TextChanged"
                                                AutoPostBack="true">
                                            </asp:TextBox>
                                            <asp:Panel ID="pnlRefDocInvoiceDate" runat="server" Style="display: none">
                                                <table>
                                                    <tr>
                                                        <td class="calendar">
                                                            <asp:Calendar ID="calRefDocInvoiceDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                                                OnSelectionChanged="calRefDocInvoiceDate_SelectionChanged" OnVisibleMonthChanged="calRefDocInvoiceDate_VisibleMonthChanged">
                                                            </asp:Calendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                    <telerik:GridDropDownColumn DataField="ItemNatureID" UniqueName="ItemNatureID#" HeaderText="Item Nature"
                                        DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsItemType" ListTextField="Description"
                                        ListValueField="ItemNatureID" HeaderStyle-Font-Italic="true">
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="ItemNature" UniqueName="ItemNature$" HeaderText="Item Nature"
                                        HeaderStyle-Width="50px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" HeaderText="ItemID"
                                        HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="Item Code"
                                        DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" DataType="System.String"
                                        ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Item1" UniqueName="Item1" HeaderText="Adhoc Item (Org. Lang.)"
                                        DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="250px"
                                        Visible="false" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="FromSO" UniqueName="FromSO" HeaderText="From SO"
                                        HeaderStyle-Width="75px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Boolean" />
                                    <telerik:GridBoundColumn DataField="CustomerPONo" UniqueName="CustomerPONo" HeaderText="P.O. No."
                                        HeaderStyle-Width="250px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="CustomerPONo1" UniqueName="CustomerPONo1" HeaderText="P.O. No.(Org. lang.)"
                                        HeaderStyle-Width="250px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" />
                                    <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID#" Visible="false"
                                        HeaderStyle-Width="100px" DataType="System.Int32" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                                        HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM" HeaderText="UOM" HeaderStyle-Width="200px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                    <telerik:GridCheckBoxColumn DataField="DecimalAllowed" UniqueName="DecimalAllowed"
                                        DataType="System.Boolean" Visible="false">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridNumericColumn DataField="ClassManagementID" UniqueName="ClassManagementID"
                                        DataType="System.Int32" HeaderText="Class Management ID" HeaderStyle-Width="100px"
                                        Visible="false" />
                                    <telerik:GridTemplateColumn UniqueName="ItemAttribute" HeaderStyle-Width="100px"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="lnkbtnAttribute" runat="server" Text="Attribute" /></EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <%--<telerik:GridNumericColumn DataField="ShippingUnits" UniqueName="ShippingUnits" HeaderText="Ref Doc. Units"
                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Italic="true" FooterStyle-HorizontalAlign="Right"
                                        DataType="System.Decimal" HeaderStyle-Width="100px" />--%>
                                    <telerik:GridBoundColumn DataField="ShippingUnits" UniqueName="ShippingUnits" HeaderText="Ref Doc. Units"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Italic="true"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="100px" />
                                    <%--<telerik:GridNumericColumn DataField="PackSlipUnits" UniqueName="PackSlipUnits#"
                                        HeaderText="Pack Slip Units" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right"
                                        FooterStyle-HorizontalAlign="Right" DataType="System.Decimal" HeaderStyle-Width="100px"
                                        Aggregate="Custom" FooterText="Total : " />--%>
                                    <telerik:GridBoundColumn DataField="PackSlipUnits" UniqueName="PackSlipUnits#" HeaderText="Pack Slip Units"
                                        DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" Aggregate="Custom"
                                        FooterText="Total : " FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"
                                        FooterStyle-VerticalAlign="Top" />
                                    <%--<telerik:GridNumericColumn DataField="PendingUnits" UniqueName="PendingUnits" HeaderText="Pending Units"
                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Italic="true" FooterStyle-HorizontalAlign="Right"
                                        DataType="System.Decimal" HeaderStyle-Width="100px" />--%>
                                    <telerik:GridBoundColumn DataField="PendingUnits" UniqueName="PendingUnits" HeaderText="Pending Units"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Italic="true"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="100px" />
                                    <%--<telerik:GridNumericColumn DataField="PackWTInKG" UniqueName="PackWTInKG#"
                                        HeaderText="Pack Weight In KG" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right"
                                        FooterStyle-HorizontalAlign="Right" DataType="System.Decimal" HeaderStyle-Width="150px" />
                                    <%--<telerik:GridDateTimeColumn DataField="RequiredDate" UniqueName="RequiredDate" HeaderText="Required Date"
                                        HeaderStyle-Width="150px"  DataFormatString="{0:dd-MM-yyyy}"  DataType="System.DateTime" />--%>
                                    <telerik:GridNumericColumn DataField="BaseUOMRate" UniqueName="BaseUOMRate" HeaderText="BaseUOMRate"
                                        DataType="System.Decimal" NumericType="Number" Visible="false" />
                                    <%--<telerik:GridNumericColumn DataField="AdhocRate" UniqueName="AdhocRate" HeaderText="Adhoc Rate"
                                        DataType="System.Decimal" HeaderStyle-Width="100px" NumericType="Number" Visible="true"
                                        ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" HeaderStyle-Font-Bold="false" />--%>
                                    <telerik:GridBoundColumn DataField="AdhocRate" UniqueName="AdhocRate" HeaderText="Adhoc Rate"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="100px" />
                                    <telerik:GridNumericColumn DataField="Cost" UniqueName="Cost" HeaderText="Cost" HeaderStyle-Width="150px"
                                        ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                                        NumericType="Number" HeaderStyle-Font-Italic="true" Visible="false" />
                                    <%--<telerik:GridNumericColumn DataField="NoOfCartonOrBags" UniqueName="NoOfCartonOrBags"
                                        HeaderText="No. Of CRTN/BGS" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" NumericType="Number"
                                        Visible="false" />--%>
                                    <telerik:GridBoundColumn DataField="NoOfCartonOrBags" UniqueName="NoOfCartonOrBags" HeaderText="No. Of CRTN/BGS"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Italic="true"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="150px" Visible="false" />
                                    <%--<telerik:GridNumericColumn DataField="Weight" UniqueName="Weight" HeaderText="Weight"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" NumericType="Number" Visible="false" />--%>
                                    <telerik:GridBoundColumn DataField="Weight" UniqueName="Weight" HeaderText="Weight"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Italic="true"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="150px" Visible="false" />
                                    <%--<telerik:GridNumericColumn DataField="NetWeight" UniqueName="NetWeight" HeaderText="Net Weight"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" NumericType="Number" Visible="false" />--%>
                                    <telerik:GridBoundColumn DataField="NetWeight" UniqueName="NetWeight" HeaderText="Net Weight"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Italic="true"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="150px" Visible="false" />
                                    <%--<telerik:GridNumericColumn DataField="GrossWeight" UniqueName="GrossWeight" HeaderText="Gross Weight"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" NumericType="Number" Visible="false" />--%>
                                    <telerik:GridBoundColumn DataField="GrossWeight" UniqueName="GrossWeight" HeaderText="Gross Weight"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" HeaderStyle-Font-Italic="true"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="150px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                                        HeaderText="Org.Unit Code" HeaderStyle-Width="100px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit$$"
                                        HeaderText="Org. Unit" HeaderStyle-Width="200px" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="WarehouseID" UniqueName="WarehouseID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="WarehouseCode" UniqueName="WarehouseCode@" HeaderText="Warehouse Code"
                                        HeaderStyle-Width="100px" DataType="System.String" Visible="false"/>
                                    <telerik:GridBoundColumn DataField="Warehouse" UniqueName="Warehouse$$" HeaderText="Warehouse"
                                        HeaderStyle-Width="200px" DataType="System.String" HeaderStyle-Font-Italic="true" Visible="false"/>
                                    <telerik:GridNumericColumn DataField="StorageLocationID" UniqueName="StorageLocationID#"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="StorageLocationCode" UniqueName="StorageLocationCode@"
                                        HeaderText="Storage Location Code" HeaderStyle-Width="150px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="StorageLocation" UniqueName="StorageLocation$$"
                                        HeaderText="Storage Location" HeaderStyle-Width="250px" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="CustomerBranchID" UniqueName="CustomerBranchID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="CustomerBranchCode" UniqueName="CustomerBranchCode@"
                                        HeaderText="Customer Branch Code" HeaderStyle-Width="150px" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CustomerBranch" UniqueName="CustomerBranch$$"
                                        HeaderText="Customer Branch" HeaderStyle-Width="250px" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridDropDownColumn DataField="StockTypeID" UniqueName="StockTypeID#" HeaderText="Stock Type"
                                        DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockType" ListTextField="Description"
                                        ListValueField="stocktypeid">
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="StockType" UniqueName="StockType" HeaderText="StockType"
                                        HeaderStyle-Width="50px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDropDownColumn DataField="StockSubTypeID" UniqueName="StockSubTypeID#"
                                        HeaderText="Stock Sub Type" DataType="System.Byte" HeaderStyle-Width="120px"
                                        DataSourceID="dsStockSubType" ListTextField="Description" ListValueField="StockSubTypeID">
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="StockSubType" UniqueName="StockSubType" HeaderText="StockSubType"
                                        HeaderStyle-Width="50px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDropDownColumn DataField="StockStatusID" UniqueName="StockStatusID#"
                                        HeaderText="Stock Status" DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockStatusID"
                                        ListTextField="Description" ListValueField="StockStatusID">
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="StockStatus"
                                        HeaderStyle-Width="50px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="RefDocExchangeRate" UniqueName="RefDocExchangeRate"
                                        Visible="false" NumericType="Number" DataType="System.Decimal" />
                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        HeaderStyle-Width="500px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org. Lang.)"
                                        HeaderStyle-Width="500px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                         ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                         ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblOtherInfo" runat="server" Text="Other Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlOtherInfo" runat="server">
                <table class="PanelTable_1" border="0" width="100%">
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
                            <asp:Label ID="lblVesselNo" runat="server" Text="Vessel no."></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtVesselNo" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="31">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPlaceOrPortOfLoading" runat="server" Text="Place/port of loading"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtPlaceOrPortOfLoading" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="32">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPortOfDestination" runat="server" Text="Port of destination"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtPortOfDestination" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="33">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblFinalDestination" runat="server" Text="Final destination"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtFinalDestination" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="34">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblTypesOfGoods" runat="server" Text="Types of goods"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtTypesOfGoods" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="35">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblBankInfo" runat="server" Text="Bank"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtBankCode" AutoCompleteType="Disabled"
                                runat="server" AutoPostBack="true" OnTextChanged="txtBank_TextChanged" TabIndex="36">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnBank" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnBank_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBank" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfBankID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblManufacturer" runat="server" Text="Manufacturer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtManufacturerCode"
                                AutoCompleteType="Disabled" runat="server" AutoPostBack="true" OnTextChanged="txtManufacturer_TextChanged"
                                TabIndex="36">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnManufacturer" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnManufacturer_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtManufacturer" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfManufacturerID" runat="server" />
                        </td>
                        <td colspan="2">
                            <asp:CheckBox runat="server" ID="chkShipperAsManufacturer" Text="Shipper as Manufacturer"
                                TabIndex="36" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblReversalInfo" runat="server" Text="Reversal Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReversalInfo" runat="server">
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
                            <asp:Label ID="lblReversalNumber" runat="server" Text="Reversal number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReversalNumber" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoPostBack="True" OnTextChanged="txtReversalNumber_TextChanged" TabIndex="37">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnReversalNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnReversalNumber_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfRevarsalPackSlipID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker ID="txtReversalDate" runat="server" SkinID="SalesDistribution_DTP"
                                TabIndex="38">
                            </telerik:RadDatePicker>
                        </td>--%>
                       <%-- <td class="calendar">
                            <asp:TextBox ID="txtReversalDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="38" />
                            <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                PopupControlID="calReversalDate" BehaviorID="ReversalDate" />
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpReversalDate" runat="server" SkinID="SalesDistribution_DTP" TabIndex="38">
                            </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="SalesDistribution_Text"
                                TabIndex="39" Width="92.5%">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNetAmount" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1" Visible="false">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
<%--    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader4" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlAdditionalInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 20%">
                            <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                TabIndex="40" CssClass="Operation_Button"></asp:LinkButton>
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
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="49">
                    </asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="SalesDistribution_Tiny_TextBox_For_RecordCount"
                        TabIndex="50" OnTextChanged="txtRecord_TextChanged" AutoPostBack="true">
                    </telerik:RadTextBox>
                    <%--<asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="51"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="52"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <telerik:RadComboBox SkinID="SalesDistribution_Combo_Without_Width" EnableEmbeddedSkins="false"
                        ID="cmbReportType" TabIndex="-1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbReportType_SelectedIndexChanged">
                    </telerik:RadComboBox>
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="41" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="42" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="43" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="44" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="45" Visible="false" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="46" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize"
                        TabIndex="47" OnClick="btnSaveAndAuthorize_Click" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="48" OnClick="btnLanguage_Click" />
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
                        <asp:ValidationSummary ID="vSummaryGetDetail" runat="server" ValidationGroup="GetDetailValidation"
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
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        InitialBehaviors="Maximize" Behaviors="None" OnClientShow="ClientShow" Modal="true"
        VisibleStatusbar="false" Skin="Vista" DestroyOnClose="true">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:SqlDataSource ID="dsStockStatusID" runat="server" OnInit="dsStockStatusID_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsItemType" runat="server" OnInit="dsItemType_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockType" runat="server" OnInit="dsStockType_Init"></asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnit1" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="GetDetailValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNumbeingType" runat="server" ControlToValidate="cmbNumberingType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSaleOrganization" runat="server" ControlToValidate="txtSalesOrganizationCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDistributionChannel" runat="server" ControlToValidate="txtDistributionChannelCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvstatus" runat="server" ControlToValidate="cmbstatus"
            Display="none" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvPackSlipNumber" runat="server" ControlToValidate="txtPackSlipNumber"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvPackSlipDate" runat="server" ControlToValidate="dtpPackSlipDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomertype" runat="server" ControlToValidate="cmbCustomerType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" Enabled="false"
            ControlToValidate="txtCustomerCode" Display="None" ErrorMessage="*" SetFocusOnError="True"
            ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerName" runat="server" Enabled="false"
            ControlToValidate="txtCustomerName" Display="None" ErrorMessage="*" SetFocusOnError="True"
            ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvRefDocType" runat="server" ControlToValidate="cmbRefDocType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvRefDocType1" runat="server" ControlToValidate="cmbRefDocType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="GetDetailValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReversalDate" runat="server" ControlToValidate="dtpReversalDate"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"
            Enabled="false"> </asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
