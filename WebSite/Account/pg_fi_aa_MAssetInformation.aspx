<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_aa_MAssetInformation.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_aa_MAssetInformation" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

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
    <form id="frmMAssetInformation" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" UpdatePanelsRenderMode="Inline" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAssetCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtAssetCost" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbRefDocumentType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbRefDocumentType" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRefDocumentNoFrom" />
                        <%--<telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtReferenceDocumentDateFrom" />--%>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblRefDocumentNoFrom" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRefDocumentNoTo" />
                        <%--<telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtReferenceDocumentDateTo" />--%>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblRefDocumentNoTo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnRefDocumentNoFrom" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnRefDocumentNoTo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReferenceDocumentDateFrom">
                    <UpdatedControls>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReferenceDocumentDateTo">
                    <UpdatedControls>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAssetDocumentDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtAssetCost" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdAssetDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAssetTagDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdAssetTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNetValue" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAssetClassCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtAssetClassCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfAssetClassID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtAssetClassDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWeightVolumeRelevant" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingTypeDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAssetClassCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtAssetClassCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfAssetClassID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtAssetClassDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWeightVolumeRelevant" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingTypeDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAssetCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAssetCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAssetInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReferenceDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnTagDetail" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlAdditionalInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocumentNoFrom">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRefDocumentNoFrom" />
                        <%--<telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtReferenceDocumentDateFrom" />--%>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefDocumentNoFrom">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRefDocumentNoFrom" />
                        <%--<telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtReferenceDocumentDateFrom" />--%>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocumentNoTo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRefDocumentNoTo" />
                        <%--<telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtReferenceDocumentDateTo" />--%>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefDocumentNoTo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRefDocumentNoTo" />
                        <%--<telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtReferenceDocumentDateTo" />--%>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplierCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSupplierID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplier" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSupplier">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplierCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSupplierID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplier" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="txtCostCenterCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCostCenter">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text=" ASSET INFORMATION"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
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
                        <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="-1" />
                        <%--ValidationGroup="SavingValidation"--%>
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
                            Width="87px" ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize"
                            TabIndex="-1" OnClick="btnSaveAndAuthorize_Click" />
                        <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                            TabIndex="-1" Width="60px" CommandName="Language" OnClick="btnLanguage_Click" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlAssetInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" TabIndex="1">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblAssetClassCode" runat="server" Text="Asset class" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAssetClassCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="true" OnTextChanged="txtAssetClassCode_TextChanged" AutoCompleteType="Disabled"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnAssetClassCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnAssetClassCode_click" />
                                <asp:HiddenField ID="hdfAssetClassID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtAssetClassDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNumberingSystemCap" runat="server" Text="Numbering system"></asp:Label>
                            </td>
                            <td>
                                <asp:HiddenField ID="hdfNumberingSystemID" runat="server" />
                                <asp:HiddenField ID="hdfWeightVolumeRelevant" runat="server" />
                                <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblAssetCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAssetCode" runat="server" SkinID="Finance_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="3">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnAssetCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnAssetCode_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfAssetID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblAssetDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtAssetDescription" runat="server" SkinID="Finance_Text"
                                    TabIndex="4">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCapitalizationDate" runat="server" Text="Capitalization date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtCapitalizationDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="5" />
                            <asp:Calendar ID="calCapitalizationDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calCapitalizationDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceCapitalizationDate" runat="server" TargetControlID="txtCapitalizationDate"
                                PopupControlID="calCapitalizationDate" BehaviorID="CapitalizationDate" />
                        </td>--%>

                            <td>
                                <telerik:RadDatePicker ID="dtpCapitalizationDate" runat="server" SkinID="Finance_DTP" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" TabIndex="12" HighlightTemplatedItems="true"
                                    SkinID="Finance_Combo" AutoPostBack="true" DropDownWidth="200" Enabled="false">
                                    <HeaderTemplate>
                                        <table>
                                            <tr>
                                                <td style="width: 100px; text-align: left;">
                                                    <asp:Label ID="lblISOCodeCap" runat="server" Text="ISO code"></asp:Label>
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
                                <%--<asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
                                Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" TabIndex="6" />
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIsexistingAsset" runat="server" Text="Is existing asset" TabIndex="7" />
                            </td>
                        </tr>
                        <%--<tr>
                        <td>
                            <asp:Label ID="lblCostCenterCode" runat="server" Text="Cost center"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtCostCenterCode" runat="server"
                                AutoPostBack="true" OnTextChanged="txtCostCenterCode_TextChanged" TabIndex="8"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCostCenter" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCostCenter_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCostCenter" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                        </td>
                    </tr>--%>
                        <tr>
                            <td>
                                <asp:Label ID="lblAssetCost" runat="server" Text="Asset cost"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4" ReadOnly="true"
                                    ID="txtAssetCost" TabIndex="-1" runat="server">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNetValue" runat="server" Text="Net value"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4" ReadOnly="true"
                                    ID="txtNetValue" TabIndex="-1" runat="server">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <asp:Label ID="lblRemark" runat="server" Text="Remarks"></asp:Label>
                            </td>
                            <td colspan="5">
                                <telerik:RadTextBox SkinID="Finance_Text_Remark" ID="txtRemarks" TabIndex="9" runat="server">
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
                    <asp:Label ID="Label4" runat="server" Text="Document Search" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlReferenceDocumentDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRefDocumentType" runat="server" Text="Ref. doc. type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbRefDocumentType" runat="server"
                                    TabIndex="11" AutoPostBack="true" OnSelectedIndexChanged="cmbRefDocumentType_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblSupplier" runat="server" Text="Supplier"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtSupplierCode" runat="server"
                                    SkinID="Finance_Text_Mid" TabIndex="12" AutoPostBack="true" OnTextChanged="txtSupplier_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSupplier" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnSupplierCode_Click" />
                                <asp:HiddenField ID="hdfSupplierID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtSupplier" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <%--<td>
                                <asp:CheckBox ID="chkNonCapitalDocument" runat="server" Text="Non capital document"
                                    TabIndex="3" />
                            </td>--%>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRefDocumentNoFrom" runat="server" Text="Ref. doc. no. from"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtRefDocumentNoFrom" runat="server"
                                    AutoCompleteType="Disabled" TabIndex="13" AutoPostBack="true" OnTextChanged="txtRefDocumentNoFrom_TextChanged">
                                </telerik:RadTextBox>&nbsp;
                            <asp:ImageButton ID="imgbtnRefDocumentNoFrom" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnRefDocumentNoFrom_Click" />
                                <%--<asp:HiddenField ID="hdfRefDocID" runat="server" />
                            <asp:HiddenField ID="hdfRefDocRefID" runat="server" />
                                --%>
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocumentNoTo" runat="server" Text="Ref. doc. no. to."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtRefDocumentNoTo" runat="server"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtRefDocumentNoTo_TextChanged"
                                    TabIndex="14">
                                </telerik:RadTextBox>&nbsp;
                            <asp:ImageButton ID="imgbtnRefDocumentNoTo" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnRefDocumentNoTo_Click" />
                                <%--<asp:HiddenField ID="hdfRefDocID" runat="server" />
                            <asp:HiddenField ID="hdfRefDocRefID" runat="server" />
                                --%>
                            </td>
                            <%--<td colspan="2">
                            <asp:CheckBox ID="chkNonCapitalDocument" runat="server" Text="Non capital document"
                                TabIndex="3" />
                        </td>--%>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReferenceDocumentDatefrom" runat="server" Text="Ref. doc. date from"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtReferenceDocumentDateFrom" runat="server" ValidationGroup="SavingValidation"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                    TabIndex="15" />
                                <asp:Calendar ID="calReferenceDocumentDateFrom" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calReferenceDocumentDateFrom_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceReferenceDocumentDateFrom" runat="server" TargetControlID="txtReferenceDocumentDateFrom"
                                    PopupControlID="calReferenceDocumentDateFrom" BehaviorID="ReferenceDocumentDateFrom" />
                            </td>--%>

                            <td>
                                <telerik:RadDatePicker ID="dtpReferenceDocumentDateFrom" runat="server" SkinID="Finance_DTP" TabIndex="15">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceDocumentDateTo" runat="server" Text="Ref. doc. date to"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtReferenceDocumentDateTo" runat="server" ValidationGroup="SavingValidation"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                    TabIndex="16" />
                                <asp:Calendar ID="calReferenceDocumentDateTo" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calReferenceDocumentDateTo_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceReferenceDocumentDateTo" runat="server" TargetControlID="txtReferenceDocumentDateTo"
                                    PopupControlID="calReferenceDocumentDateTo" BehaviorID="ReferenceDocumentDateTo" />
                            </td>--%>

                            <td>
                                <telerik:RadDatePicker ID="dtpReferenceDocumentDateTo" runat="server" SkinID="Finance_DTP" TabIndex="16">
                                </telerik:RadDatePicker>
                            </td>
                            <td>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                            <asp:Label ID="lblAmount" runat="server" Text="Amount"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                    TabIndex="18" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <%--<td>
                            <asp:Label ID="lblAmount" runat="server" Text="Amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtAmount" runat="server" SkinID="Finance_Text_Mid"
                                AutoCompleteType="Disabled" TabIndex="18" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0" MaxValue="922337203685477.5807">
                            </telerik:RadNumericTextBox>
                        </td>--%>
                            <td>
                                <asp:Label ID="lblSearchLevel" runat="server" Text="Search level" Visible="false"
                                    SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbSearchLevel" runat="server" SkinID="Finance_Combo" Visible="false"
                                    TabIndex="17">
                                </telerik:RadComboBox>
                            </td>
                            <td>&nbsp;
                            </td>
                            <td>&nbsp;
                            </td>
                            <td colspan="2" style="padding-right: 3%;" align="right">
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get detail" CssClass="Button"
                                    ValidationGroup="GetValidation" autopostback="True" OnClick="btnGetDetail_Click"
                                    TabIndex="19" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Document Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlDocumentDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdAssetDocumentDetail" runat="server" SkinID="Finance_Grid_Without_Height"
                                    OnPreRender="grdAssetDocumentDetail_PreRender" OnItemCommand="grdAssetDocumentDetail_ItemCommand"
                                    OnItemCreated="grdAssetDocumentDetail_ItemCreated" OnItemDataBound="grdAssetDocumentDetail_ItemDataBound"
                                    OnNeedDataSource="grdAssetDocumentDetail_NeedDataSource" OnCustomAggregate="grdAssetDocumentDetail_CustomAggregate"
                                    ShowFooter="true" Height="300px" TabIndex="20">
                                    <MasterTableView>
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
                                            <telerik:GridNumericColumn DataField="AssetDocumentDetailID" UniqueName="AssetDocumentDetailID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="AssetInformationID" UniqueName="AssetInformationID"
                                                HeaderText="AssetInformationID" DataType="System.Int32" HeaderStyle-Width="150px"
                                                NumericType="Number" Visible="false" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                                HeaderText="Document Type" HeaderStyle-Width="150px" DataType="System.Int16"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent$"
                                                HeaderText="Document Type" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID#" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Ref. Doc. Number"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Italic="true"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="RefDocDate" UniqueName="RefDocDate" HeaderText="Effective From"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Italic="true"
                                                DataType="System.DateTime"  DataFormatString="{0:dd-MM-yyyy}" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="SupplierCode" UniqueName="SupplierCode" HeaderText="Supplier Code"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Italic="true"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier" HeaderText="Supplier"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Italic="true"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="RefDocAmount" UniqueName="RefDocAmount" HeaderText="Ref. Doc. Amount"
                                                HeaderStyle-Width="100px" DataType="System.Decimal" HeaderStyle-Font-Italic="true"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" />
                                            <telerik:GridBoundColumn DataField="RefDocLineNo" UniqueName="RefDocLineNo" HeaderText="Ref. Doc. Line Number"
                                                HeaderStyle-Width="100px" DataType="System.Int16" HeaderStyle-Font-Italic="true"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" />
                                            <telerik:GridBoundColumn DataField="PendingCapitalizationAmount" UniqueName="PendingCapitalizationAmount"
                                                HeaderText="Pending Capitalization Amount" HeaderStyle-Width="100px" DataType="System.Decimal"
                                                HeaderStyle-Font-Italic="true" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" />
                                            <telerik:GridBoundColumn DataField="CapitalizationAmount" UniqueName="CapitalizationAmount#"
                                                HeaderText="Capitalization Amount" DataType="System.Decimal" HeaderStyle-Width="150px"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true"
                                                Aggregate="Custom" FooterText="Total : " FooterStyle-HorizontalAlign="Right"
                                                FooterStyle-Width="250px" FooterStyle-VerticalAlign="Top" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                                HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" HeaderStyle-Width="100px"
                                                HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                DataType="System.DateTime" HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" />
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
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Account Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnTagDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdAssetTagDetail" runat="server" SkinID="Finance_Grid_Without_Height"
                                    OnPreRender="grdAssetTagDetail_PreRender" OnNeedDataSource="grdAssetTagDetail_NeedDataSource"
                                    OnItemCreated="grdAssetTagDetail_ItemCreated" OnItemDataBound="grdAssetTagDetail_ItemDataBound"
                                    OnItemCommand="grdAssetTagDetail_ItemCommand" Height="300px" OnCustomAggregate="grdAssetTagDetail_CustomAggregate"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" ShowFooter="true">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <table id="tblCommandItem" runat="server">
                                                <tr>
                                                    <td>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdDirectSale)" TabIndex="21">
                                                        </asp:LinkButton>
                                                    </td>
                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:Label ID="lblFixedColumnText" Text="Selected Tag Code : " runat="server" Font-Bold="true"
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
                                            <telerik:GridNumericColumn DataField="AssetInformationTagDetailID" UniqueName="AssetInformationTagDetailID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="AssetInformationID" UniqueName="AssetInformationID"
                                                HeaderText="AssetInformationID" DataType="System.Int32" HeaderStyle-Width="150px"
                                                NumericType="Number" Visible="false" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="LegacyCode" UniqueName="LegacyCode" HeaderText="Legacy Code"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="TagCode" UniqueName="TagCode#" HeaderText="Tag Code"
                                                HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="TagDescription" UniqueName="TagDescription#"
                                                HeaderText="Tag Description" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                HeaderStyle-Font-Bold="true" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="TagDescription1" UniqueName="TagDescription1#"
                                                HeaderText="Tag Description(Org.Lang)" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true"
                                                ItemStyle-HorizontalAlign="Left" DataType="System.String" Visible="false" />
                                            <telerik:GridNumericColumn DataField="DepreciationCategoryID" UniqueName="DepreciationCategoryID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="DepreciationCategoryCode" UniqueName="DepreciationCategoryCode@"
                                                HeaderText="Dep. Category Code" HeaderStyle-Font-Bold="false" HeaderStyle-Width="150px"
                                                ItemStyle-HorizontalAlign="Left" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="DepreciationCategory" UniqueName="DepreciationCategory$$"
                                                HeaderText="Depreciation Category" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <%--<telerik:GridTemplateColumn HeaderText="In Service Date" DataField="InServiceDate"
                                            UniqueName="InServiceDate" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtInServiceDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                                    ReadOnly="true" Style="border: none;" Text='<%# Eval("InServiceDate")%>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:PopupControlExtender ID="pceInServiceDate" runat="server" PopupControlID="pnlInServiceDate"
                                                    TargetControlID="txtInServiceDate" BehaviorID="InServiceDate">
                                                </asp:PopupControlExtender>
                                                <asp:TextBox ID="txtInServiceDate" runat="server" MaxLength="10" SkinID="Finance_TextBox_For_Date"
                                                    Text='<%# Eval("InServiceDate")%>' OnTextChanged="txtInServiceDate_TextChanged"
                                                    AutoPostBack="true">
                                                </asp:TextBox>
                                                <asp:Panel ID="pnlInServiceDate" runat="server" Style="display: none">
                                                    <table>
                                                        <tr>
                                                            <td class="calendar">
                                                                <asp:Calendar ID="calInServiceDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                                                    OnSelectionChanged="calInServiceDate_SelectionChanged" OnVisibleMonthChanged="calInServiceDate_VisibleMonthChanged" ></asp:Calendar>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>--%>
                                            <telerik:GridDateTimeColumn DataField="InServiceDate" UniqueName="InServiceDate"
                                                HeaderText="In Service Date" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Bold="true" DataFormatString="{0:dd-MM-yyyy}">
                                            </telerik:GridDateTimeColumn>
                                            <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="CompanyCode" UniqueName="CompanyCode@" HeaderText="Company Code"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Company" UniqueName="Company$" HeaderText="Company"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="AssetLocationID" UniqueName="AssetLocationID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="AssetLocationCode" UniqueName="AssetLocationCode@"
                                                HeaderText="Asset Location Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="AssetLocation" UniqueName="AssetLocation$$" HeaderText="Asset Location"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="PresentCompanyID" UniqueName="PresentCompanyID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="PresentCompanyCode" UniqueName="PresentCompanyCode@"
                                                HeaderText="Present Company Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="PresentCompany" UniqueName="PresentCompany" HeaderText="Present Company"
                                                HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="PresentAssetLocationID" UniqueName="PresentAssetLocationID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="PresentAssetLocationCode" UniqueName="PresentAssetLocationCode@"
                                                HeaderText=" Present Asset Location Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="PresentAssetLocation" UniqueName="PresentAssetLocationy"
                                                HeaderText=" Present Asset Location" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="CostCenterID" UniqueName="CostCenterID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="CostCenterCode" UniqueName="CostCenterCode@"
                                                HeaderText="Cost Center Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="CostCenter" UniqueName="CostCenter$$" HeaderText="Cost Center"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="BusinessUsePercentage" UniqueName="BusinessUsePercentage"
                                                HeaderText="Business Use (%) " HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px"
                                                DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" />
                                            <telerik:GridBoundColumn DataField="TagCost" UniqueName="TagCost#" HeaderText="Tag Cost"
                                                DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" Aggregate="Custom"
                                                FooterText="Total : " FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"
                                                FooterStyle-VerticalAlign="Top" />
                                            <telerik:GridBoundColumn DataField="CumulativeDepericiationAmount" UniqueName="CumulativeDepericiationAmount"
                                                HeaderText="Cumm. Depreciation Amount" HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px"
                                                DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" />
                                            <telerik:GridBoundColumn DataField="AssetBookValue" UniqueName="AssetBookValue" HeaderText="Asset Book Value"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.Decimal"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" />
                                            <telerik:GridDropDownColumn DataField="InventoryCycleDurationID" UniqueName="InventoryCycleDurationID#"
                                                HeaderText="Inventory Cycle Duration" HeaderStyle-Width="200px" DataType="System.Byte"
                                                DataSourceID="dsInventoryCycleDerationID" HeaderStyle-Font-Bold="true" ListTextField="Description"
                                                ListValueField="DurationID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="InventoryCycleDuration" UniqueName="InventoryCycleDuration$"
                                                HeaderText="Inventory Cycle Duration" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDropDownColumn DataField="DisposalTypeID" UniqueName="DisposalTypeID"
                                                HeaderText="Disposal Type" HeaderStyle-Width="200px" DataType="System.Byte" DataSourceID="dsDisposalType"
                                                DefaultInsertValue="0" ListTextField="Description" ListValueField="RetirementTypeID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="DisposalType" UniqueName="DisposalType$" HeaderText="Disposal Type"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridCheckBoxColumn DataField="Disposed" HeaderText="Disposed" DataType="System.Boolean"
                                                ItemStyle-Width="75px" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                                ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="DisposalDate" HeaderStyle-Width="150px" UniqueName="DisposalDate"
                                                HeaderText="Disposal Date" DataType="System.DateTime" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="SaleValue" UniqueName="SaleValue" HeaderText="Sale Value"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.Decimal"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" DefaultInsertValue="0" />
                                            <telerik:GridBoundColumn DataField="SalvageValue" UniqueName="SalvageValue" HeaderText="Salvage Value"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.Decimal"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" DefaultInsertValue="0" />
                                            <telerik:GridBoundColumn DataField="RefDocNumber" UniqueName="RefDocNumber" HeaderText="Ref. Doc. Number"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="RefDocNumber1" UniqueName="RefDocNumber1" HeaderText="Ref. Doc. Number(Org.Lang)"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="Manufacture" UniqueName="Manufacture" HeaderText="Manufacture"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Manufacture1" UniqueName="Manufacture1" HeaderText="Manufacture(Org.Lang)"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="BarCodeNumber" UniqueName="BarCodeNumber" HeaderText="Barcode Number"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="BarCodeNumber1" UniqueName="BarCodeNumber1" HeaderText="Barcode Number(Org.Lang)"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="AssetSerialNumber" UniqueName="AssetSerialNumber"
                                                HeaderText="Asset Serial Number" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="AssetSerialNumber1" UniqueName="AssetSerialNumber1"
                                                HeaderText="Asset Serial Number(Org.Lang)" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="WarrentyNumber" UniqueName="WarrentyNumber" HeaderText="Warranty Number"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="WarrentyNumber1" UniqueName="WarrentyNumber1"
                                                HeaderText="Warranty Number(Org.Lang)" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Model" UniqueName="Model" HeaderText="Model"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Model1" UniqueName="Model1" HeaderText="Model(Org.Lang)"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" DataType="System.String"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.Lang)"
                                                HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false" />
                                            <telerik:GridTemplateColumn UniqueName="Language" HeaderText="Lang.." HeaderStyle-Width="100px"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                <EditItemTemplate>
                                                    <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                                                DataType="System.Int16" HeaderStyle-Width="75px" ReadOnly="true" ItemStyle-Font-Italic="true"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                                HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" ReadOnly="true"/>
                                            <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" HeaderStyle-Width="100px"
                                                HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                DataType="System.DateTime" HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%--<div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblReversalInfo" runat="server" Text="Reversal Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel" Visible="false"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReversalInfo" runat="server" Visible="false">
                <table class="PanelTable">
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
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReversalNumber" runat="server" Text="Reversal number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReversalNumber" runat="server" SkinID="Finance_Text_ReadOnly"
                                AutoPostBack="True" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpReversalDate" runat="server" SkinID="Finance_DTP" TabIndex="22">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="Finance_Text_Remark"
                                TabIndex="23">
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
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="29"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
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
                            Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="23" />
                        <%--ValidationGroup="SavingValidation" --%>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="23" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="24" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="25" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="26" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize"
                            TabIndex="27" OnClick="btnSaveAndAuthorize_Click" />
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
        <asp:SqlDataSource ID="dsInventoryCycleDerationID" runat="server" OnInit="dsInventoryCycleDerationID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsDisposalType" runat="server" OnInit="dsDisposalType_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvAssetClass" runat="server" ControlToValidate="txtAssetClassCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvAssetCode" runat="server" ControlToValidate="txtAssetCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvAssetDescription" runat="server" ControlToValidate="txtAssetDescription"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCapitalizationDate" runat="server" ControlToValidate="dtpCapitalizationDate"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
