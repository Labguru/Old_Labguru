<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobInquiry_Bulk.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TJobInquiry_Bulk" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function Open_MaterialSummary(varID, varReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../General/pg_General_Material_Summary.aspx?ModuleID=" + varID + "&ModuleReferenceID=" + varReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }
            ////            function Open_StageTeethConfiguration(varID, varReferenceID, varModuleSoftwareSubComponentID) {
            ////                var oWnd = radopen("../ProductionPlanning/pg_PP_TStageConfiguration.aspx?ModuleID=" + varID + "&ModuleReferenceID=" + varReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID, "RadWindow1");
            ////                oWnd.Center();
            ////            }

            function Open_StageConfiguration(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varOrganizationUnitID) {
                var oWnd = radopen("../ProductionPlanning/pg_PP_TStageConfiguration.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID, "RadWindow1");
                oWnd.Center();
            }
            function Open_JobProgressDetail(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TProgressDetail.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }
            function Open_InvoiceReport(varIsInvoiceGenerated, strMessage) {
                if (varIsInvoiceGenerated == 0) {
                    alert(strMessage);
                }
                else {
                    var oWnd = radopen("../Reports/rpt_pp_CustomerInvoiceRegister.rpt", "RadWindow1");
                    oWnd.Center();
                }
            }

            function Open_ProductRateInformation(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TProductRate.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }

            function Open_JobInOutMovement(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TJobINOutMovement.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }

            //            function Open_ProductRateInformation(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionID) {
            //                var oWnd = radopen("../ProductionPlanning/pg_pp_TProductRate.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionID=" + varImpressionID, "RadWindow1");
            //                oWnd.Center();
            //            }

            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }

            function CloseForm() {
                var oWindow = GetRadWindow();
                oWindow.Close();
            }
            function Open_ImageDetailWindow_New(varDBCode, varRowIndex, varModuleSoftwareSubComponent) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varRowIndex + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&DBCode=" + varDBCode, "RadWindow1");
                oWnd.Center();
            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function DiscardConfirmation(BTN) {
                return confirm("Are you sure you want to " + BTN.value + " this Case?");
            }
            function Open_TicketAttachments(ID, RefID, Flag, TicketNo, ImpNo) {
                var oWnd = radopen("../TicketManagement/pg_tm_ViewAttachments.aspx?ID=" + ID + "&ReferenceID=" + RefID + "&Flag=" + Flag + "&TicketNo=" + TicketNo + "&ImpNo=" + ImpNo, "RadWindow1");
                oWnd.Center();
            }
                        
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTJobInquiry" runat="server" defaultbutton="btnrdwinclose">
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
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnBulkSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDiscard">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="btnDiscard" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMultipleTxt" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnMultipleSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="btnMultipleSearch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMultipleTxt" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnLanguage">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" />
                    <telerik:AjaxUpdatedControl ControlID="ComponentSearch" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCommentDetailInfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbRXID">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPatient">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtndoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnImpressionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReferenceCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReferenceCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReferenceCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReferenceCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnShowHide">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB INQUIRY"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center" valign="middle">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlMultipleTxt" runat="server">
        <table class="PanelTable" border="0">
            <tr>
                <td colspan="8" style="color: Red">
                    <asp:Label ID="Label2" runat="server" Font-Bold="true" ForeColor="Green" Text="Provide Alternate Job No in Any of the Input box and Search"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <telerik:RadTextBox ID="RadTextBox1" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="1" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox2" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="2" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox3" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="3" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox4" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="4" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox5" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="5" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox6" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="6" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox7" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="7" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox8" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="8" Width="10px">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <telerik:RadTextBox ID="RadTextBox9" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="9" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox10" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="10" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox11" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="11" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox12" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="12" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox13" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="13" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox14" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="14" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox15" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="15" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox16" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="16" Width="10px">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <telerik:RadTextBox ID="RadTextBox17" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="17" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox18" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="18" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox19" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="19" Width="10px">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <telerik:RadTextBox ID="RadTextBox20" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="20" Width="10px">
                    </telerik:RadTextBox>
                </td>
              <%--   <td>
                    <telerik:RadTextBox ID="RadTextBox21" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="20" Width="10px">
                    </telerik:RadTextBox>
                </td>
                 <td>
                    <telerik:RadTextBox ID="RadTextBox22" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="20" Width="10px">
                    </telerik:RadTextBox>
                </td>
                 <td>
                    <telerik:RadTextBox ID="RadTextBox23" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="20" Width="10px">
                    </telerik:RadTextBox>
                </td>
                 <td>
                    <telerik:RadTextBox ID="RadTextBox24" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="20" Width="10px">
                    </telerik:RadTextBox>
                </td>--%>
                <td colspan="4">
                </td>
            </tr>
        </table>
    </asp:Panel>
    <table class="PanelTable" border="0">
        <tr>
            <td align="right">
                <asp:Button ID="btnMultipleSearch" OnClick="btnMultipleSearch_Click" runat="server"
                    Text="Search" CssClass="Button" TabIndex="21" />
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlDetailedInfo" runat="server" Visible="false">
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblDetailInfo" runat="server" Text="Job Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a>
            </h3>
            <div class="Control_Holder">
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
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_Mid" ID="txtOrganizationUnitCode"
                                runat="server" TabIndex="-1" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" Visible="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            <asp:HiddenField ID="hdfTicketNo" runat="server" />
                            <asp:HiddenField ID="hdfTicketID" runat="server" />
                            <asp:HiddenField ID="hdfTicketReferenceID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" S></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomerCode_Click" Visible="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblReferenceCustomer" runat="server" Text="Ref. customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_Mid" ID="txtReferenceCustomerCode"
                                runat="server" AutoPostBack="true" OnTextChanged="txtReferenceCustomerCode_TextChanged"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnReferenceCustomer" TabIndex="-1" Enabled="false" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnReferenceCustomer_Click"
                                Visible="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtReferenceCustomer" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfReferenceCustomerID" runat="server" />
                            <asp:HiddenField ID="hdfIsGroupCustomer" runat="server" />
                            <asp:HiddenField ID="hdfPreferenceFeedBackID" runat="server" />
                            <asp:CheckBox ID="chkInvoiceGenerated" runat="server" Visible="false" />
                            <asp:CheckBox ID="chkJobDeleveted" runat="server" Visible="false" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblBranchCode" runat="server" Text="Office"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBranchCode" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtBranchCode_TextChanged"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfBranchID" runat="server" />
                            <asp:ImageButton ID="imgbtnBranchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnBranchCode_Click" Visible="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBranch" runat="server" SkinID="Pages_Text_ReadOnly" Width="250px"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <img alt="" src="~/Image/Contact.jpg" id="img1" runat="server" width="20" height="20"
                                style="text-align: b; overflow: auto; vertical-align: middle; cursor: pointer;" />
                        </td>
                        <td>
                            <asp:Label ID="lblDoctor" runat="server" Text="Doctor"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDoctor" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtDoctor_TextChanged"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDoctor" runat="server" />
                            <asp:ImageButton ID="imgbtndoctor" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtndoctor_Click" Visible="false" />
                        </td>
                        <td>
                            <asp:Label ID="lblPatient" runat="server" Text="Patient"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPatient" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtPatient_TextChanged"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPatient" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnPatient_Click" Visible="false" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtImpressionNo" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1" OnTextChanged="txtImpressionNo_TextChanged">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfImpressionNo" runat="server" />
                            <asp:HiddenField ID="hdfImpressinReferenceID" runat="server" />
                            <asp:ImageButton ID="imgbtnImpressionNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnImpressionNo_Click" Visible="false" />
                        </td>
                        <td>
                            <asp:Label ID="lblJobEntryRefJobNo" runat="server" Text="Alt Job no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtJobEntryRefJobNo" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblImpressionDate" runat="server" Text="Impression date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpImpressionDate" runat="server" SkinID="Pages_DTP" Enabled="false"
                                TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblexptDeliveryDate" runat="server" Text="Exp. delivery dt."></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadDatePicker ID="dtpexptDeliveryDate" runat="server" AutoPostBack="True"
                                SkinID="Pages_DTP" Enabled="false" AutoCompleteType="Disabled" TabIndex="7">
                            </telerik:RadDatePicker>--%>
                            <telerik:RadDateTimePicker SkinID="Pages_DTP_DT_Miid" ID="dtpexptDeliveryDate" runat="server"
                                TabIndex="7" Enabled="false">
                            </telerik:RadDateTimePicker>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblJobType" runat="server" Text="Job Type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtJobType" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblRXID" runat="server" Text="RXID"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbRXID" runat="server" SkinID="Pages_Combo" TabIndex="8"
                                OnSelectedIndexChanged="cmbRXID_SelectedIndexChanged" AutoPostBack="true">
                            </telerik:RadComboBox>
                            <asp:HiddenField ID="hdfInCourierNoCode" runat="server" />
                            <asp:Button ID="btnView" runat="server" Text="..." />
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Pages_DTP" Enabled="false"
                                TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblDueDate" runat="server" Text="New Due Date" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDateTimePicker SkinID="Pages_DTP_DT_Miid" ID="dtpDueDate" runat="server"
                                TabIndex="7" Visible="false">
                            </telerik:RadDateTimePicker>
                            <%-- <telerik:RadDatePicker ID="dtpDueDate" runat="server"  SkinID="Pages_DTP"
                                 AutoCompleteType="Disabled" TabIndex="7" Visible="false">
                            </telerik:RadDatePicker>--%>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" align="center">
                            <asp:Button ID="btnSearch" runat="server" Text="Search Detail" CssClass="Button"
                                CommandName="Search" OnClick="btnSearch_Click" TabIndex="9" Visible="false" />
                        </td>
                        <td align="left">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnShowHide" runat="server" Text="Show/Hide Detail Information" OnClick="btnShowHide_click"
                                CssClass="Button" TabIndex="9" Visible="false" />
                        </td>
                        <td>
                            <asp:Label ID="lblJobProgressDetail" runat="server" Text="Job Progress Detail" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <asp:LinkButton ID="lnkJobProgressDetail" runat="server" CssClass="Operation_Button"
                                TabIndex="9" Visible="false"></asp:LinkButton>
                            <asp:LinkButton ID="lnkJobProgress" runat="server" PostBackUrl="" Text="View" CssClass="Operation_Button"
                                Visible="false"></asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCollectJobNumber" runat="server" Text="Collect job no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCollectJobNumber" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCollectJobDate" runat="server" Text="Collect job date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpCollectJobDate" runat="server" AutoPostBack="True"
                                SkinID="Pages_DTP" Enabled="false" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblCollectCourier" runat="server" Text="Collect courier"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCollectCourier" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCollectTrackingNo" runat="server" Text="Col. track. no."></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadTextBox ID="txtCollectTranckingNo" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>--%>
                            <asp:HyperLink ID="hlnkCollectTranckingURL" runat="server" Visible="true" TabIndex="5"
                                Target="_blank" SkinID="none"></asp:HyperLink>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDispatchJobno" runat="server" Text="Dispatch no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDispatchJobno" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDispatchDate" runat="server" Text="Dispatch date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpDispatchDate" runat="server" AutoPostBack="True" SkinID="Pages_DTP"
                                Enabled="false" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblDispatchCourier" runat="server" Text="Dispatch courier"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDispatchCourier" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lbltrackingno" runat="server" Text="Disp. track. no."></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadTextBox ID="txttrackingno" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>--%>
                            <asp:HyperLink ID="hlnkTrackingURL" runat="server" Visible="true" TabIndex="5" Target="_blank"
                                SkinID="none"></asp:HyperLink>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblAcceptno" runat="server" Text="Accept no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAcceptno" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblAcceptDate" runat="server" Text="Accept date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpAcceptDate" runat="server" AutoPostBack="True" SkinID="Pages_DTP"
                                Enabled="false" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblAcceptOrgUnit" runat="server" Text="Accept Org.Unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAcceptOrgUnit" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDispatchOrgUnit" runat="server" Text="Disp. Org.Unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDispatchOrgUnit" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lbljobDeliveryno" runat="server" Text="Delivery no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtjobDeliveryno" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblJobdeliverydate" runat="server" Text="Delivery date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpJobdeliverydate" runat="server" AutoPostBack="True"
                                SkinID="Pages_DTP" Enabled="false" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblDeliveryCourier" runat="server" Text="Delivery courier"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDeliveryCourier" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDeliverytrackingno" runat="server" Text="Del. track. no."></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadTextBox ID="txtDeliverytrackingno" runat="server" AutoPostBack="True"
                                SkinID="Pages_Text_ReadOnly_Mid" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>--%>
                            <asp:HyperLink ID="hlnkDeliverytrackingURL" runat="server" Visible="true" TabIndex="5"
                                Target="_blank" SkinID="none"></asp:HyperLink>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblFinishJobno" runat="server" Text="Finish job no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtFinishJobno" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblFinishJobDate" runat="server" Text="Finish job date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpFinishJobDate" runat="server" AutoPostBack="True" Enabled="false"
                                SkinID="Pages_DTP" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblAcceptingOrgUnit" runat="server" Text="Accepting Org.Unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAcceptingOrgUnit" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <%--<td colspan="2">
                            <asp:HyperLink ID="lnkbtnTrackingUrl" runat="server" Visible="true" TabIndex="5" Target="_blank" SkinID="none"></asp:HyperLink>
                            <asp:HyperLink ID="HyperLink1" runat="server" Visible="true" TabIndex="5" Target="_blank" SkinID="none"></asp:HyperLink>
                        </td>--%>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerDeliveryno" runat="server" Text="Cust.delivery no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerDeliveryno" runat="server" AutoPostBack="True"
                                SkinID="Pages_Text_ReadOnly_Mid" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerServiceInvoiceID" runat="server" />
                            <asp:HiddenField ID="hdfCustomerServiceInvoiceReferenceID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerDeliveryDate" runat="server" Text="Cust.delivery dt."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpCustomerDeliveryDate" runat="server" AutoPostBack="True"
                                SkinID="Pages_DTP" Enabled="false" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtStatus" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerCourier" runat="server" Text="Cust. courier"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCourier" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblProgressDetail" runat="server" Text="Progress detail"></asp:Label>
                        </td>
                        <td colspan="4">
                            <telerik:RadTextBox ID="txtProgressDetail" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                AutoCompleteType="Disabled" TabIndex="-1" Width="95.5%">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkDiscard" runat="server" Text="Discard Case" Enabled="false"
                                TextAlign="Left" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerTrackingNo" runat="server" Text="Cust. track. no."></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadTextBox ID="txtCustomerTrackingNo" runat="server" AutoPostBack="True"
                                SkinID="Pages_Text_ReadOnly_Mid" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>--%>
                            <asp:HyperLink ID="hlnkCustomerTrackingURL" runat="server" Visible="true" TabIndex="5"
                                Target="_blank" SkinID="none"></asp:HyperLink>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblCommentsDetail" runat="server" Text="Comments Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a>
            </h3>
            <div class="Control_Holder">
                <telerik:RadGrid ID="grdCommentDetailInfo" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width"
                    OnNeedDataSource="grdCommentDetailInfo_NeedDataSource" OnPreRender="grdCommentDetailInfo_PreRender"
                    OnItemCommand="grdCommentDetailInfo_ItemCommand" OnItemDataBound="grdCommentDetailInfo_ItemDataBound"
                    OnItemCreated="grdCommentDetailInfo_ItemCreated" Height="200px">
                    <MasterTableView CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                TabIndex="9">
                            </asp:LinkButton>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblFixedColumnText" Text="Selected Comment: " runat="server" SkinID="No_Skin"></asp:Label>
                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                        </CommandItemTemplate>
                        <Columns>
                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                            </telerik:GridEditCommandColumn>
                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                            </telerik:GridButtonColumn>
                            <telerik:GridNumericColumn DataField="CommentID" UniqueName="CommentID" Visible="false"
                                ReadOnly="true" NumericType="Number" />
                            <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                Visible="false" ReadOnly="true" NumericType="Number" />
                            <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" Visible="false"
                                NumericType="Number" />
                            <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                Visible="false" NumericType="Number" />
                            <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                NumericType="Number" />
                            <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                Visible="false" NumericType="Number" />
                            <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="JobEntryNo"
                                HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" Visible="false" />
                            <telerik:GridDateTimeColumn DataField="CommentDate" UniqueName="CommentDate#" HeaderText="Comment Date"
                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                 DataFormatString="{0:dd-MM-yyyy}" >
                            </telerik:GridDateTimeColumn>
                            <telerik:GridBoundColumn DataField="comment" UniqueName="Comment#" HeaderText="Comments"
                                DataType="System.String" HeaderStyle-Width="600px" HeaderStyle-Font-Bold="true"
                                Visible="true" ItemStyle-Wrap="true" />
                            <telerik:GridBoundColumn DataField="Comment1" UniqueName="Comment1" HeaderText="Comment1"
                                Visible="false" HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" />
                            <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                NumericType="Number" />
                            <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Product Code"
                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" />
                            <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" />
                            <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                NumericType="Number" />
                            <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" />
                            <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" />
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                Visible="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime"
                                HeaderStyle-Width="150px" />
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td style="width: 17%" align="center">
                                <asp:LinkButton ID="lnkbtnStageConfiguration" runat="server" Enabled="true" Text="Stage & Teeth Configuration"
                                    CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                            </td>
                            <td style="width: 17%" align="center">
                                <asp:LinkButton ID="lnkbtnMaterialSummary" Enabled="true" runat="server" Text="Material Summary"
                                    CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                            </td>
                            <td style="width: 17%" align="center">
                                <asp:LinkButton ID="lnkbtnProductRate" Enabled="true" runat="server" Text="Product Rate"
                                    CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                            </td>
                            <%-- </tr>
                        <tr>--%>
                            <td style="width: 17%" align="center">
                                <asp:LinkButton ID="lnkbtnJobProgressDetail" Enabled="true" runat="server" Text="Job Progress Detail "
                                    CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                            </td>
                            <td style="width: 17%" align="center">
                                <asp:LinkButton ID="lnkbtnJobInOutMovement" Enabled="true" runat="server" Text="Job In / Out Movement"
                                    CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                            </td>
                            <td style="width: 15%" align="center">
                                <asp:LinkButton ID="lnkbtnInvoice" Enabled="true" runat="server" Text="Invoice" CssClass="Operation_Button"
                                    OnClick="lnkbtnInvoice_Click"></asp:LinkButton>
                            </td>
                            <td style="width: 15%" align="center">
                                <asp:LinkButton ID="lnkbtnviewAttempt" Enabled="false" runat="server" Text="Call Center Detail"
                                    CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlBulkSearch" runat="server" Visible="false">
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
                <td class="TD1">
                </td>
            </tr>
            <tr>
                <td>
                    <asp:FileUpload ID="fuBtnUpload" runat="server" />
                </td>
                <td>
                    <asp:Button ID="btnBulkSearch" OnClick="btnBulkSearch_Click" runat="server" Text="Search in Bulk"
                        CssClass="Button" TabIndex="9" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 300px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                        CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="22"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="13">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                        CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="24"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="25"></asp:LinkButton>
                    <asp:Button ID="btnDiscard" runat="server" Text="Discard" CssClass="Operation_Button"
                        ForeColor="Green" Font-Bold="true" Width="60px" ValidationGroup="SavingValidation"
                        CommandName="Authorize" OnClick="btnDiscard_Click" OnClientClick="if ( ! DiscardConfirmation(btnDiscard)) return false;"
                        TabIndex="26" />
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="27" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="28" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="13" />
                </asp:Panel>
                <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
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
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <telerik:RadComboBox ID="cmbContact" runat="server" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false"
        HighlightTemplatedItems="true" DropDownWidth="700px" TabIndex="12" Visible="false">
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
                        <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'>
                        </asp:HiddenField>
                    </td>
                </tr>
            </table>
        </ItemTemplate>
    </telerik:RadComboBox>
    <telerik:RadToolTip ID="tltpDataOffice" Position="TopRight" Animation="Resize" runat="server"
        IsClientID="true" ManualClose="true" Skin="Web20" Width="300px" Height="130px"
        ShowEvent="OnClick" TargetControlID="img1" ContentScrolling="Auto">
        <telerik:RadGrid ID="grdContactInformation" runat="server" AutoGenerateColumns="false"
            TabIndex="-1" AllowMultiRowEdit="true">
            <MasterTableView ShowHeader="true">
                <Columns>
                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Charvalue" UniqueName="Charvalue" HeaderText="Description"
                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </telerik:RadToolTip>
    <telerik:RadToolTip ID="tltpDataHistory" Position="Center" Animation="Slide" runat="server"
        IsClientID="true" ManualClose="true" Skin="Web20" Width="700px" Height="100px"
        ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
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
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvImpressionNo" runat="server" ControlToValidate="txtImpressionNo"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
