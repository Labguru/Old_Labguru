<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_TStockAdjustment.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_TStockAdjustment" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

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

    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadCodeBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTStockAdjustment" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
        ClientEvents-OnRequestStart="centerLoadingPanel" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch_top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPhysicalinventory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPhysicalInventoryPlanID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPhysicalInventoryPlanReferenceID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPhysicalinvetoryplannocode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPhysicalinventoryplandescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPhysicalinvetoryplannocode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPhysicalInventoryPlanID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPhysicalInventoryPlanReferenceID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPhysicalinvetoryplannocode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPhysicalinventoryplandescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCompanyCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCompany" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCompanyID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCurrencyID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblStockAdjustmentNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCompanyCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCompany" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCompanyID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCurrencyID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblStockAdjustmentNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblStockAdjustmentNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfStockIsManagedInSubDivision" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblStockAdjustmentNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfStockIsManagedInSubDivision" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblStockAdjustmentNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWareHouseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfStockIsManagedInSubDivision" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblStockAdjustmentNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWareHouseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfStockIsManagedInSubDivision" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblStockAdjustmentNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnStockAdjustmentNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtStockAdjustmentNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAdjustmentType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlItemDetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemgroupcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtItemgroupcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemgroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemgroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnItemgroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemgroupcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemgroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtntemCategory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtntemCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdItemInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdItemInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="STOCK ADJUSTMENT"
                    class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                        TabIndex="-1" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        TabIndex="-1" DataType="System.Int32" OnTextChanged="txtRecord_Top_TextChanged"
                        AutoPostBack="true">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                        TabIndex="-1" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        TabIndex="-1" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                        TabIndex="-1" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton_Top" runat="server">
                    <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" TabIndex="-1" OnClick="btnPrint_Click" CommandName="Print" />
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        TabIndex="-1" Width="45px" OnClick="btnSave_Click" ValidationGroup="SavingValidation"
                        CommandName="Save" />
                    <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                        TabIndex="-1" Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                    <%--<asp:Button ID="btnDelete_Top" runat="server" Text="Delete" Visible="false" CssClass="Operation_Button"
                        TabIndex="-1" Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />--%>
                    <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                        TabIndex="-1" Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                    <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                        TabIndex="-1" Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." ValidationGroup="SavingValidation"
                        CssClass="Operation_Button" TabIndex="-1" OnClick="btnSaveAndAuthorize_Click"
                        Width="87px" CommandName="SaveAndAuthorize" />
                    <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                        TabIndex="-1" Width="60px" CommandName="Language" OnClick="btnLanguage_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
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
                            <asp:Label ID="lblCompanyCode" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="Logistic_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtCompanyCode_TextChanged" TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCompanyCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCompanyCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompany" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingSystem" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbNumberingSystem" runat="server"
                                AutoPostBack="true" HighlightTemplatedItems="true" EnableLoadOnDemand="false"
                                DropDownWidth="220px" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged"
                                TabIndex="2">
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
                            <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingSystem" runat="server" SkinID="Logistic_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfNumberingSystemID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrganizationUnitCode" SkinID="Logistic_Text_Mid" runat="server"
                                AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                TabIndex="3">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnOrganizationUnit_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblWareHouse" runat="server" Text="Warehouse" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtWareHouseCode" SkinID="Logistic_Text_Mid" runat="server"
                                AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtWareHouseCode_TextChanged"
                                TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnWareHouseCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnWareHouseCode_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtWareHouse" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfWarehouseID" runat="server" />
                            <asp:HiddenField ID="hdfStockIsManagedInSubDivision" runat="server" />
                            <asp:HiddenField ID="hdfWarehouseCalendarStartingDate" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblStockAdjustmentNumber" runat="server" Text="Stock adj. no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtStockAdjustmentNo" runat="server"
                                SkinID="Logistic_Text_Mid" TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnStockAdjustmentNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnStockAdjustmentNo_Click" />
                            <asp:HiddenField ID="hdfStockAdjustmentNo" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblStockAdjustmentDate" runat="server" SkinID="RequiredField" Text="Stock adj. date"></asp:Label>
                        </td>
                        <td class="calendar">
                            <asp:TextBox ID="txtStockAdjustmentDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                TabIndex="6" />
                            <asp:Calendar ID="calStockAdjustmentDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                OnSelectionChanged="calStockAdjustmentDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceStockAdjustmentDate" runat="server" TargetControlID="txtStockAdjustmentDate"
                                PopupControlID="calStockAdjustmentDate" BehaviorID="StockAdjustmentDate" />
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Logistic_Combo" TabIndex="7">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblAdjustmentType" runat="server" Text="Adjustment type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbAdjustmentType" runat="server" SkinID="Logistic_Combo"
                                TabIndex="8" OnSelectedIndexChanged="cmbAdjustmentType_OnSelectedIndexChanged"
                                AutoPostBack="true">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceEntryNo" runat="server" Text="Ref.entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtReferenceEntryNo" runat="server"
                                SkinID="Logistic_Text_Mid" TabIndex="9">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" SkinID="RequiredField" Text="Entry date"></asp:Label>
                        </td>
                        <td class="calendar">
                            <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                TabIndex="10" />
                            <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                        </td>
                        <td>
                            <asp:Label ID="lblPiplannumber" runat="server" Text="PI. plan" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPhysicalinvetoryplannocode" runat="server" SkinID="Logistic_Text_Mid" Visible="false"
                                AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtPhysicalinvetoryplannocode_TextChanged"
                                TabIndex="11">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPhysicalinventory" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnPhysicalinventory_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPhysicalinventoryplandescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPhysicalInventoryPlanID" runat="server" />
                            <asp:HiddenField ID="hdfPhysicalInventoryPlanReferenceID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="7">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtRemark" runat="server" SkinID="Logistic_Text_Remark_SingleLine"
                                Width="96.5%" TabIndex="12">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"
                    Text="Search Criteria" TabIndex="-1"></asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSearchCriteria" runat="server">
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
                            <asp:Label ID="lblItemgroupCap" runat="server" Text="Item group "></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemgroupcode" runat="server" SkinID="Logistic_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtItemgroupcode_TextChanged" AutoCompleteType="Disabled"
                                TabIndex="13">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnItemgroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemgroup_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfItemGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemGroup" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemCategoryCap" runat="server" Text="Item category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCode" AutoCompleteType="Disabled"
                                runat="server" OnTextChanged="txtItemCategoryCode_TextChanged" AutoPostBack="true"
                                TabIndex="14">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtntemCategory" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtntemCategory_click" />
                            <asp:HiddenField ID="hdfItemCategoryID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemCategoryDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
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
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td style="padding-right: 3.5%;" align="right" colspan="2">
                            <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" CommandName="GetDetail"
                                TabIndex="15" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader" runat="server" Text="Item Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlItemDetails" runat="server">
                <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="Logistic_Grid" AllowPaging="true"
                    AllowCustomPaging="true" ClientSettings-Scrolling-EnableVirtualScrollPaging="true"
                    PageSize="10" OnPageIndexChanged="grdItemInformation_PageIndexChanged" OnPreRender="grdItemInformation_PreRender"
                    OnNeedDataSource="grdItemInformation_NeedDataSource" OnItemCreated="grdItemInformation_ItemCreated"
                    OnItemDataBound="grdItemInformation_ItemDataBound" OnItemCommand="grdItemInformation_ItemCommand"
                    ClientSettings-Scrolling-SaveScrollPosition="false" OnCustomAggregate="grdItemInformation_CustomAggregate"
                    Height="310px" ShowFooter="true">
                    <MasterTableView CommandItemDisplay="Top" Width="100%">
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
                                        <asp:Label ID="lblFixedColumnText" Text="Selected Item : " runat="server" Font-Bold="true"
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
                                InsertImageUrl="../Image/AddRecord.gif" DataType="System.Boolean">
                            </telerik:GridEditCommandColumn>
                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" DataType="System.Boolean">
                            </telerik:GridButtonColumn>
                            <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                                DataType="System.Int16" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="50px"
                                ReadOnly="true" HeaderStyle-Font-Italic="true" />
                            <telerik:GridNumericColumn DataField="StockAdjustmentDetailID" UniqueName="StockAdjustmentDetailID"
                                HeaderText="Stock Adjustment Detail ID" DataType="System.Int32" HeaderStyle-Width="150px"
                                NumericType="Number" Visible="false" ReadOnly="true" />
                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridNumericColumn DataField="StockAdjustmentID" UniqueName="StockAdjustmentID"
                                HeaderText="Stock Adjustment ID" DataType="System.Int32" HeaderStyle-Width="150px"
                                NumericType="Number" Visible="false" ReadOnly="true" />
                            <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID#" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" HeaderStyle-Width="200px"
                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                HeaderStyle-Font-Italic="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID#" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM$" HeaderText="UOM" HeaderStyle-Width="200px"
                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String">
                            </telerik:GridBoundColumn>
                            <telerik:GridCheckBoxColumn DataField="DecimalAllowed" UniqueName="DecimalAllowed"
                                DataType="System.Boolean" Visible="false" />
                            <telerik:GridDropDownColumn DataField="StockTypeID" UniqueName="StockTypeID#" HeaderText="Stock Type"
                                DataType="System.Byte" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                DataSourceID="dsStockType" ListTextField="Description" ListValueField="StockTypeID">
                            </telerik:GridDropDownColumn>
                            <telerik:GridDropDownColumn DataField="StockSubTypeID" UniqueName="StockSubTypeID#"
                                HeaderText="Stock Sub Type" HeaderStyle-Width="150px" DataType="System.Byte"
                                HeaderStyle-Font-Bold="true" DataSourceID="dsStockSubType" ListTextField="Description"
                                ListValueField="StockSubTypeID">
                            </telerik:GridDropDownColumn>
                            <telerik:GridBoundColumn DataField="StockSubType" UniqueName="StockSubType" HeaderText="Stock Sub Type"
                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" Visible="false" />
                            <telerik:GridDropDownColumn DataField="StockStatusID" UniqueName="StockStatusID#"
                                HeaderStyle-Font-Bold="true" HeaderText="Stock Status" HeaderStyle-Width="100px"
                                DataType="System.Byte" DataSourceID="dsStockStatus" ListTextField="Description"
                                ListValueField="StockStatusID">
                            </telerik:GridDropDownColumn>
                            <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="Stock Status"
                                DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                                Visible="false" />
                            <telerik:GridNumericColumn DataField="StorageLocationID" UniqueName="StorageLocationID#"
                                Visible="false" NumericType="Number" DataType="System.Int32" />
                            <telerik:GridBoundColumn DataField="StorageLocationCode" UniqueName="StorageLocationCode@"
                                HeaderText="SL Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StorageLocation" UniqueName="StorageLocation$"
                                HeaderText="Storage Location" DataType="System.String" HeaderStyle-Width="150px" />
                            <telerik:GridNumericColumn DataField="StorageSectionID" UniqueName="StorageSectionID#"
                                Visible="false" NumericType="Number" DataType="System.Int32" />
                            <telerik:GridBoundColumn DataField="StorageSectionCode" UniqueName="StorageSectionCode@"
                                HeaderText="SS Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StorageSection" UniqueName="StorageSection$"
                                HeaderText="Storage Section" DataType="System.String" HeaderStyle-Width="150px" />
                            <telerik:GridNumericColumn DataField="StorageBinID" UniqueName="StorageBinID" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridBoundColumn DataField="StorageBinCode" UniqueName="StorageBinCode@"
                                HeaderText="SB Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                ItemStyle-VerticalAlign="Middle" DataType="System.String">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="StorageBin" UniqueName="StorageBin$$" HeaderText="Storage Bin"
                                DataType="System.String" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="ActualStock" UniqueName="ActualStock#" HeaderText="Actual Stock"
                                DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" />
                            <telerik:GridBoundColumn DataField="StockAsPerSystem" UniqueName="StockAsPerSystem"
                                HeaderText="Stock(In System)" DataType="System.Decimal" HeaderStyle-Width="100px"
                                HeaderStyle-Font-Italic="true" ItemStyle-HorizontalAlign="Right" />
                            <telerik:GridBoundColumn DataField="AdjustmentStock" UniqueName="AdjustmentStock#"
                                HeaderText="Adjust. Stock" DataType="System.Decimal" HeaderStyle-Width="100px"
                                HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right" />
                            <telerik:GridBoundColumn DataField="ActualCost" UniqueName="ActualCost#" HeaderText="New Unit Cost"
                                DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" />
                            <telerik:GridBoundColumn DataField="CostAsPerSystem" UniqueName="CostAsPerSystem"
                                HeaderText="Unit Cost(In System)" DataType="System.Decimal" HeaderStyle-Width="100px"
                                HeaderStyle-Font-Italic="true" ItemStyle-HorizontalAlign="Right" />
                            <telerik:GridNumericColumn DataField="BaseUOMUnits" UniqueName="BaseUOMUnits" HeaderText="BaseUOMUnits"
                                Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                            <telerik:GridBoundColumn DataField="AdjustmentAmount" UniqueName="AdjustmentAmount#"
                                HeaderText="Total Adj. Amt" DataType="System.Decimal" HeaderStyle-Width="100px"
                                HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right" Aggregate="Custom"
                                FooterText="Total : " FooterStyle-HorizontalAlign="Right" FooterStyle-VerticalAlign="Top" />
                            <telerik:GridBoundColumn DataField="StockCostAsPerSystem" UniqueName="StockCostAsPerSystem"
                                HeaderText="Total Stock Cost(In System)" DataType="System.Decimal" HeaderStyle-Width="100px"
                                HeaderStyle-Font-Italic="true" ItemStyle-HorizontalAlign="Right" />
                            <telerik:GridBoundColumn DataField="ActualStockCost" UniqueName="ActualStockCost"
                                HeaderText="Actual Total Stock Cost" DataType="System.Decimal" HeaderStyle-Width="100px"
                                ItemStyle-HorizontalAlign="Right" />
                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                HeaderStyle-Width="500px" DataType="System.String" />
                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Local language)"
                                HeaderStyle-Width="500px" DataType="System.String" Visible="false" />
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                 ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                 ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="true" />
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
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
                                TabIndex="16" CssClass="Operation_Button"></asp:LinkButton>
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
    <table>
        <tr>
            <td>
                <asp:Label ID="lblNote" runat="server" Text=" Note : System will recalculate stock as per system and cost as per system on adjustment authorization ."
                    SkinID="No_Skin" Font-Size="13px" Font-Names="Tahoma" ForeColor="#242424"></asp:Label>
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="24"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord" runat="server" AutoPostBack="true" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="25" OnTextChanged="txtRecord_TextChanged">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="26"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="27"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="17" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="18" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="19" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="20" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="21" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize"
                        TabIndex="22" OnClick="btnSaveAndAuthorize_Click" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="23" OnClick="btnLanguage_Click" />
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
    <%--    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto" IsClientID="true">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Maintain Stock Adjustment..."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
--%>
    <%--    <asp:SqlDataSource ID="dsStockType" runat="server" OnInit="dsStockType_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init"></asp:SqlDataSource>
--%>
    <asp:SqlDataSource ID="dsStockType" runat="server" OnInit="dsStockType_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockStatus" runat="server" OnInit="dsStockStatus_Init">
    </asp:SqlDataSource>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfModuleID" runat="server" />
    <asp:HiddenField ID="hdfCurrencyID" runat="server" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfcompany" runat="server" ControlToValidate="txtCompanyCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNumberingSystem" runat="server" ControlToValidate="cmbNumberingSystem"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStockAdjustmentNo" runat="server" ControlToValidate="txtStockAdjustmentNo"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStockAdjustmentDate" runat="server" ControlToValidate="txtStockAdjustmentDate"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvAdjustmentType" runat="server" ControlToValidate="cmbAdjustmentType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="txtEntryDate"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

</body>
</html>
