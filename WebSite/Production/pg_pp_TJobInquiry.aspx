<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobInquiry.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TJobInquiry" Theme="DentaSoftSkin"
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

            function Open_CaseHoldInformation(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../LinkForms/pg_pp_TJobInquiry_CaseHold.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }

            function Open_JobInOutMovement(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TJobINOutMovement.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }

            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }

            function Open_JobCardPrint(varJobEntryID, varReferenceID, varJobEntryNo, varSource, varStepID) {
                //var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID, "RadWindow1");
                var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID + "&Source=" + varSource + "&StepID=" + varStepID, "RadWindow1");
                // oWnd.setSize(1500, 1500); 
                oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                oWnd.set_visibleTitlebar(true);
                oWnd.set_visibleStatusbar(false);
            }

            function CloseForm() {
                var oWindow = GetRadWindow();
                oWindow.Close();
            }
            function Open_ImageDetailWindow_New(varDBCode, varRowIndex, varModuleSoftwareSubComponent) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varRowIndex + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&DBCode=" + varDBCode, "RadWindow1");
                oWnd.Center();
            }
            function Open_ImageDetailWindow_New1(varPath, varDBCode, varRowIndex, varModuleSoftwareSubComponent) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varRowIndex + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&DBCode=" + varDBCode + "&Path=" + varPath, "RadWindow1");
                oWnd.Center();
            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function DiscardConfirmation(BTN) {
                return confirm("Are you sure you want to " + BTN.value + " this Case?");
            }
            function Open_TicketAttachments(ImpNo) {
                var oWnd = radopen("../TicketManagement/pg_tm_ViewAttachments.aspx?ImpNo=" + ImpNo, "RadWindow1");
                oWnd.Center();
            }

            function Open_UpdateDueDate(varCaseNo, varFlag) {
                var oWnd = radopen("../Production/pg_pp_TJobInquiry.aspx?JobEntry=" + varCaseNo + "&Flag=" + varFlag, "RadWindow1");
                oWnd.Center();
            }
            function Open_Email_Communication(varCustomerID, varImpressionNumber) {

                var oWnd = radopen("../TicketManagement/pg_tm_Email.aspx?ViewOnlyEmail=1&CustID=" + varCustomerID + "&ImpNo=" + varImpressionNumber, "RadWindow2");
                oWnd.Center();
            }

            function Open_ScanDocument(varCode, varCallFromJobInquiry) {
                var oWnd = radopen("../LinkForms/pg_pp_TJobEntry_ScanDocuments.aspx?Code=" + varCode + "&CallFromJobInquiry=" + varCallFromJobInquiry, "RadWindow1");
                oWnd.Center();
            }

            function PrintContact() {
                var previewWnd = window.open('about:blank', '', '', false);
                var sh = '<%= ClientScript.GetWebResourceUrl(grdContactInformation.GetType(),String.Format("Telerik.Web.UI.Skins.{0}.Grid.{0}.css",grdContactInformation.Skin)) %>';
                var styleStr = "<html><head><link href = '" + sh + "' rel='stylesheet' type='text/css'></link></head>";
                var htmlcontent = styleStr + "<body>" + $find('<%= grdContactInformation.ClientID %>').get_element().outerHTML + "</body></html>";
                previewWnd.document.open();
                previewWnd.document.write(htmlcontent);
                previewWnd.document.close();
                previewWnd.print();
                previewWnd.close();
            }

            function PrintAddress() {
                var previewWnd = window.open('about:blank', '', '', false);
                var sh = '<%= ClientScript.GetWebResourceUrl(grdAddressInformation.GetType(),String.Format("Telerik.Web.UI.Skins.{0}.Grid.{0}.css",grdAddressInformation.Skin)) %>';
                var styleStr = "<html><head><link href = '" + sh + "' rel='stylesheet' type='text/css'></link></head>";
                var htmlcontent = styleStr + "<body>" + $find('<%= grdAddressInformation.ClientID %>').get_element().outerHTML + "</body></html>";
                previewWnd.document.open();
                previewWnd.document.write(htmlcontent);
                previewWnd.document.close();
                previewWnd.print();
                previewWnd.close();
            }

            function ShippingAddress() {
                var previewWnd = window.open('about:blank', '', '', false);
                var sh = '<%= ClientScript.GetWebResourceUrl(grdShippingAddress.GetType(),String.Format("Telerik.Web.UI.Skins.{0}.Grid.{0}.css",grdShippingAddress.Skin)) %>';
                var styleStr = "<html><head><link href = '" + sh + "' rel='stylesheet' type='text/css'></link></head>";
                var htmlcontent = styleStr + "<body>" + $find('<%= grdShippingAddress.ClientID %>').get_element().outerHTML + "</body></html>";
                previewWnd.document.open();
                previewWnd.document.write(htmlcontent);
                previewWnd.document.close();
                previewWnd.print();
                previewWnd.close();
            }

            function DisplayPrintButtons() {
                $('#btnPrintAddress').css('display', 'block');
                $('#btnShippingAddress').css('display', 'block');
                $('#btnPrintContact').css('display', 'block');
            }

            function HidePrintButtons() {
                $('#btnPrintAddress').css('display', 'none');
                $('#btnPrintContact').css('display', 'none');
                $('#btnShippingAddress').css('display', 'none');
            }
        </script>

    </telerik:RadScriptBlock>


</head>
<body>
    <form id="frmTJobInquiry" runat="server" defaultbutton="btnrdwinclose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true"
            OnClientShowing="MyClientShowing" OnClientHiding="MyClientHiding">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                       <%-- <telerik:AjaxUpdatedControl ControlID="ChkholdPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemark" UpdatePanelRenderMode="Inline" />--%>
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                       <%-- <telerik:AjaxUpdatedControl ControlID="ChkholdPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemark" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnViewMore">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RescheduleReason" UpdatePanelRenderMode="Inline" />
                       <%--  <telerik:AjaxUpdatedControl ControlID="ChkholdPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemark" UpdatePanelRenderMode="Inline" />--%>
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="ChkholdPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemark" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="lblcase" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                       <%-- <telerik:AjaxUpdatedControl ControlID="ChkholdPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemark" UpdatePanelRenderMode="Inline" />--%>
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                       <%-- <telerik:AjaxUpdatedControl ControlID="ChkholdPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemark" UpdatePanelRenderMode="Inline" />--%>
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                      <%--  <telerik:AjaxUpdatedControl ControlID="ChkholdPayment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemark" UpdatePanelRenderMode="Inline" />--%>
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

                <telerik:AjaxSetting AjaxControlID="txtBranchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="pnlComments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        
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
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBlockCustomer" UpdatePanelRenderMode="Inline" />                        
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
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBlockCustomer" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBlockCustomer" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBlockCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="img1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="ChkholdPayment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRemark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRemark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
                <telerik:AjaxSetting AjaxControlID="lnkbtkJobDispatchDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpJobDispatchDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>




            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" border="0">
            <tr>
                <td style="width: 145px;">
                    <asp:Label ID="lblRecordCount" runat="server" SkinID="ScreenInformation" Text=" "
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Information" style="text-align: center;">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB INQUIRY"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td>&nbsp;
                </td>
                <td class="Screen_Help" align="right" valign="middle">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobInquiry" runat="server">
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
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    TabIndex="1" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" />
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
                            <td>
                                <asp:Label ID="lblPatient" runat="server" Text="Patient" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPatient" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtPatient_TextChanged" TabIndex="5">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPatient" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnPatient_Click" />
                            </td>
                        </tr>
                        <tr id="CustomerTR" runat="server">
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCustomerCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceCustomer" runat="server" Text="Ref. customer" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReferenceCustomerCode" runat="server"
                                    AutoPostBack="true" OnTextChanged="txtReferenceCustomerCode_TextChanged" TabIndex="16">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnReferenceCustomer" TabIndex="-1" Enabled="false" runat="server"
                                    ImageUrl="../Image/Component_Search.png" OnClick="imgbtnReferenceCustomer_Click" />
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
                        <tr runat="server" id="OfficeTR">
                            <td>
                                <asp:Label ID="lblBranchCode" runat="server" Text="Office" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtBranchCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtBranchCode_TextChanged" TabIndex="3">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfBranchID" runat="server" />
                                <asp:ImageButton ID="imgbtnBranchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnBranchCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtBranch" runat="server" SkinID="Pages_Text_ReadOnly" Width="250px"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>

                                <asp:ImageButton ID="img1" runat="server" ImageUrl="../Image/Contact.jpg"
                                    TabIndex="-1" OnClick="img1_Click" Width="20" Height="20" />

                            </td>
                            <td>
                                <asp:Label ID="lblDoctor" runat="server" Text="Doctor" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDoctor" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtDoctor_TextChanged" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDoctor" runat="server" />
                                <asp:ImageButton ID="imgbtndoctor" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtndoctor_Click" />
                            </td>
                            <td>
                                <asp:Label ID="lblBlockCustomer" runat="server" Text="" ForeColor="Red" SkinID="RequiredField"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no." SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtImpressionNo" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="6" OnTextChanged="txtImpressionNo_TextChanged">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfImpressionNo" runat="server" />
                                <asp:HiddenField ID="hdfImpressinReferenceID" runat="server" />
                                <asp:ImageButton ID="imgbtnImpressionNo" runat="server" ImageUrl="../Image/Component_Search.png" Visible="false"
                                    TabIndex="-1" OnClick="imgbtnImpressionNo_Click" />
                            </td>
                            <td>
                                <asp:Label ID="lblJobEntryRefJobNo" runat="server" Text="Alt Job no." SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtJobEntryRefJobNo" runat="server" SkinID="Pages_Text_Withoutwidth"
                                    Width="135px" AutoCompleteType="Disabled" TabIndex="7">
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

                                <telerik:RadDateTimePicker SkinID="Pages_DTP_DT_Miid" ID="dtpexptDeliveryDate" runat="server"
                                    TabIndex="7" Enabled="false">
                                </telerik:RadDateTimePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCaseType" runat="server" Text="Case Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCaseType" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="-1" Width="147px">
                                </telerik:RadTextBox>
                            </td>


                            <td id="lblrx" runat="server">
                                <asp:Label ID="lblRXID" runat="server" Text="View Rx"></asp:Label>
                            </td>
                            <td id="cmbrx" runat="server">
                                <telerik:RadComboBox ID="cmbRXID" runat="server" SkinID="Pages_Combo_WithoutWidth" Visible="false"
                                    TabIndex="8" OnSelectedIndexChanged="cmbRXID_SelectedIndexChanged" AutoPostBack="true"
                                    Width="138px">
                                </telerik:RadComboBox>
                                <asp:HiddenField ID="hdfInCourierNoCode" runat="server" />
                                <asp:Button ID="btnView" runat="server" Text="..." CssClass="btn_TurGreen" />
                                <asp:LinkButton ID="lnkView" runat="server" Text="RX & Card" OnClick="lnkbtnView_Click"></asp:LinkButton>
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
                                <asp:Label ID="lblDueDate" runat="server" Text="New Due Date"></asp:Label>
                            </td>
                            <td>
                                <span style="float: left; width: 100px;">
                                    <telerik:RadDatePicker SkinID="Pages_DTP_WW" ID="dtpDueDate" runat="server" Width="100px"
                                        TabIndex="7">
                                    </telerik:RadDatePicker>
                                </span>
                                <span style="float: none; width: 50px;">
                                    <asp:Label ID="Label93" runat="server" Text="T:"></asp:Label>
                                </span>
                                <span style="float: right; width: 50px;">
                                    <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbTimePart" runat="server" TabIndex="18" Width="50px">
                                        <Items>
                                            <telerik:RadComboBoxItem Value="0" Text="" />
                                            <telerik:RadComboBoxItem Value="4" Text="4 PM" />
                                            <telerik:RadComboBoxItem Value="8" Text="8 PM" />
                                        </Items>
                                    </telerik:RadComboBox>
                                </span>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblJobType" runat="server" Text="Job Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtJobType" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="-1" Width="147px">
                                </telerik:RadTextBox>
                            </td>

                            <td>
                                <asp:Label ID="lblReferenceImpNo" runat="server" Text="Old Impression no."></asp:Label>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnRefImpNo" runat="server" OnClick="lnkbtnRefImpNo_Click"
                                    ForeColor="Red" Font-Bold="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:Label ID="lblRedoReason" runat="server" Text="Redo Reason"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRedoReason" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="-1" Width="133px">
                                </telerik:RadTextBox>
                            </td>

                            <td id="lblReason">
                                <asp:Label ID="lblRescheduleReason" runat="server" Text="Reason For Reschedule"></asp:Label>
                            </td>
                            <td id="lblReasontype">
                                <asp:RadioButtonList ID="RescheduleReason" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="0" Text="H" Selected="False" title="Case was on Hold for Query" bold="true"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="C" Selected="False" title="Office Gave Less Turnaround Time" bold="true"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="T" Selected="False" title="Shipment Delay in Transit" bold="true"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="P" Selected="False" title="Delay in Production" bold="true"></asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status / Progress Detail"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtStatus" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="147px">
                                </telerik:RadTextBox>
                            </td>


                            <td colspan="2">
                                <telerik:RadTextBox ID="txtProgressDetail" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="95.5%">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkDiscard" runat="server" Text="Discard Case" Enabled="false"
                                    TextAlign="Left" />
                            </td>
                           <td>
                                <asp:CheckBox ID="ChkholdPayment" runat="server" Text="Hold Payment" 
                                    TextAlign="Left" visible="false"  />
                               <asp:Label ID="lblcase" runat="server" Text="" ForeColor="Red" SkinID="RequiredField"></asp:Label>
                            </td>
                           
                            <td  colspan="4"  align  ="left">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn_TurGreen"
                            CommandName="Search" OnClick="btnSearch_Click" TabIndex="9" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnViewMore" runat="server" Text="View More" CssClass="btn_TurGreen" Visible="false" OnClick="btnViewMore_Click"
                            TabIndex="9" />
                            
                            </td>
                        </tr>
                       
                    </table>
                </asp:Panel>
            </div>
        </div>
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

                                <asp:Panel ID="pnlHypContent" runat="server"></asp:Panel>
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
                            <td>&nbsp;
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
                                <telerik:RadDateTimePicker ID="dtpJobdeliverydate" runat="server" AutoPostBack="True" Style="width: 100%; color: black;"
                                    SkinID="Pages_DTP_DT_Miid" Enabled="false" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadDateTimePicker>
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

                                <telerik:RadTextBox ID="txtMobileNo" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HyperLink ID="hlnkDeliverytrackingURL" runat="server" Visible="true" TabIndex="5"
                                    Target="_blank" SkinID="none"></asp:HyperLink>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblJobDispatchno" runat="server" Text="Job Dispatch no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtJobDispatchno" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblJobDispatchdate" runat="server" Text="Job Dispatch date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDateTimePicker ID="dptJobDispatchdate" runat="server" AutoPostBack="True"
                                    Style="width: 100%; color: black;" SkinID="Pages_DTP_DT_Miid" Enabled="false" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadDateTimePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblJobDispatchcourier" runat="server" Text=" Job Dispatch courier"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtJobDispatchcourier" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblJobDistrackno" runat="server" Text="Dis. track. no."></asp:Label>
                            </td>
                            <td>

                                <telerik:RadTextBox ID="txtJobMobileNo" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HyperLink ID="hlnkJobDisptchtrackingURL" runat="server" Visible="true" TabIndex="5"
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
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="City"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCity" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDeliveryZoneID" runat="server" />
                            </td>


                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblInvoiceNo" runat="server" Text="Invoice No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtInvoiceNo" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblInvoiceDate" runat="server" Text="Invoice Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpInvoiceDate" runat="server" AutoPostBack="True" Enabled="false"
                                    SkinID="Pages_DTP" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblThirdPartyLab" runat="server" Text="Third Party Lab"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtThirdPartyLab" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Block CSI"></asp:Label>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkBlockDelivery" runat="server" Enabled="false" />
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
                                <asp:Label ID="lblCustomerCourier" runat="server" Text="Cust. courier"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCourier" runat="server" AutoPostBack="True" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerTrackingNo" runat="server" Text="Cust. track. no."></asp:Label>
                            </td>
                            <td>
                                <asp:HyperLink ID="hlnkCustomerTrackingURL" runat="server" Visible="true" TabIndex="5"
                                    Target="_blank" SkinID="none"></asp:HyperLink>
                            </td>
                        </tr>
                        <tr>
                        </tr>
                    </table>
                </div>
            </div>

        </asp:Panel>

        <asp:Panel ID="pnlComments" runat="server">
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
                                    DataFormatString="{0:dd-MM-yyyy}">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="comment" UniqueName="Comment#" HeaderText="Comments"
                                    DataType="System.String" HeaderStyle-Width="600px" HeaderStyle-Font-Bold="true"
                                    Visible="true" ItemStyle-Wrap="true" />

                                <telerik:GridDropDownColumn DataField="AttemptID" UniqueName="AttemptID#" HeaderText="Comment Type"
                                    DataType="System.Byte" HeaderStyle-Width="150px" DataSourceID="dsAttempt" ListTextField="Description"
                                    ListValueField="AttemptID" SortExpression="dsAttempt">
                                </telerik:GridDropDownColumn>

                                <telerik:GridBoundColumn DataField="Comment1" UniqueName="Comment1" HeaderText="Comment1"
                                    Visible="false" HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Product Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    Visible="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime"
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
                                <td style="width: 17%">
                                    <asp:LinkButton ID="lnkbtnScanDocument" Enabled="true" runat="server" Text="Impression Documents"
                                        CssClass="Operation_Button"></asp:LinkButton>
                                </td>

                                <td style="width: 17%" align="center">
                                    <asp:LinkButton ID="lnkbtkJobDispatchDetails" Enabled="true" runat="server" Text="Job Dispatch Details"
                                        CssClass="Operation_Button" OnClick="lnkbtnQunatity_Click"></asp:LinkButton>
                                </td>

                                <td style="width: 17%" align="center">
                                    <asp:LinkButton ID="lnkbtnProductRate" Enabled="true" runat="server" Text="Product Rate"
                                        CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                                </td>

                                <td style="width: 17%" align="center">
                                    <asp:LinkButton ID="lnkbtnJobProgressDetail" Enabled="true" runat="server" Text="Job Progress Detail "
                                        CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                                </td>
                                <td style="width: 17%" align="center">
                                    <asp:LinkButton ID="lnkbtnJobInOutMovement" Enabled="true" runat="server" Text="Job In / Out Movement"
                                        CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                                </td>
                                <td style="width: 15%; display:none;" align="center" >
                                    <asp:LinkButton ID="lnkbtnInvoice" Enabled="true" runat="server" Visible="false" Text="Invoice" CssClass="Operation_Button"
                                        OnClick="lnkbtnInvoice_Click"></asp:LinkButton>
                                </td>
                                <td style="width: 15%" align="center">
                                    <asp:LinkButton ID="lnkbtnviewAttempt" Enabled="true" runat="server" Text="Call Center Detail"
                                        CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                                </td>
                                <td style="width: 15%" align="center">
                                    <asp:LinkButton ID="lnkbtnViewEmails" Enabled="true" runat="server" Text="Email Comm. Detail"
                                        CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                                </td>
                                <td style="width: 17%" align="center">
                                    <asp:LinkButton ID="lnkbtnStageConfiguration" runat="server" Enabled="true" Text="Stage & Teeth Configuration"
                                        CssClass="Operation_Button" Visible="false" OnClick="AnyLink_Click"></asp:LinkButton>
                                </td>
                                <td style="width: 17%" align="center">
                                    <asp:LinkButton ID="lnkbtnMaterialSummary" Enabled="true" runat="server" Text="Material Summary"
                                        CssClass="Operation_Button" OnClick="AnyLink_Click" Visible="false"></asp:LinkButton>
                                </td>
                                <td style="width: 17%" align="center">
                                    <asp:LinkButton ID="lnkbtnCaseHold" Enabled="true" runat="server" Text="Case Hold"
                                        CssClass="Operation_Button" OnClick="AnyLink_Click"></asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
        </asp:Panel>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 300px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="14"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="15">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="16"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="17"></asp:LinkButton>
                        <asp:Button ID="btnDiscard" runat="server" Text="Discard" CssClass="Operation_Button"
                            ForeColor="Green" Font-Bold="true" Width="60px" ValidationGroup="SavingValidation"
                            CommandName="Authorize" OnClick="btnDiscard_Click" OnClientClick="if ( ! DiscardConfirmation(btnDiscard)) return false;"
                            TabIndex="10" />
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="10" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="12" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="13" />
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
                            <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </telerik:RadComboBox>

        <telerik:RadComboBox ID="cmbAddress" runat="server" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false"
            HighlightTemplatedItems="true" DropDownWidth="700px" TabIndex="12" Visible="false">
            <HeaderTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:Label ID="lblInfoAvailableCap1" runat="server" Text="Info exist"></asp:Label>
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:Label ID="lblInfoCodeCap1" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescriptionCap1" runat="server" Text="Description"></asp:Label>
                        </td>
                    </tr>
                </table>
            </HeaderTemplate>
            <ItemTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:CheckBox ID="ckInfoAvailable1" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:Label ID="lblCode1" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescription1" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                            <asp:HiddenField ID="hdfIsDeactivate1" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </telerik:RadComboBox>
        <telerik:RadToolTip ID="tltpDataOffice" Position="TopRight" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="370px" Height="370px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label5" runat="server" Text="Billing Address Information:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline;"></asp:Label>
            <br />
            <telerik:RadGrid ID="grdAddressInformation" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Reports"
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
            <input type="button" id="btnPrintAddress" value="Print Address" onclick="PrintAddress();" class="btn_TurGreen" style="display: none; margin-left: 130px;" />

            <asp:Label ID="Label6" runat="server" Text="Shipping Address Information:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline;"></asp:Label>
            <br />
            <telerik:RadGrid ID="grdShippingAddress" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Reports"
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
            <input type="button" id="btnShippingAddress" value="Shipping Address" onclick="ShippingAddress();" class="btn_TurGreen" style="display: none; margin-left: 130px;" />


            <asp:Label ID="Label4" runat="server" Text="Contact Information:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline;"></asp:Label>
            <br />
            <telerik:RadGrid ID="grdContactInformation" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Reports"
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
            <input type="button" id="btnPrintContact" value="Print Contact" onclick="PrintContact();" class="btn_TurGreen" style="display: none; margin-left: 130px;" />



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

        <telerik:RadToolTip ID="tltpJobDispatchDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="500px" Height="150px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text="Job Dispatch Details : "></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdJobDispatchDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true">
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>

        <asp:SqlDataSource ID="dsAttempt" runat="server" OnInit="dsAttempt_Init"></asp:SqlDataSource>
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
            <asp:RequiredFieldValidator ID="rqfvImpressionNo" runat="server" ControlToValidate="txtImpressionNo" SetFocusOnError="true"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
