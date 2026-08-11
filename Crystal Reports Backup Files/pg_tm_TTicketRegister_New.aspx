<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_tm_TTicketRegister_New.aspx.cs"
    Inherits="DentaSoft.TicketManagement.pg_tm_TTicketRegister_New" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>


    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            //$(document).ready(function () {
            //    debugger;
            //    $("#txtAuthEmployeeCode_text").attr('type', 'password');
            //    $("#RadTextBox1").attr('type', 'password');
            //});

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_TicketAttachments(ID, RefID) {
                var oWnd = radopen("../TicketManagement/pg_tm_ViewAttachments.aspx?ID=" + ID + "&ReferenceID=" + RefID, "RadWindow1");
                oWnd.Center();
            }

            function Open_ImageDetailWindow_New(varDBCode, varRowIndex, varModuleSoftwareSubComponent) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varRowIndex + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&DBCode=" + varDBCode, "RadWindow1");
                oWnd.Center();
            }

            function OnClientLoad(editor, args) {
                var style = editor.get_contentArea().style;
                style.fontFamily = 'Tahoma';
                style.fontSize = 13 + 'px';
                style.forColor = 'Red';
            }

            function Open_Doctor_Preference(varViewPref, varCustomerID, varCustomerBranchID, varDoctorID, varViewOnly) {

                var oWnd = radopen("../Portal/pg_pp_Preferences.aspx?ViewPref=" + varViewPref + "&CustomerID=" + varCustomerID + " &CustomerBranchID=" + varCustomerBranchID + " &DoctorID=" + varDoctorID + " &ViewOnly=" + varViewOnly, "RadWindow1");
                oWnd.Center();
            }

            var varSet = false;
            var varIndex = -1;
            function RowClick(sender, eventArgs) {
                var grid = $find("<%= grdAttemptInfo.ClientID %>");

                if (grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[2].innerText != "") {
                    if (varSet == true && varIndex == eventArgs.get_itemIndexHierarchical()) {
                        grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[1].innerText = grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[2].innerText.replace(/(\r\n|\n|\r)/gm, "");
                        varSet = false;
                    }
                    else {
                        grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[1].innerText = grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[3].innerText.replace(/(\r\n|\n|\r)/gm, "");
                        varSet = true;
                    }

                    varIndex = eventArgs.get_itemIndexHierarchical();
                    // alert(grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[2].innerText);
                    //alert(grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[3].innerText);
                }
            }

        </script>

    </telerik:RadScriptBlock>

    <script type="text/javascript">
        function SuppressHeight() {
            $(document).ready(function () {
                $('#grdAttemptInfo_GridData').removeAttr("style");
                $('#grdAttemptInfo_GridData').attr('style', 'height:auto');
            });
        }
    </script>
</head>
<body>
    <form id="frmTTicketRegister" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        `
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTicketNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveandMail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAdd">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgEmailNotification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAuthEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvAuthEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAuthEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblAuthBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkEmailEnabled" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnInvoiceNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPateint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlternateNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbRXID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnView" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgEmailEnabled" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblEmailSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgSMSEnabled" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSMSSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkSMSEnabled" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkEmailEnabled" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAuthEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvAuthEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblAuthBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAuthEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfLastEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblViewPreference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnviewPreference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfNoSysID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMsg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbRXID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnView" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPateint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlternateNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgEmailEnabled" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblEmailSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgSMSEnabled" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSMSSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkSMSEnabled" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkEmailEnabled" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblViewPreference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnviewPreference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfQueryNotAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfNoSysID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMsg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAgentcode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAgentcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAgent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAgentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAgent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAgentcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAgent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAgentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="LinkButton1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="LinkButton1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="FlashUpload1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAttachments">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="LinkButton1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="FlashUpload1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTicketNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnInvoiceNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChecklistRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdChecklist">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbRXID">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAdd">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlAddAttachement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAttemptInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAuthEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAuthEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvAuthEmployeeCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAuthEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAuthEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAuthEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblAuthBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvAuthEmployeeCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="QUERY REGISTRATION" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlTicketTypeInformation" runat="server">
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
                        <tr style="display: none;">
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    TabIndex="1" AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCode_TextChanged" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" Visible="false" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbNumberingType" runat="server" AutoPostBack="true"
                                    HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged"
                                    TabIndex="2" Visible="false">
                                    <HeaderTemplate>
                                    </HeaderTemplate>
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
                                <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblInvoiceNo" runat="server" Text="Query No." SkinID="RequiredField" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTicketNo" runat="server" AutoCompleteType="Disabled"
                                    TabIndex="3" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnInvoiceNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnInvoiceNo_Click" TabIndex="-1" Visible="false" />
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceEntryNo" runat="server" Text="Ref. entry no." Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReferenceEntryNo" runat="server"
                                    AutoCompleteType="Disabled" TabIndex="4" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblInvoiceDate" runat="server" Text="Query Date" SkinID="RequiredField" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpInvoiceDate" runat="server" TabIndex="5" Visible="false">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEntryDate" runat="server" TabIndex="6" Visible="false">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no." SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtImpressionNo" runat="server" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtImpressionNo_TextChanged" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnImpressionNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnImpressionNo_Click" />
                                <asp:HiddenField ID="hdfImpressionNo" runat="server" />
                                <asp:HiddenField ID="hdfImpressinReferenceID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblDepartment" runat="server" Text="Department" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDepartment" runat="server" SkinID="Pages_Combo" TabIndex="2"
                                    AutoPostBack="true">
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" ID="txtCustomerCode"
                                    runat="server" AutoPostBack="True" OnTextChanged="txtCustomerCode_TextChanged"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="145px" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png" Visible="false"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" ID="txtCustomer" runat="server"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="269px" Visible="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>

                            <td>
                                <asp:Label ID="lblOffice" runat="server" Text="Office" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" ID="txtCustomerOffice"
                                    runat="server" AutoCompleteType="Disabled" TabIndex="-1" Width="145PX" Visible="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerOffice" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <asp:Label ID="lblDoctor" runat="server" Text="Doctor" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDoctor" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="145px" Visible="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDoctorID" runat="server" />
                                <asp:HiddenField ID="hdfQueryNotAllowed" runat="server" />
                                <asp:HiddenField ID="hdfNoSysID" runat="server" />

                            </td>
                            <td valign="top">
                                <asp:Label ID="lblPateint" runat="server" Text="Patient" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPateint" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="145px" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblAlternateNo" runat="server" Text="Alternate Job No." Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAlternateNo" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="145px" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblDeliveryDate" runat="server" Text="Due Date" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDeliveryDate" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="145px" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <asp:Label ID="lblSubject" runat="server" Text="Subject" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSubject" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="9" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPriority" runat="server" Text="Priority" SkinID="RequiredField" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbPriority" runat="server" TabIndex="11" Visible="false">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStatus" runat="server" TabIndex="12" Visible="false"
                                    Enabled="false">
                                </telerik:RadComboBox>
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblRX" runat="server" Text="View Rx" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbRXID" runat="server" SkinID="Pages_Combo" TabIndex="13"
                                    OnSelectedIndexChanged="cmbRXID_SelectedIndexChanged" AutoPostBack="true" Visible="false">
                                </telerik:RadComboBox>
                                <asp:LinkButton ID="btnView" runat="server" Text="Rx" TabIndex="14" Enabled="false" Visible="false"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblAgent" runat="server" Text="Agent" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAgentcode" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="true"
                                    AutoCompleteType="Disabled" TabIndex="14" OnTextChanged="txtAgentcode_TextChanged" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnAgent" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnAgent_Click" Visible="false" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtAgent" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfAgentID" runat="server" />
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblAllowProcess" runat="server" Text="Restrict Process" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkProcess" runat="server" Visible="false" />
                            </td>
                            <td>
                                <asp:Label ID="lblAuthBy" runat="server" Text="Authorized By:" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAuthEmployeeCode" runat="server" AutoCompleteType="None" Enabled="false" Visible="false"
                                    SkinID="Pages_Text_Mid" TextMode="Password">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfAuthEmployeeID" runat="server" />

                            </td>
                            <%--<td colspan="4">
                                    <telerik:RadTextBox ID="txtAuthEmployee" runat="server" BackColor="Bisque" AutoCompleteType="None"
                                        Width="337px" Style="color: Black; font-family: Times New Roman;" Enabled="false">
                                    </telerik:RadTextBox>
                                </td>--%>

                            <td valign="top" style="display: none;">
                                <asp:Label ID="lblRemarks" runat="server" Text="Remark" Visible="false"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadTextBox ID="txtRemarks" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled" Visible="false"
                                    TabIndex="17">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>



                            <td>
                                <asp:Label ID="lblEmailEnabled" runat="server" Text="Email Enabled" Visible="false"></asp:Label>
                            </td>


                            <td valign="top">
                                <asp:CheckBox ID="chkEmailEnabled" runat="server" Enabled="false" Visible="false" />
                                <asp:Image ImageUrl="" runat="server" AlternateText="" ID="imgEmailEnabled" Width="24px" Visible="false" />
                                <asp:Label ID="lblEmailSource" runat="server" Text="" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="Label34" runat="server" Text="SMS Enabled" Visible="false"></asp:Label>
                            </td>
                            <td valign="top">
                                <asp:CheckBox ID="chkSMSEnabled" runat="server" Enabled="false" Visible="false" />
                                <asp:Image ImageUrl="" runat="server" AlternateText="" ID="imgSMSEnabled" Width="20px" Visible="false" />
                                <asp:Label ID="lblSMSSource" runat="server" Text="" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblViewPreference" runat="server" Text="Preference" Visible="false"></asp:Label>
                            </td>
                            <td>

                                <asp:LinkButton ID="lnkbtnviewPreference" runat="server" OnClick="lnkbtnviewPreference_Click" Visible="false" ToolTip="Click to Open Doctor Preference">
                                    <img src="../Image/preferences.png" alt="Show.." height="20px" width="20px"  /></asp:LinkButton>
                            </td>



                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlDetail" runat="server" Style="display: none;">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label2" runat="server" Text="Query" SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel" Visible="false"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td style="width: 1.25%;"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                        </tr>
                        <tr visible="false">
                            <td colspan="2" style:>
                                <asp:Panel ID="pnlDetails" runat="server">
                                    <asp:Label ID="Label33" runat="server" Text="Other Information:" Font-Bold="true"
                                        Style="color: Olive"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblMsg" runat="server" Text="" Font-Bold="true" Style="color: red; font-size: small"></asp:Label>
                                    <table border="1" style="border-color: Blue;">
                                        <tr>
                                            <td valign="top">
                                                <table border="0">
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:Label ID="Label4" runat="server" Text="Imp. not Clear" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkVoid" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label5" runat="server" Text="Void"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkRepeatImpression" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label6" runat="server" Text="Repeat Impression"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <i>
                                                                <asp:Label ID="Label7" runat="server" Text="Margin" SkinID="RequiredField"></asp:Label></i>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkMesial" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label8" runat="server" Text="Mesial"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkDistal" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label9" runat="server" Text="Distal"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkBuccal" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label10" runat="server" Text="Buccal"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkLingual" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox ID="chkNA" runat="server" Checked="true" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label11" runat="server" Text="Lingual"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td valign="top">
                                                <table border="0">
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:Label ID="Label12" runat="server" Text="Occlusal Clearance" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkPrepAdjustment" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label13" runat="server" Text="Prep adj. with Reduction coping"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkAdjustOpposing" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label14" runat="server" Text="Adjust Opposing"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkMetalSpot" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label16" runat="server" Text="Metal Spot"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkMetalOcclusionOnly" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label17" runat="server" Text="Metal Occlusion only"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkFacing" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label18" runat="server" Text="Facing (Porcelain Buccal Only)"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td valign="top">
                                                <table border="0">
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:Label ID="Label23" runat="server" Text="Implant Parts Needed" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkAbutment" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label24" runat="server" Text="Abutment"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkAnalog" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label25" runat="server" Text="Analog"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:Label ID="Label15" runat="server" Text="Path Of Insertion(Undercut)" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkMetalTryIn" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label19" runat="server" Text="Metal Try In"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkReductionCoping" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label20" runat="server" Text="Reduction Coping"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkAdjPrepMarkRed" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label21" runat="server" Text="Adjust Prep. & Mark in Red"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkUcRepeatImpression" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label22" runat="server" Text="Repeat Imp."></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td valign="top" style="width: 30%;">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkShade" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label26" runat="server" Text="Shade" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkStumpShade" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label27" runat="server" Text="Stump Shade" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkRedoReason" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label28" runat="server" Text="Redo Reason" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkPhotosRequired" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label29" runat="server" Text="Photos Required" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkConfirmPreperation" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label30" runat="server" Text="Confirm Prep." SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkConfirmBiteRegistration" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label31" runat="server" Text="Confirm Bite Reg." SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkBiteRegistrationNeeded" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label32" runat="server" Text="Bite Reg. Needed" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>

                                </asp:Panel>
                            </td>
                            <td>
                                <asp:ImageButton ID="imgbtnAdd" TabIndex="36" runat="server" ImageUrl="../Image/Right.gif"
                                    OnClick="imgbtnAdd_Click" Style="outline: 0; height: 28px; width: 28px;" ToolTip="Click To see email preview" />
                            </td>
                            <td valign="top" colspan="2">
                                <asp:Label ID="lblTitle" runat="server" Text="Query:" Font-Bold="true" Style="color: Olive"></asp:Label>
                                <br />
                                <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="txtChecklistRemarks"
                                    TabIndex="2" BorderColor="Blue" Width="545px" Height="200" BackColor="#dbeaf0"
                                    OnClientLoad="OnClientLoad" ForeColor="Red" EditModes="Design">
                                    <ImageManager ViewPaths="~/Image" SearchPatterns="*.gif,*.jpg,*.jpeg,*.png,*.bmp" />
                                </telerik:RadEditor>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <asp:Label ID="Label35" runat="server" Text="Previous Query Information" Font-Bold="true"
                                    Style="color: Olive" Visible="false"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <telerik:RadGrid ID="grdAttemptInfo" runat="server" SkinID="Pages_Grid_Without_Height_OK">
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" CommandItemDisplay="None">
                                        <CommandItemTemplate>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                TabIndex="9">
                                            </asp:LinkButton>
                                        </CommandItemTemplate>
                                        <Columns>


                                            <telerik:GridDateTimeColumn DataField="ResponseDate" UniqueName="ResponseDate#" HeaderText="Response Date"
                                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                                DataFormatString="{0:dd-MM-yyyy}">
                                            </telerik:GridDateTimeColumn>

                                            <telerik:GridBoundColumn DataField="ChecklistRemark" UniqueName="ChecklistRemark#"
                                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="600px"
                                                HeaderStyle-Font-Bold="true" Visible="true" ItemStyle-Wrap="true" />
                                            <telerik:GridBoundColumn DataField="ChecklistRemark1" UniqueName="ChecklistRemark1"
                                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                                HeaderStyle-Font-Bold="false" Visible="true" Display="false" />
                                            <telerik:GridBoundColumn DataField="ChecklistRemark2" UniqueName="ChecklistRemark2"
                                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                                HeaderStyle-Font-Bold="false" Visible="true" Display="false" />
                                            <telerik:GridNumericColumn DataField="TicketRegisterID" UniqueName="TicketRegisterID"
                                                Visible="false" ReadOnly="true" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="ResponseID" UniqueName="ResponseID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridDropDownColumn DataField="AttemptID" UniqueName="AttemptID#" HeaderText="Communication Type"
                                                DataType="System.Byte" HeaderStyle-Width="150px" DataSourceID="dsAttempt" ListTextField="Description"
                                                ListValueField="AttemptID" SortExpression="dsAttempt">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                Visible="false" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime"
                                                HeaderStyle-Width="150px" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <ClientEvents OnRowClick="RowClick" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                                <telerik:RadGrid ID="grdChecklist" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdChecklist_PreRender" AllowMultiRowEdit="true" Height="200px" Visible="false"
                                    OnItemDataBound="grdChecklist_ItemDataBound" OnNeedDataSource="grdChecklist_NeedDataSource"
                                    AllowPaging="false" AllowCustomPaging="false" OnPageIndexChanged="grdChecklist_PageIndexChanged"
                                    TabIndex="22">
                                    <MasterTableView EditMode="InPlace">
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                                ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdChecklist_ToggleRowSelection"
                                                        AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                                </ItemTemplate>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdChecklist_ToggleSelectedState"
                                                        AutoPostBack="True" />
                                                </HeaderTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="Checklist" UniqueName="Checklist" HeaderText="Query"
                                                DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Remarks" UniqueName="Remarks" HeaderText="Remarks"
                                                DataType="System.String" HeaderStyle-Width="300px" />
                                            <telerik:GridNumericColumn DataField="ChecklistDetailID" UniqueName="ChecklistDetailID"
                                                Visible="false" NumericType="Number" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                                NumericType="Number" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="TicketRegisterID" UniqueName="TicketRegisterID"
                                                Visible="false" NumericType="Number" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="ChecklistID" UniqueName="ChecklistID" Visible="false"
                                                NumericType="Number" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="Modification Date"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" ReadOnly="true"
                                                HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>
        <asp:Button ID="btnAdd" runat="server" Text="Add Attachements" CssClass="Button"
            Visible="false" OnClick="btnAdd_Click" />
        <asp:Panel ID="pnlAddAttachement" runat="server" Style="display: none;">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label3" runat="server" Text="Attachements" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel" Visible="false"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <table class="PanelTable" border="0" style="table-layout: fixed; height: 100px;">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                        </tr>
                        <tr>
                            <td colspan="2" valign="top" align="center" style="border: 1px solid blue;">
                                <FlashUpload:FlashUpload ID="FlashUpload1" runat="server" UploadPage="Upload2.axd"
                                    OnUploadComplete="UploadComplete()" Visible="true" FileTypeDescription="All Files"
                                    FileTypes="*.gif; *.png; *.jpg; *.jpeg,*.pdf,*.mp3,*.avi,*.3gp,*.mp4,*.zip,*.rar,*.dentalCAD"
                                    UploadFileSizeLimit="9999999999" TotalUploadSizeLimit="999999999">
                                </FlashUpload:FlashUpload>
                                <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>
                            </td>
                            <td valign="top" colspan="2">
                                <telerik:RadGrid ID="grdAttachments" runat="server" TabIndex="9" SkinID="Pages_Grid_Without_Height"
                                    Height="400px" AllowMultiRowEdit="true" OnNeedDataSource="grdAttachments_NeedDataSource"
                                    OnItemCommand="grdAttachments_ItemCommand" OnPreRender="grdAttachments_PreRender" Visible="false">
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None">
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                Visible="false" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                                EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName" HeaderText="File Name"
                                                DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="FileType" ReadOnly="true" UniqueName="FileType"
                                                HeaderText="File Type" DataType="System.String" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField="FileSize" ReadOnly="true" UniqueName="FileSize"
                                                HeaderText="File Size" DataType="System.String" HeaderStyle-Width="100px" Visible="false" />
                                            <telerik:GridBinaryImageColumn DataField="FileContent" UniqueName="FileContent" HeaderText="Uploaded File"
                                                Visible="false">
                                            </telerik:GridBinaryImageColumn>
                                            <telerik:GridNumericColumn DataField="TicketFileID" UniqueName="TicketFileID" HeaderText="TicketFileID"
                                                DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                                ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" Visible="false" HeaderStyle-Width="250px"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" Visible="false" UniqueName="CreationDate"
                                                HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" Visible="false" UniqueName="ModifyBy"
                                                HeaderText="Modify By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" Visible="false" UniqueName="ModificationDate"
                                                ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="EmailAttachmentsID" UniqueName="EmailAttachmentsID"
                                                HeaderText="EmailAttachmentsID" DataType="System.String" HeaderStyle-Width="100px"
                                                Visible="false" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="-1"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="18">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="19"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="20"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="21" />
                        <asp:Button ID="btnSaveandMail" runat="server" Text="Save with Email" CssClass="Operation_Button"
                            Width="100px" ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSaveWithEmail_Click"
                            TabIndex="21" Visible="false" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="22" Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="23" Visible="false" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="24" Visible="false" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="25" Visible="false" />
                        <asp:LinkButton ID="lnkbtnAttachments" runat="server" Text="View Attachments" CssClass="Operation_Button"
                            TabIndex="32" Visible="false" />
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
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="Please Provide Organization Unit" SetFocusOnError="True" Visible="false"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType" Visible="false"
                Display="None" ErrorMessage="Please Provide Numbering System" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvTicketNo" runat="server" ControlToValidate="txtTicketNo" Visible="false"
                Display="None" ErrorMessage="Please Provide Query No." SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvInvoiceDate" runat="server" ControlToValidate="dtpInvoiceDate"
                Display="None" ErrorMessage="Please Provide Query Date" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                Display="None" ErrorMessage="Please Provide Entry Date" Visible="false" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" ControlToValidate="txtCustomerCode" Visible="false"
                Display="None" ErrorMessage="Please Provide Customer" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvImpressionNo" runat="server" ControlToValidate="txtImpressionNo"
                Display="None" ErrorMessage="Please Provide Impression No." SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvPriority" runat="server" ControlToValidate="cmbPriority" Visible="false"
                Display="None" ErrorMessage="Please Provide Priority" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvAuthEmployeeCode" runat="server" ControlToValidate="txtAuthEmployeeCode"
                Display="None" ErrorMessage="Please Provide Authorized Employee" SetFocusOnError="True"
                ValidationGroup="SavingValidation" Visible="false"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvAgentcode" runat="server" ControlToValidate="txtAgentcode"
                Visible="false" Display="None" ErrorMessage="Please Provide Agent" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvcStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="Please Select Status" Visible="false" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDepartment" runat="server" ControlToValidate="cmbDepartment"
                Display="None" ErrorMessage="Please Select Department" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
