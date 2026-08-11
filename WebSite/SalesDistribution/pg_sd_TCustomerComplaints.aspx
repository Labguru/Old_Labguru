<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_TCustomerComplaints.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_TCustomerComplaints" Theme="MetaCubeSkin"
    StylesheetTheme="SalesDistributionSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
    <form id="frmTCustomerComplaints" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        EnablePageHeadUpdate="False" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
        UpdatePanelsRenderMode="Inline">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID"
                        LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdItemInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleOrganizationCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleOrganizationDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleOrganizationID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleOrganizationCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleOrganizationDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleOrganizationID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfComplaintNo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnComplaintNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtComplaintNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocument" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSaleOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleOrganizationCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleOrganizationDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleOrganizationID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSaleOrganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnSaleOrganization" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleOrganizationCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleOrganizationDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleOrganizationID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbRefDocType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbRefDocType" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnRefDocNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRefDocNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRefDocDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblRefDocNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfRefDocID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfRefDocReferenceID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCustomerInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRefDocNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRefDocDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlComplaintItemDetail" />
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
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="btnLanguage_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="btnLanguage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerName">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerName">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAddress">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerBranch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="CUSTOMER COMPLAINTS"
                    class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" vspace="-20px" />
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
                    <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="-1" />
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="-1" />
                    <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="-1" />
                    <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="-1" />
                    <%--<asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="-1" />--%>
                    <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="-1" />
                    <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" OnClick="btnSaveAndAuthorize_Click" ValidationGroup="SavingValidation"
                        CommandName="SaveAndAuthorize" TabIndex="21" />
                    <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="-1" OnClick="btnLanguage_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlheader" runat="server">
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
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrganizationUnitCode" SkinID="SalesDistribution_Text_Mid"
                                runat="server" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                AutoCompleteType="Disabled" TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnit_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingSystem" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="SalesDistribution_Combo" ID="cmbNumberingSystem" runat="server"
                                AutoPostBack="true" HighlightTemplatedItems="true" EnableLoadOnDemand="false"
                                TabIndex="2" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged">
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
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingSystem" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfNumberingSystemID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSaleOrganisationCode" runat="server" SkinID="RequiredField" Text="Sales org."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSaleOrganizationCode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtSaleOrganizationCode_TextChanged" TabIndex="3"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSaleOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSaleOrganization_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtSaleOrganizationDescription"
                                runat="server" SkinID="SalesDistribution_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSaleOrganizationID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblComplaintNo" runat="server" SkinID="RequiredAndUniqueField" Text="Complaint no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtComplaintNo" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnComplaintNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnComplaintNo_click" />
                            <asp:HiddenField ID="hdfComplaintNo" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblComplaintDate" runat="server" Text="Complaint date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td class="calendar">
                            <asp:TextBox ID="txtComplaintDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="5" />
                            <asp:Calendar ID="calComplaintDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calComplaintDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceComplaintDate" runat="server" TargetControlID="txtComplaintDate"
                                PopupControlID="calComplaintDate" BehaviorID="ComplaintDate" />
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpComplaintDate" runat="server" SkinID="SalesDistribution_DTP" TabIndex="5">
                            </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="SalesDistribution_Combo"
                                TabIndex="6">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRefEntryNo" runat="server" Text="Ref. entry no."></asp:Label>
                        </td>
                        <td style="">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtRefEntryNo" runat="server"
                                SkinID="SalesDistribution_Text_Mid" TabIndex="7">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblRefEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td class="calendar">
                            <asp:TextBox ID="txtRefEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="8" />
                            <asp:Calendar ID="calRefEntryDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calRefEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceRefEntryDate" runat="server" TargetControlID="txtRefEntryDate"
                                PopupControlID="calRefEntryDate" BehaviorID="RefEntryDate" />
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpRefEntryDate" runat="server" SkinID="SalesDistribution_DTP" TabIndex="8">
                            </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtRemark" runat="server" TabIndex="9" SkinID="SalesDistribution_Text_Remark_SingleLine"
                                Width="97%">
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
                <asp:Label ID="SectionHeaderLabel3" runat="server" Text="Reference Document Information"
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
                            <asp:Label ID="lblReferenceDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbRefDocType" runat="server" SkinID="SalesDistribution_Combo"
                                AutoPostBack="True" OnSelectedIndexChanged="cmbRefDocType_SelectedIndexChanged"
                                TabIndex="10">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblRefDocnumber" runat="server" Text="Ref. doc. no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtRefDocNumber" runat="server"
                                AutoPostBack="true" SkinID="SalesDistribution_Text_Mid" OnTextChanged="txtRefDocNumber_TextChanged"
                                TabIndex="11">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnRefDocNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnRefDocNumber_click" TabIndex="-1" />
                        </td>
                        <td>
                            <asp:Label ID="lblRefDocDate" runat="server" Text="Ref. doc. date"></asp:Label>
                        </td>
                        <td class="calendar">
                            <asp:TextBox ID="txtRefDocDate" runat="server" ValidationGroup="SavingValidation"
                                SkinID="SalesDistribution_TextBox_For_Date" TabIndex="-1" ReadOnly="true" />
                            <asp:HiddenField ID="hdfRefDocID" runat="server" />
                            <asp:HiddenField ID="hdfRefDocReferenceID" runat="server" />
                        </td>
                        <td colspan="2" style="padding-right: 3.5%;" align="right">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get detail" CssClass="Button"
                                OnClick="btnGetDetail_Click" TabIndex="13" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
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
                                TabIndex="14">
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
                                TabIndex="15">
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
                                TabIndex="16">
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
                                TabIndex="17">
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
                                TabIndex="18">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustBillAddress" runat="server" Text="Cust. add."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                SkinID="SalesDistribution_Combo" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                DropDownWidth="350%" TabIndex="19">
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
                            <asp:Button ID="btnAddressDetail" Enabled="false" runat="server" Text=".." CssClass="Button_Small"
                                TabIndex="20" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Complaint Item Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlComplaintItemDetail" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="SalesDistribution_Grid_Without_Height"
                                OnPreRender="grdItemInformation_PreRender" OnNeedDataSource="grdItemInformation_NeedDataSource"
                                OnItemCreated="grdItemInformation_ItemCreated" OnItemDataBound="grdItemInformation_ItemDataBound"
                                ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdItemInformation_ItemCommand"
                                OnCustomAggregate="grdItemInformation_CustomAggregate" Height="290px" TabIndex="21">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <table id="tblCommandItem" runat="server">
                                            <tr>
                                                <td>
                                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                </td>
                                                <td>
                                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                        onkeydown="AddNewRow(grdItemInformation)" TabIndex="21">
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
                                            onkeydown="AddNewRow(grdItemInformation)" TabIndex="21">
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
                                        <telerik:GridNumericColumn DataField="CustomerComplaintDetailID" UniqueName="CustomerComplaintDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" HeaderText="CustomerComplaintDetailID" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" HeaderText="ReferenceID" UniqueName="ReferenceID"
                                            Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="CustomerComplaintID" HeaderText="CustomerComplaintID"
                                            UniqueName="CustomerComplaintID" Visible="false" NumericType="Number" DataType="System.Int32"
                                            HeaderStyle-Width="75px" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" HeaderText="RefDocDetailID"
                                            UniqueName="RefDocDetailID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" HeaderText="RefDocReferenceID"
                                            UniqueName="RefDocReferenceID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <%--<telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                                            DataType="System.Int16" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="50px"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true" />--%>
                                        <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No"
                                            DataType="System.Int16" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="50px" />
                                        <telerik:GridDropDownColumn DataField="ItemNatureID" UniqueName="ItemNatureID#" HeaderText="Item Nature"
                                            DataType="System.Byte" HeaderStyle-Width="75px" DataSourceID="dsItemNature" ListTextField="Description"
                                            ListValueField="ItemNatureID" HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="ItemNature" UniqueName="ItemNature" HeaderText="Item Nature"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="75px"
                                            Visible="false" />
                                        <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID#" HeaderText="ItemID"
                                            HeaderStyle-Width="150px" Visible="false" DataType="System.Int32" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="100px" />
                                        <telerik:GridBoundColumn DataField="Item" UniqueName="Item#" HeaderText="Item" DataType="System.String"
                                            ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Item1#" UniqueName="Item1" HeaderText="Adhoc Item"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                                            Visible="false" />
                                        <telerik:GridNumericColumn DataField="UOMID" HeaderText="UOMID" UniqueName="UOMID#"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Font-Bold="true" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM$" HeaderText="UOM" HeaderStyle-Width="150px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridCheckBoxColumn DataField="DecimalAllowed" UniqueName="DecimalAllowed"
                                            DataType="System.Boolean" Visible="false">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridDropDownColumn DataField="StockTypeID" UniqueName="StockTypeID" HeaderText="Stock Type"
                                            DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockType" ListTextField="Description"
                                            ListValueField="StockTypeID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="StockType" UniqueName="StockType" HeaderText="Stock Type"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDropDownColumn DataField="StockSubTypeID" UniqueName="StockSubTypeID"
                                            HeaderText="Stock SubType" DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockSubType"
                                            ListTextField="Description" ListValueField="StockSubTypeID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="StockSubType" UniqueName="StockSubType" HeaderText="Stock SubType"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                                            Visible="false" />
                                        <telerik:GridDropDownColumn DataField="StockStatusID" UniqueName="StockStatusID"
                                            HeaderText="Stock Status" DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockStatus"
                                            ListTextField="Description" ListValueField="StockStatusID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="Stock Status"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                                            Visible="false" />
                                        <%--<telerik:GridNumericColumn DataField="RefDocUnits" UniqueName="RefDocUnits" HeaderText="Ref. Doc. Units"
                                            DataType="System.Decimal" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />--%>
                                        <telerik:GridBoundColumn DataField="RefDocUnits" UniqueName="RefDocUnits" HeaderText="Ref. Doc. Units"
                                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="75px" HeaderStyle-Font-Italic="true" />
                                        <%--<telerik:GridNumericColumn DataField="Units" UniqueName="Units#" HeaderText="Units"
                                            DataType="System.Decimal" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />--%>
                                        <telerik:GridBoundColumn DataField="Units" UniqueName="Units#" HeaderText="Units"
                                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="75px" />
                                        <telerik:GridNumericColumn DataField="ComplainTypeUserDefineTypeID" UniqueName="ComplainTypeUserDefineTypeID"
                                            HeaderText="ComplainTypeID" HeaderStyle-Width="200px" DataType="System.Int32"
                                            NumericType="Number" Visible="false" />
                                        <telerik:GridBoundColumn DataField="ComplainTypeUserDefineTypeCode" UniqueName="ComplainTypeUserDefineTypeCode@"
                                            HeaderText="Complain Type Code" HeaderStyle-Width="130px" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="ComplainTypeUserDefineType" UniqueName="ComplainTypeUserDefineType"
                                            HeaderText="Complain Type" HeaderStyle-Width="150px" DataType="System.String"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridDropDownColumn DataField="CriticalityID" UniqueName="CriticalityID#"
                                            HeaderText="Criticality" HeaderStyle-Font-Bold="true" HeaderStyle-Width="75px"
                                            DataType="System.Byte" ListTextField="Description" ListValueField="CriticalityID"
                                            DataSourceID="dsCriticalityID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="Criticality" UniqueName="Criticality" HeaderText="Criticality"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="75px"
                                            Visible="false" />
                                      <%-- <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="ProblemSinceDate"
                                            UniqueName="ProblemSinceDate" HeaderText="Problem Since" HeaderStyle-Width="150px"
                                            ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Left" DataType="System.DateTime" />--%>
                                       <%-- <telerik:GridTemplateColumn HeaderText="Problem Since" DataField="ProblemSinceDate"
                                            UniqueName="ProblemSinceDate" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtProblemSinceDate" runat="server" SkinID="SalesDistribution_TextBox_For_Date"
                                                    ReadOnly="true" Style="border: none;" Text='<%# Eval("ProblemSinceDate")%>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:PopupControlExtender ID="pceProblemSinceDate" runat="server" PopupControlID="pnlProblemSinceDate"
                                                    TargetControlID="txtProblemSinceDate" BehaviorID="ProblemSinceDate">
                                                </asp:PopupControlExtender>
                                                <asp:TextBox ID="txtProblemSinceDate" runat="server" MaxLength="10" SkinID="SalesDistribution_TextBox_For_Date"
                                                    Text='<%# Eval("ProblemSinceDate")%>' OnTextChanged="txtProblemSinceDate_TextChanged"
                                                    AutoPostBack="true">
                                                </asp:TextBox>
                                                <asp:Panel ID="pnlProblemSinceDate" runat="server" Style="display: none">
                                                    <table>
                                                        <tr>
                                                            <td class="calendar">
                                                                <asp:Calendar ID="calProblemSinceDate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                                                    OnSelectionChanged="calProblemSinceDate_SelectionChanged" OnVisibleMonthChanged="calProblemSinceDate_VisibleMonthChanged">
                                                                </asp:Calendar>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>--%>
                                        <%-- <telerik:GridBoundColumn DataField="ProblemSinceDate" UniqueName="ProblemSinceDate" HeaderStyle-Width="150px"
                                             DataFormatString="{0:dd-MM-yyyy}"  HeaderText="Problem Since" HeaderStyle-Font-Italic="true"
                                            DataType="System.DateTime" />--%>
                                        <telerik:GridDateTimeColumn DataField="ProblemSinceDate" UniqueName="ProblemSinceDate"
                                        HeaderText="Problem Since" HeaderStyle-Width="180px" DataType="System.String"
                                         DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn DataField="SalePersonEmployeeID" HeaderText="SalePersonEmployeeID"
                                            UniqueName="SalePersonEmployeeID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="SalePersonEmployeeCode" UniqueName="SalePersonEmployeeCode@"
                                            HeaderText="Sales Person Code" HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="SalePersonEmployee" UniqueName="SalePersonEmployee$$"
                                            HeaderText="Sales Person" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="RefDocLineNo" UniqueName="RefDocLineNo" HeaderText="Ref. Doc. Line No."
                                            ReadOnly="true" HeaderStyle-Width="100px" DataType="System.Int32" ItemStyle-Font-Italic="true"
                                            HeaderStyle-Font-Italic="true" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" DataType="System.String"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                            HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                            ReadOnly="true"  HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" HeaderStyle-Width="250px"
                                            HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true"  DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
   <%-- <div class="Control_Holder_Head">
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
                                TabIndex="22" CssClass="Operation_Button"></asp:LinkButton>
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
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="29"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="SalesDistribution_Tiny_TextBox_For_RecordCount"
                        TabIndex="30" OnTextChanged="txtRecord_TextChanged" AutoPostBack="true">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="31"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="32"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="22" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="23" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="24" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="25" />
                    <%--<asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="24" />--%>
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="26" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" OnClick="btnSaveAndAuthorize_Click" ValidationGroup="SavingValidation"
                        CommandName="SaveAndAuthorize" TabIndex="27" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="28" OnClick="btnLanguage_Click" />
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
        </table>
    </telerik:RadToolTip>
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="This activity allows the user to record the details of complaints received from the customers against the items shipped to them. The customer raises a complaint when the items received are in a defective or damaged condition."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:SqlDataSource ID="dsItemNature" runat="server" OnInit="dsItemNature_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockType" runat="server" OnInit="dsStockType_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockStatus" runat="server" OnInit="dsStockStatus_Init">
    </asp:SqlDataSource>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfDecimalAllowed" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:HiddenField ID="hdfComplaintTypeID" runat="server" />
    <asp:HiddenField ID="hdfComplaintTypeCode" runat="server" />
    <asp:HiddenField ID="hdfComplaintType" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:SqlDataSource ID="dsCriticalityID" runat="server" OnInit="dsCriticalityID_Init">
    </asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNumberingSystem" runat="server" ControlToValidate="cmbNumberingSystem"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSaleOrganization" runat="server" ControlToValidate="txtSaleOrganizationCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvComplaintNo" runat="server" ControlToValidate="txtComplaintNo"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvComplaintDate" runat="server" ControlToValidate="dtpComplaintDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvRefEntryDate" runat="server" ControlToValidate="dtpRefEntryDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvRefDocNumber" runat="server" ControlToValidate="txtRefDocNumber"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomertype" runat="server" ControlToValidate="cmbCustomerType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" Enabled="false"
            ControlToValidate="txtCustomerCode" Display="None" ErrorMessage="*" SetFocusOnError="True"
            ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerName" runat="server" Enabled="false"
            ControlToValidate="txtCustomerName" Display="None" ErrorMessage="*" SetFocusOnError="True"
            ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerBranch" runat="server" Enabled="false"
            ControlToValidate="txtCustomerBranchCode" Display="None" ErrorMessage="*" SetFocusOnError="True"
            ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    <%-- <asp:SqlDataSource ID="dsUserDefineTypeID" runat="server"  OnInit= "dsUserDefineTypeID_Init"></asp:SqlDataSource>--%>
    </form>
</body>
</html>
