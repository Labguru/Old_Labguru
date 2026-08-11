<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pm_acc_TSupplierAdvance.aspx.cs"
    Inherits="DentaSoft.Account.pg_pm_acc_TSupplierAdvance" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scrippg_pm_acc_TSupplierAdvancets/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_PP_TDocuments(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varPageNameForUploadFiles, varPageID, varFormName, varFolderID) {
                var oWnd = GetRadWindow().get_windowManager().open("General/pg_General_TUploadDocuments.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID + "&PageNameForUploadFiles=" + varPageNameForUploadFiles + "&PageID=" + varPageID + "&FormName=" + varFormName + "&FolderID=" + varFolderID, "rdWinLinkPage");
                oWnd.Cente
                ClientShow(oWnd);
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmSupplierAdvance" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            OnAjaxRequest="ajxmngr_AjaxRequest" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayMode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayMode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayMode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayMode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveAndProcess">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveAndProcess_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierAdvanceNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvSupplierAdvanceNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationunitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfNumberingTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierAdvanceNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPurchasingOrgCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchasingOrgID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasingOrgDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOU" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSupplierVoucherType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbSupplierVoucherType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierAdvanceNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvSupplierAdvanceNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranchDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranchDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierBranch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranchDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSupplierBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSupplierBranch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranchDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSupplierBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierName">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBankCashCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbPaymentRoute">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblBankCash" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPayMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInstrumentNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInstrumentDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtInstrumentNumber" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtInstrumentDate" UpdatePanelRenderMode="Inline" />--%>
                        <%--<telerik:AjaxUpdatedControl ControlID="txtBankCharges" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtNetPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbPayMode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbPayMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInstrumentNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInstrumentDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtInstrumentNumber" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtInstrumentDate" UpdatePanelRenderMode="Inline" />--%>
                        <%-- <telerik:AjaxUpdatedControl ControlID="txtBankCharges" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtNetPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtInstrumentDate">
                    <UpdatedControls>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="txtBankCharges">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBankCharges" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNetPayment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtPayAmount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvPaymentAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbPayCurrency">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbPayCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSupplierAdvanceNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierAdvanceNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="txtProcessedReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProcessedReversal">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <%--<telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBankCash" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInstrumentNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInstrumentDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvInstrumentDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvInstrumentNumber" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="cmbReferencedocumenttype">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocNoForm">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocDateFromID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNoForm" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefdatefrom" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefdatefrom">
                    <UpdatedControls>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocNoTo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocDateToID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNoTo" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefdateto" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefdateto">
                    <UpdatedControls>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInvoiceToSupplier">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierBranchDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvSupplierName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSupplierName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSupplierBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProcessedReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDocumentInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpRequestDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierAdvancePaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRefDocInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTotalAmountInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPayMode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SUPPLIER ADVANCE PAYMENT"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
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
                            AutoCompleteType="Disabled" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                            Width="50px" TabIndex="-1"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="-1"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                            CssClass="Operation_Button" CommandName="GoToRecord" TabIndex="-1"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_Top" runat="server">
                        <asp:Button ID="btnAccountEffect_Top" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                            OnClick="btnAccountEffect_Click" TabIndex="-1" CssClass="Operation_Button" Visible="false"
                            CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                            OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="11" ValidationGroup="SavingValidation" />
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation"
                            OnClick="btnSave_Click" CommandName="Save" TabIndex="-1" />
                        <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click"
                            TabIndex="-1" />
                        <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                            TabIndex="-1" />
                        <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                            TabIndex="-1" />
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                            TabIndex="-1" />
                        <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndAuthorize" Visible="false"
                            ValidationGroup="SavingValidation" TabIndex="-1" />
                        <asp:Button ID="btnSaveAndProcess_Top" runat="server" Text="Save & Process." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndProcess" ValidationGroup="SavingValidation"
                            TabIndex="-1" Visible="false" />
                        <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="-1" OnClick="btnLanguage_Click" />
                        <asp:HiddenField ID="dtpOperationalDate_Top"  runat="server" /> 

                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlSupplierAdvancePaymentInformation" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblOrganizationunitcode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                    AutoPostBack="true" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationunit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationunit_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfOrganizationunitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationunitdescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSupplierVoucherType" runat="server" Text="Voucher type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbSupplierVoucherType" runat="server" SkinID="Finance_Combo"
                                    Enabled="false" TabIndex="2">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingSystem" runat="server" SkinID="Finance_Combo"
                                    HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged"
                                    TabIndex="3">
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
                                <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfNumberingTypeID" runat="server" />
                                <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                                <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSupplierAdvanceNumber" runat="server" Text="Voucher number" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSupplierAdvanceNumber" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="4" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSupplierAdvanceNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSupplierAdvanceNumber_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfSupplierAdvanceNumberID" runat="server" />
                                <asp:HiddenField ID="hdfrefrenceID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblRequestDate" runat="server" Text="Voucher date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                            <asp:TextBox ID="txtRequestDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="5" />
                            <asp:Calendar ID="calRequestDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calRequestDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceRequestDate" runat="server" TargetControlID="txtRequestDate"
                                PopupControlID="calRequestDate" BehaviorID="RequestDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpRequestDate" runat="server" SkinID="Finance_DTP" TabIndex="5" AutoPostBack="true" OnSelectedDateChanged="dtpRequestDate_SelectedDateChanged">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblStatusSet" runat="server"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo" TabIndex="6"
                                    Visible="false">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Reference entry no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="7" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="8" />
                            <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_DTP" TabIndex="8">
                                </telerik:RadDatePicker>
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
                <asp:Panel runat="server" ID="pnlPaymentInformation">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblInvoiceToSupplier" runat="server" Text="Supplier type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbInvoiceToSupplier" runat="server" SkinID="Finance_Combo"
                                    TabIndex="9" AutoPostBack="true" OnSelectedIndexChanged="cmbInvoiceToSupplier_SelectedIndexChanged" Enabled="false" />
                            </td>
                            <td>
                                <asp:Label ID="lblSupplierCode" runat="server" Text="Supplier" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSupplierCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtSupplierCode_TextChanged" TabIndex="10"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSupplierCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSupplierCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSupplierDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSupplierID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSupplierName" runat="server" Text="Supplier name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSupplierName" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="11" ReadOnly="true" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSupplierName" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSupplierName_Click" TabIndex="-1" />
                            </td>
                            <td>
                                <asp:Label ID="lblSupplierBranch" runat="server" Text="Supplier branch"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSupplierBranch" runat="server" AutoPostBack="True" OnTextChanged="txtSupplierBranch_TextChanged"
                                    SkinID="Finance_Text_Mid" TabIndex="12" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSupplierBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSupplierBranch_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSupplierBranchDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSupplierBranchID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPayCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayCurrency" runat="server" SkinID="Finance_Combo" AutoPostBack="True"
                                    OnSelectedIndexChanged="cmbPayCurrency_SelectedIndexChanged" TabIndex="13">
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
                                <telerik:RadTextBox ID="txtExchangeRate" runat="server" SkinID="Finance_Text_Mid_ExchangeRate"
                                    AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="14">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPaymentRoute" runat="server" Text="Payment route" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPaymentRoute" runat="server" SkinID="Finance_Combo" AutoPostBack="True"
                                    OnSelectedIndexChanged="cmbPaymentRoute_SelectedIndexChanged" TabIndex="15">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblBankCash" runat="server" Text="Bank / Cash "></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtBankCashCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtBankCashCode_TextChanged" TabIndex="16"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnBankCashCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnBankCashCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtBankCashDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfBankID" runat="server" />
                                <asp:HiddenField ID="hdfCashID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPayMode" runat="server" Text="Payment mode" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayMode" runat="server" SkinID="Finance_Combo" OnSelectedIndexChanged="cmbPaymentMode_SelectedIndexChanged"
                                    AutoPostBack="true" TabIndex="17">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPaymentDueDate" runat="server" Text="Payment due date"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtPaymentDueDate" runat="server" AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged"
                                SkinID="Finance_TextBox_For_Date" TabIndex="19" />
                            <asp:Calendar ID="calPaymentDueDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calPaymentDueDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pcePaymentDueDate" runat="server" TargetControlID="txtPaymentDueDate"
                                PopupControlID="calPaymentDueDate" BehaviorID="PaymentDueDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpPaymentDueDate" runat="server" SkinID="Finance_DTP" TabIndex="18">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblInstrumentNumber" runat="server" Text="Instrument number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtInstrumentNumber" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="19" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblInstrumentDate" runat="server" Text="Instrument date"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtInstrumentDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" ReadOnly="true"
                                TabIndex="21" />
                            <asp:Calendar ID="calInstrumentDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calInstrumentDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceInstrumentDate" runat="server" TargetControlID="txtInstrumentDate"
                                PopupControlID="calInstrumentDate" BehaviorID="InstrumentDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpInstrumentDate" runat="server" SkinID="Finance_DTP" TabIndex="20">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblBankDate" runat="server" Text="Bank date"></asp:Label>
                            </td>
                           <%-- <td>
                                <asp:TextBox ID="txtBankDate" runat="server" SkinID="Finance_TextBox_For_Date" ReadOnly="true"
                                    TabIndex="-1" />
                            </td>--%>
                             <td>
                                <telerik:RadDatePicker ID="txtBankDate" Enabled="false" runat="server" SkinID="Finance_DTP" TabIndex="-1">
                                </telerik:RadDatePicker>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPayAmount" runat="server" Text="Payment amount" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPayAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_2"
                                    AutoPostBack="true" OnTextChanged="txtPayAmount_TextChanged" EnabledStyle-HorizontalAlign="Right"
                                    TabIndex="21">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNetPayment" runat="server" Text="Net payment"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNetPayment" runat="server" SkinID="Finance_Text_ReadOnly_Without_Width"
                                    Width="80%" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblBankCharges" runat="server" Text="Bank charges" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtBankCharges" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_2"
                                    AutoPostBack="true" OnTextChanged="txtBankCharges_TextChanged" EnabledStyle-HorizontalAlign="Right"
                                    TabIndex="22" Visible="false">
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
                    <asp:Label ID="lblSectionHeader4" runat="server" Text="Reference Document Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlRefDocInfo" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblRefDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbReferencedocumenttype" runat="server" SkinID="Finance_Combo"
                                    TabIndex="23" OnSelectedIndexChanged="cmbReferencedocumenttype_SelectedIndexChanged"
                                    AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocNoForm" runat="server" Text="Ref. doc. no. from"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefDocNoForm" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="24" AutoPostBack="true" OnTextChanged="txtRefDocNoForm_TextChanged"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRefDocNoForm" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnRefDocNoForm_Click" />
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocNoTo" runat="server" Text="Ref. doc. no. to"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefDocNoTo" runat="server" SkinID="Finance_Text_Mid" TabIndex="25"
                                    AutoPostBack="true" OnTextChanged="txtRefDocNoTo_TextChanged" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRefDocNoTo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnRefDocNoTo_Click" />
                                <%--<asp:HiddenField ID="HiddenField2" runat="server" />--%>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRefDocDateFrom" runat="server" Text="Ref. doc. date from"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtRefdatefrom" runat="server" AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged"
                                SkinID="Finance_TextBox_For_Date" TabIndex="26" />
                            <asp:Calendar ID="calRefdatefrom" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calRefdatefrom_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceRefdatefrom" runat="server" TargetControlID="txtRefdatefrom"
                                PopupControlID="calRefdatefrom" BehaviorID="Refdatefrom" />
                            <asp:HiddenField ID="hdfRefDocDateFromID" runat="server" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpRefdatefrom" runat="server" SkinID="Finance_DTP" TabIndex="26">
                                </telerik:RadDatePicker>
                                <asp:HiddenField ID="hdfRefDocDateFromID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocDateTo" runat="server" Text="Ref. doc. date to"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtRefdateto" runat="server" AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged"
                                SkinID="Finance_TextBox_For_Date" TabIndex="27" />
                            <asp:Calendar ID="calRefdateto" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calRefdateto_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceRefdateto" runat="server" TargetControlID="txtRefdateto"
                                PopupControlID="calRefdateto" BehaviorID="Refdateto" />
                            <asp:HiddenField ID="hdfRefDocDateToID" runat="server" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpRefdateto" runat="server" SkinID="Finance_DTP" TabIndex="27">
                                </telerik:RadDatePicker>
                                <asp:HiddenField ID="hdfRefDocDateToID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPurchasingOrgCode" runat="server" Text="Purchasing org."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPurchasingOrgCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtPurchasingOrgCode_TextChanged" TabIndex="28"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPurchasingOrgCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnPurchasingOrgCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtPurchasingOrgDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfPurchasingOrgID" runat="server" />
                                <asp:HiddenField ID="hdfOU" runat="server" />
                                <asp:HiddenField ID="hdfCompany" runat="server" />
                            </td>
                            <td colspan="2" style="padding-right: 3%;" align="right">
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="29" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader5" runat="server" Text="Document Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel">
                    </asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdDocumentInformation" runat="server" SkinID="Finance_Grid_Without_Height"
                                Height="250px" OnNeedDataSource="grdDocumentInformation_NeedDataSource" OnItemDataBound="grdDocumentInformation_ItemDataBound"
                                OnItemCreated="grdDocumentInformation_ItemCreated" OnPreRender="grdDocumentInformation_PreRender"
                                AllowMultiRowEdit="true" TabIndex="30">
                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="grdDocumentInformation_ToggleRowSelection" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdDocumentInformation_ToggleSelectedState" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="SupplierAdvanceDetailID" UniqueName="SupplierAdvanceDetailID"
                                            Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="SupplierAdvanceID" UniqueName="SupplierAdvanceID"
                                            Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID"
                                            Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Ref. Doc. No."
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="RefDocDate" UniqueName="RefDocDate" HeaderText="Document Date"
                                            DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="RefDocAmount" UniqueName="RefDocAmount" HeaderText="Document Amount"
                                            DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <telerik:GridBoundColumn DataField="AdvancePaid" UniqueName="AdvancePaid" HeaderText="Advance Confirmed"
                                            DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                            ItemStyle-HorizontalAlign="Right" />
                                        <telerik:GridBoundColumn DataField="PayAmount" UniqueName="PayAmount#" HeaderText="Pay Amount"
                                            DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwareSubComponent" UniqueName="RefDocSoftwareSubComponent"
                                            HeaderText="Document Type" HeaderStyle-Width="150px" DataType="System.String"
                                            HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                            DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime"
                                            HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                            DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlTotalAmountInfo" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td>
                                <asp:Label ID="lblTotalAmount" Text="Total doc. amount" runat="server"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTotalAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                    TabIndex="-1" NumberFormat-DecimalDigits="4" ReadOnly="true" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display: none">
            <div class="Control_Holder">
                <asp:Panel ID="pnlReversalInfo" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                            <asp:TextBox ID="txtReversalDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="31" />
                            <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                PopupControlID="calReversalDate" BehaviorID="ReversalDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpReversalDate" runat="server" SkinID="Finance_DTP" TabIndex="31">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                    TabIndex="32" AutoCompleteType="Disabled" Width="95%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlProcessedReverse" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr style="display: none">
                            <td>
                                <asp:Label ID="lblProcessedReversal" runat="server" Text="Processed reversal number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtProcessedReversalNumber" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" TabIndex="33" OnTextChanged="txtProcessedReversalNumber_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnProcessedReversal" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnProcessedReversal_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfProcessedReversalID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblProcessedReversalDate" runat="server" Text="Processed reversal date"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                            <asp:TextBox ID="txtProcessedReversalDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="34" />
                            <asp:Calendar ID="calProcessedReversalDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calProcessedReversalDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceProcessedReversalDate" runat="server" TargetControlID="txtProcessedReversalDate"
                                PopupControlID="calProcessedReversalDate" BehaviorID="ProcessedReversalDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpProcessedReversalDate" runat="server" SkinID="Finance_DTP" TabIndex="34">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr style="display: none">
                            <td>
                                <asp:Label ID="lblProcessedReversalRemark" runat="server" Text="Processed reversal remark"></asp:Label>
                            </td>
                            <td colspan="5">
                                <telerik:RadTextBox ID="txtProcessedReversalRemark" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                    TabIndex="35" AutoCompleteType="Disabled" Width="97%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRemark" runat="server" Text="Remarks"></asp:Label>
                            </td>
                            <td colspan="5">
                                <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                    AutoCompleteType="Disabled" TabIndex="36" Width="97%">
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
                    <asp:Label ID="lblSectionHeader6" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <%-- <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    TabIndex="36" CssClass="Operation_Button"></asp:LinkButton>
                            </td>--%>
                            <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Upload Documents"
                                    CssClass="Operation_Button" TabIndex="36"></asp:LinkButton>
                            </td>
                            <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnCostCenterDetail" runat="server" Text="Define Cost Center"
                                    TabIndex="37" CssClass="Operation_Button" OnClick="lnkbtnCostCenterDetail_Click"></asp:LinkButton>
                            </td>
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
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="44"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            AutoPostBack="true" OnTextChanged="txtRecord_TextChanged" TabIndex="45">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"
                            TabIndex="46"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="47"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="48"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnAccountEffect" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                            OnClick="btnAccountEffect_Click" TabIndex="10" CssClass="Operation_Button" Visible="false"
                            CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="11" ValidationGroup="SavingValidation" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" TabIndex="37" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click"
                            TabIndex="38" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                            TabIndex="39" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                            TabIndex="-1" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                            TabIndex="40" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndAuthorize"
                            ValidationGroup="SavingValidation" Visible="false" TabIndex="41" />
                        <asp:Button ID="btnSaveAndProcess" runat="server" Text="Save & Process." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndProcess" Visible="false"
                            ValidationGroup="SavingValidation" TabIndex="42" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="43" OnClick="btnLanguage_Click" Visible="false" />
                         <asp:HiddenField ID="dtpOperationalDate"  runat="server"   />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel">
                    </asp:Label></a></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="MetaCube_vSummary" />
                            <asp:ValidationSummary ID="vGetDetailSummary" runat="server" ValidationGroup="GetValidation"
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="120px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="Auto">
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
                <tr style ="display:none;">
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
                <tr style ="display:none;">
                    <td align="right">
                        <asp:Label ID="lblProcessedReversedByCap" runat="server" Text="Process reversed by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblProcessedReversedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblProcessedReversedDateCap" runat="server" Text="Process reversal dt. : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblProcessedReversedDate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpAccountEffect" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="380px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label8" runat="server" Text="Account Transaction Effect:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>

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
                    <td colspan="8">
                        <telerik:RadGrid ID="grdAccountEffect" runat="server" AutoGenerateColumns="false" SkinID="Finance_Grid_Without_Height"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Account Effect">
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Type" UniqueName="Type" HeaderText="Type" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="RefDocNumber" UniqueName="RefDocNumber" HeaderText="Transaction No." ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Account Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Account" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TransactionExchangeRate" UniqueName="TransactionExchangeRate" HeaderText="Exchange Rate"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Debit/Credit" UniqueName="Debit/Credit" HeaderText="Debit/Credit"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="LocalAmount" UniqueName="LocalAmount" HeaderText="Amount in Local "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>

                    <td colspan="2">
                        <asp:Label ID="Label4" runat="server" Text="Total Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdTotalDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label3" runat="server" Text="Total Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdTotalCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationunit" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSupplierVoucherType" runat="server" ControlToValidate="cmbSupplierVoucherType"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingSystem"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSupplierAdvanceNumber" runat="server" ControlToValidate="txtSupplierAdvanceNumber"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRequestDate" runat="server" ControlToValidate="dtpRequestDate"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%-- <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvInvoiceToSupplier" runat="server" ControlToValidate="cmbInvoiceToSupplier"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSupplierName" runat="server" ControlToValidate="txtSupplierName"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqvfSupplierCode" runat="server" ControlToValidate="txtSupplierCode"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbPayCurrency"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvExchangeRate" runat="server" ControlToValidate="txtExchangeRate"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvPaymentRoute" runat="server" ControlToValidate="cmbPaymentRoute"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvBankCash" runat="server" ControlToValidate="txtBankCashCode"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCmbPayMode" runat="server" ControlToValidate="cmbPayMode"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvInstrumentNumber" runat="server" ControlToValidate="txtInstrumentNumber"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvInstrumentDate" runat="server" ControlToValidate="dtpInstrumentDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvPaymentAmount" runat="server" ControlToValidate="txtPayAmount"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvGetInvoiceToSupplier" runat="server" ControlToValidate="cmbInvoiceToSupplier"
            Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvGetSupplierName" runat="server" ControlToValidate="txtSupplierName"
            Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvGetSupplierCode" runat="server" ControlToValidate="txtSupplierCode"
            Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvGetCurrency" runat="server" ControlToValidate="cmbPayCurrency"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvGetRefDocType" runat="server" ControlToValidate="cmbReferencedocumenttype"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>
            <%-- <asp:RequiredFieldValidator ID="rqfvReversalDate" runat="server" ControlToValidate="dtpReversalDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvProcessReversalDate" runat="server" ControlToValidate="dtpProcessedReversalDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"
                Enabled="false"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
