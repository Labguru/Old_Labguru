<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_tm_TTicketAnalyzer.aspx.cs"
    Inherits="DentaSoft.TicketManagement.pg_tm_TTicketAnalyzer" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="ASPNetFlashVideo.NET3" Namespace="ASPNetFlashVideo" TagPrefix="ASPNetFlashVideo" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            border-radius: 4px;
            text-shadow: 0 1px 1px rgba(0, 0, 0, 0.2);
        }

        .button-success {
            background: rgb(28, 184, 65); /* this is a green */
        }

        .btnEmail {
            background: #3498db;
            background-image: -webkit-linear-gradient(top, #3498db, #2980b9);
            background-image: -moz-linear-gradient(top, #3498db, #2980b9);
            background-image: -ms-linear-gradient(top, #3498db, #2980b9);
            background-image: -o-linear-gradient(top, #3498db, #2980b9);
            background-image: linear-gradient(to bottom, #3498db, #2980b9);
            -webkit-border-radius: 28;
            -moz-border-radius: 28;
            border-radius: 28px;
            font-family: Arial;
            color: #ffffff;
            font-size: 20px;
            padding: 7px 20px 7px 20px;
            text-decoration: none;
        }

            .btnEmail:hover {
                background: #3cb0fd;
                background-image: -webkit-linear-gradient(top, #3cb0fd, #3498db);
                background-image: -moz-linear-gradient(top, #3cb0fd, #3498db);
                background-image: -ms-linear-gradient(top, #3cb0fd, #3498db);
                background-image: -o-linear-gradient(top, #3cb0fd, #3498db);
                background-image: linear-gradient(to bottom, #3cb0fd, #3498db);
                text-decoration: none;
            }
    </style>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">


            function gridRequestStart(grid, eventArgs) {
                debugger;
                if ((eventArgs.EventTarget.indexOf("lnkbtnDownload") != -1)) {

                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

           <%-- function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }--%>

            function Open_TicketAttachments(ID, RefID, Flag, TicketNo, ImpNo, StatusID) {
                var oWnd = radopen("../TicketManagement/pg_tm_ViewAttachments.aspx?ID=" + ID + "&ReferenceID=" + RefID + "&Flag=" + Flag + "&TicketNo=" + TicketNo + "&ImpNo=" + ImpNo + "&StatusID=" + StatusID, "RadWindow1");
                oWnd.Center();
            }
            function Open_JobEntry_RX(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponent, varImpNo) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&ImpNo=" + varImpNo, "RadWindow1");
                oWnd.Center();
            }
            var myWindow;
            function Open_AttachedFilesInBrowser() {
                myWindow = radopen("../TicketManagement/pg_tm_viewPage.aspx", "RadWindow1");
                myWindow.Center();
                //window.open("../TicketManagement/pg_tm_viewPage.aspx", "Portal", "height = 10px,Width = 10px");
                // myWindow = window.open("../TicketManagement/pg_tm_viewPage.aspx", "myWindow", "width=200, height=100");
                setInterval(function () { closeWin() }, 3000);
            }

            function Open_AttachedFiles() {
                var oWnd = radopen("../TicketManagement/pg_tm_viewImage.aspx", "RadWindow1");
                oWnd.Center();
            }
            //function Open_JobCardPrint(varJobEntryID, varReferenceID, varJobEntryNo) {
            function Open_JobCardPrint(varJobEntryID, varReferenceID, varJobEntryNo, varSource, varStepID) {
                // var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID, "RadWindow1");
                var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID + "&Source=" + varSource + "&StepID=" + varStepID, "RadWindow1");
                // oWnd.setSize(1500, 1500); 
                oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                oWnd.set_visibleTitlebar(true);
                oWnd.set_visibleStatusbar(false);
            }

            function closeWin() {
                myWindow.Close();
            }

            function Open_Email_Communication(varCustomerID, varTransactionNumber, varJobEntryNo, varEmailID, varTicketRegisterID, varReferenceID, varBranchID, varDoctorID) {

                var oWnd = radopen("../TicketManagement/pg_tm_Email.aspx?CustID=" + varCustomerID + "&TransNo=" + varTransactionNumber + "&JobEntryNo=" + varJobEntryNo + "&EmailID=" + varEmailID + "&TicketRegisterID=" + varTicketRegisterID + "&ReferenceID=" + varReferenceID + "&BranchID=" + varBranchID + "&DoctorID=" + varDoctorID, "RadWindow2");
                oWnd.Center();
            }

            function RefreshForm() {
                $('#<%= btnRefresh.ClientID %>').click();
            }

            function SendEmail() {
                var result = confirm("Are you sure to send email?");
                if (result == true) {
                    return true;
                } else {
                    return false;
                }

            }

            function Open_Doctor_Preference(varViewPref, varCustomerID, varCustomerBranchID, varDoctorID, varViewOnly) {

                var oWnd = radopen("../Portal/pg_pp_Preferences.aspx?ViewPref=" + varViewPref + "&CustomerID=" + varCustomerID + " &CustomerBranchID=" + varCustomerBranchID + " &DoctorID=" + varDoctorID + " &ViewOnly=" + varViewOnly, "RadWindow1");
                oWnd.Center();
            }
            function Open_VoiceMail(varFilePath) {

                var oWnd = radopen("../pg_Help.aspx?Path=" + varFilePath, "RadWindow1");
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
                }
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTTicketRegister" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttempt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryCaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Button1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttempt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnInvoiceNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPateint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlternateNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbRXID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnView" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttempt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbRXID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnView" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPateint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlternateNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailedInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttempt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAgentcode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAgentcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAgent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAgentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAgent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAgentcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAgent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAgentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdTicketDetailInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttempt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTicketNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnInvoiceNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTicketTypeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdTicketDetailInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpQuery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpSendEmailQuery" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbFilter">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdAttemptInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbJobEntryLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpStartingDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpEndingDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTicketDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="QUERY ANALYSER" SkinID="ScreenInformation"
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
                        <tr>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    TabIndex="1" AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbNumberingType" runat="server" AutoPostBack="true"
                                    HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged"
                                    TabIndex="2">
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
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblInvoiceNo" runat="server" Text="Query No." SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTicketNo" runat="server" AutoCompleteType="Disabled"
                                    TabIndex="3">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnInvoiceNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnInvoiceNo_Click" TabIndex="-1" />
                            </td>
                            <td>
                                <asp:Label ID="lblInvoiceDate" runat="server" Text="Query date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpInvoiceDate" runat="server" TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceEntryNo" runat="server" Text="Ref. entry no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReferenceEntryNo" runat="server"
                                    AutoCompleteType="Disabled" TabIndex="5">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEntryDate" runat="server" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no." SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtImpressionNo" runat="server" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtImpressionNo_TextChanged" TabIndex="8">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnImpressionNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnImpressionNo_Click" />
                                <asp:HiddenField ID="hdfImpressionNo" runat="server" />
                                <asp:HiddenField ID="hdfImpressinReferenceID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCustomerCode" runat="server" AutoPostBack="True"
                                    OnTextChanged="txtCustomerCode_TextChanged" AutoCompleteType="Disabled" TabIndex="9"
                                    Width="145px">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" ID="txtCustomer" runat="server"
                                    AutoCompleteType="Disabled" TabIndex="-1" Width="269px">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblOffice" runat="server" Text="Office"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" ID="txtCustomerOffice"
                                    runat="server" AutoCompleteType="Disabled" TabIndex="-1" Width="145PX">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerOffice" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <%--  <td valign="top">
                            <asp:Label ID="lblDoctor" runat="server" Text="Doctor"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDoctor" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                AutoCompleteType="Disabled" TabIndex="-1" Width="145px">
                            </telerik:RadTextBox>
                        </td>--%>
                            <td>
                                <asp:Label ID="lblPateint" runat="server" Text="Patient"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPateint" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="9" Width="145px">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblAlternateNo" runat="server" Text="Alternate Job No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAlternateNo" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="10" Width="145px">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblAgent" runat="server" Text="Agent"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAgentcode" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="true"
                                    AutoCompleteType="Disabled" TabIndex="11" OnTextChanged="txtAgentcode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnAgent" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnAgent_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtAgent" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfAgentID" runat="server" />
                            </td>
                            <%-- <td valign="top">
                            <asp:Label ID="lblDeliveryDate" runat="server" Text="Due Date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDeliveryDate" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                AutoCompleteType="Disabled" TabIndex="-1" Width="145px">
                            </telerik:RadTextBox>
                        </td>--%>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSubject" runat="server" Text="Subject"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSubject" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="12">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPriority" runat="server" Text="Priority" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbPriority" runat="server" TabIndex="13">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStatus" runat="server" TabIndex="14"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDays" runat="server" Text="Days"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDays" Width="70" runat="server" TabIndex="15" MarkFirstMatch="true"
                                    AllowCustomText="true" DropDownWidth="70px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Filter"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbFilter" runat="server" TabIndex="16" Width="80px" AutoPostBack="true" OnSelectedIndexChanged="cmbFilter_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                        <telerik:RadComboBoxItem Value="IsClientResponse" Text="Portal Reply" />
                                        <telerik:RadComboBoxItem Value="EmailReceived_Flag" Text="Email Reply" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>


                            <td>
                                <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDepartment" runat="server" SkinID="Pages_Combo" TabIndex="17"
                                    AutoPostBack="true">
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lblLocation" runat="server" Text="Job Entry Location"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo" TabIndex="18"
                                    runat="server">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Pre-Rx"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbCaseType" SkinID="Pages_Combo" TabIndex="19"
                                    runat="server">
                                </telerik:RadComboBox>
                            </td>


                        </tr>
                        <tr>
                            <%--<td></td>
                            <td></td>--%>
                            <td>
                                <asp:Label ID="lblCaseType" runat="server" Text="Case Type"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbJobEntryCaseType" SkinID="Pages_Combo" TabIndex="20" runat="server" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>


                            <td>
                                <asp:Label ID="Label6" runat="server" Text="Units" Visible="true"></asp:Label></td>
                            <td>
                                <telerik:RadComboBox ID="cmdUnitsIDs" runat="server" DropDownWidth="200px" Height="190px" SkinID="Pages_Combo"
                                    TabIndex="21" HighlightTemplatedItems="true" MarkFirstMatch="true" Visible="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkcmdUnitIDs" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblcmdUnitIDs" runat="server" Text='<%# Eval("UnitsID")%>' Visible="false"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblFromDateAndToDate" runat="server" Text="From Date and To Date" Visible="true" SkinID="RequiredField"></asp:Label>

                            </td>
                            <td colspan="1">
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                            TabIndex="22">
                        </telerik:RadDatePicker>
                                 
                            </td>
                            <td >
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="23">
                        </telerik:RadDatePicker>
                            </td>
                            <%--<td colspan="3"></td>--%>
                            <td>
                            
                                <asp:Button ID="btnSearchDetail" runat="server" Text="Search Detail" CssClass="btn_TurGreen" CommandName="Search"
                                    OnClick="btnSearchDetail_Click" TabIndex="24" />
                            </td>
                            
                            
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlDetailedInfo" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblCommentsDetail" runat="server" Text="Query Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a>
                </h3>
                <div class="Control_Holder">
                    <asp:Label ID="lblRecordCount" runat="server" ForeColor="Red" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                    <br />
                    <telerik:RadGrid ID="grdTicketDetailInfo" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                        EnableViewState="true" Height="325px" AllowMultiRowEdit="true" OnNeedDataSource="grdTicketDetailInfo_NeedDataSource"
                        OnItemCommand="grdTicketDetailInfo_ItemCommand" OnPreRender="grdTicketDetailInfo_PreRender"
                        OnItemCreated="grdTicketDetailInfo_ItemCreated" OnItemDataBound="grdTicketDetailInfo_ItemDataBound"
                        OnSortCommand="grdTicketDetailInfo_SortCommand" AllowSorting="false"
                        AllowPaging="true" AllowCustomPaging="true" PageSize="8" OnPageIndexChanged="grdTicketDetailInfo_PageIndexChanged">
                        <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None"
                            HeaderStyle-HorizontalAlign="Center">
                            <Columns>
                                <telerik:GridTemplateColumn UniqueName="viewAttachment1" HeaderStyle-Width="40px" Visible="false"
                                    HeaderText="View Query" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" SortExpression="viewAttachment">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgbtnQuery" Height="22px" runat="server" ImageUrl="~/Image/Query.jpg"
                                            OnClick="imgbtnQuery_Click" />
                                        <asp:Label ID="lblQuery" Visible="false" runat="server" Text='<%# Eval("CheckListRemark")%>'> </asp:Label>
                                        <asp:HiddenField ID="hdfJobDeliveredID" runat="server" Value='<%# Eval("JobDelivered")%>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="viewPref" HeaderStyle-Width="80px" HeaderText="View Preference"
                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnviewPreference" runat="server" OnClick="lnkbtnviewPreference_Click"><img src="../Image/preferences.png" alt="Show.." height="20px" width="20px"/></asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="sendEmail" HeaderStyle-Width="40px" HeaderText="Send Email"
                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgbtnSendEmail" Height="22px" runat="server" ImageUrl="~/Image/sent_plane.png"
                                            Visible='<%# (Convert.ToBoolean(Eval("IsMailSent"))==true)?false:true %>' OnClick="imgbtnSendEmail_Click" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn UniqueName="Path" HeaderStyle-Width="40px" HeaderText="Voice Mail"
                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgbtnVoiceMail" Height="22px" runat="server" ImageUrl="~/Image/voicemail.png"
                                            Visible='<%# (Convert.ToString(Eval("Path"))=="")?false:true %>' OnClick="imgbtnVoiceMail_Click" />
                                        <asp:HiddenField ID="hdfPath" runat="server" Value='<%# Eval("Path")%>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                    EditImageUrl="../Image/False.JPG" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" UpdateImageUrl="../Image/Update.gif" CancelImageUrl="../Image/Cancel.gif"
                                    InsertImageUrl="../Image/AddRecord.gif">
                                </telerik:GridEditCommandColumn>
                                <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                    HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" Visible="false">
                                </telerik:GridButtonColumn>
                                <telerik:GridBoundColumn DataField="TransactionDateTime" UniqueName="TransactionDateTime"
                                    HeaderText="Query Date Time" DataFormatString="{0:dd-MM-yyyy hh:mm tt}" DataType="System.String" HeaderStyle-Width="140px"
                                    ReadOnly="true" SortExpression="TransactionDateTime">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="JobEntry" UniqueName="JobEntry" HeaderText="Imp. No"
                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" SortExpression="JobEntry" />

                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="170px"
                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                    ReadOnly="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="BranchCode" UniqueName="BranchCode" HeaderText="Office"
                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" SortExpression="BranchCode" />
                                <telerik:GridBoundColumn DataField="Branch" UniqueName="Branch" HeaderText="Customer Office"
                                    HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" SortExpression="Branch" Visible="false" />
                                <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" SortExpression="Patient" />
                                <telerik:GridBoundColumn DataField="ReferenceEntryNo" UniqueName="ReferenceEntryNo"
                                    HeaderText="Alt. No." HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true" SortExpression="ReferenceEntryNo" />
                                <telerik:GridBoundColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                    HeaderText="Due Date" DataFormatString="{0:dd-MM-yyyy hh:mm tt}" DataType="System.String" HeaderStyle-Width="150px"
                                    ReadOnly="true" SortExpression="ExpectedDeliveryDate">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn UniqueName="viewRX" HeaderStyle-Width="40px" HeaderText="RX"
                                    DataField="viewRX" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lnkbtnviewDetail" runat="server" Text="..." OnClick="lnkbtnviewDetail_Click"></asp:LinkButton>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnview" runat="server" Text="..." OnClick="lnkbtnview_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--<telerik:GridTemplateColumn UniqueName="view" HeaderStyle-Width="40px" HeaderText="RX"
                                    DataField="view" ItemStyle-HorizontalAlign="Center">
                                   
                                </telerik:GridTemplateColumn>--%>
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID#" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode" HeaderText="Agent Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Agent"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="Employee" />
                                <telerik:GridDropDownColumn DataField="StatusID" UniqueName="StatusID#" HeaderText="Status"
                                    DataType="System.Byte" HeaderStyle-Width="80px" DataSourceID="dsStatus" ListTextField="Description"
                                    ListValueField="StatusID" SortExpression="StatusID">
                                </telerik:GridDropDownColumn>
                                <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="60px" HeaderText="Try"
                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    SortExpression="Attempt">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAttempt" runat="server" Text='<%# Eval("Attempt")%>'></asp:Label>
                                        <asp:Image ID="imgReply" ImageUrl="~/Image/Reply.ico" runat="server" Width="15px"
                                            Height="10px" ToolTip="New response from client." />
                                        <asp:Label ID="lblIsClientResponse" runat="server" Text='<%# Eval("IsClientResponse")%>'
                                            Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text='<%# Eval("Attempt")%>'
                                            OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                        <asp:Label ID="lblIsClientResponse1" runat="server" Text='<%# Eval("IsClientResponse")%>'
                                            Visible="false"></asp:Label>
                                        <asp:ImageButton ID="imgReply1" ImageUrl="~/Image/Reply.ico" runat="server" Width="15px"
                                            Height="10px" ToolTip="New response from client." OnClick="imgReply_click" />
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="Email" HeaderStyle-Width="60px" HeaderText="Email Status"
                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    SortExpression="Attempt">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgEmail" ImageAlign="Middle" ImageUrl="" runat="server" Width="25px" Visible='<%# (Convert.ToBoolean(Eval("IsMailSent"))==true)?true:false %>'
                                            OnClick="imgReply_click" Height="20px" ToolTip="New email received from client." />
                                        <asp:Label ID="lblEmailReceived" runat="server" Text='<%# Eval("EmailReceived")%>'
                                            Visible="false"></asp:Label>
                                        <asp:Label ID="lblFolderPath" runat="server" Text='<%# Eval("FolderPath")%>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblBody" runat="server" Text='<%# Eval("Body")%>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblEmailAttID" runat="server" Text='<%# Eval("EmailID")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="ReadStatus" HeaderStyle-Width="60px" HeaderText="Read Status"
                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:Image ID="imgReadStatus" ImageAlign="Middle" ImageUrl='<%# (Convert.ToBoolean(Eval("ReadStatus"))==true)?"../Image/Read.png":"../Image/Unread.png" %>' runat="server" Width="25px" Visible='<%# (Convert.ToInt32(Eval("EmailCount")) > 0)?((Convert.ToBoolean(Eval("IsMailSent"))==true)?true:false):false %>'
                                            Height="20px" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn UniqueName="viewAttachment" HeaderStyle-Width="40px"
                                    HeaderText="Files" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" SortExpression="viewAttachment">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAttachement" runat="server" Text='<%# Eval("viewAttachment")%>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lnkbtnviewAttachement" runat="server" Text='<%# Eval("viewAttachment")%>'
                                            OnClick="lnkbtnviewAttachement_Click"></asp:LinkButton>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridDropDownColumn DataField="PriorityID" UniqueName="PriorityID#" HeaderText="Priority"
                                    DataType="System.Byte" HeaderStyle-Width="70px" DataSourceID="dsPriority" ListTextField="Description"
                                    ListValueField="PriorityID" SortExpression="PriorityID">
                                </telerik:GridDropDownColumn>
                                <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Days"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" />
                                <telerik:GridDateTimeColumn DataField="AgeingNew" UniqueName="AgeingNew"
                                    HeaderText="Ageing (Hr:mm)" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                                    PickerType="TimePicker" HeaderStyle-Font-Bold="true">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridNumericColumn DataField="DepartmentID" UniqueName="DepartmentID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="DeptCode" UniqueName="DeptCode" HeaderText="DeptCode"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" Visible="false" />
                                <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="EntryLocation" UniqueName="EntryLocation" HeaderText="Entry Location"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="CaseType" UniqueName="CaseType" HeaderText="Pre-Rx"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="RowColour" UniqueName="RowColour" HeaderText="RowColour"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false"
                                    DataType="System.String" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="JobTypeRowColour" UniqueName="JobTypeRowColour" HeaderText="JobTypeRowColour"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false"
                                    DataType="System.String" ReadOnly="true" />
                                <telerik:GridNumericColumn DataField="AuthorizerequeryEmpID" UniqueName="AuthorizerequeryEmpID" Visible="true"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="AuthoEmployee" UniqueName="AuthoEmployee" HeaderText="AuthorizeBy"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Remarks"
                                    HeaderStyle-Width="300px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                                <telerik:GridBoundColumn DataField="LastActionBy" UniqueName="LastActionBy" HeaderText="Last Action By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="true" />
                                <telerik:GridBoundColumn DataField="LastActionDate" UniqueName="LastActionDate" Visible="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    HeaderText="Last Action Date" ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" />
                                <telerik:GridBoundColumn DataField="TicketRegisterID" UniqueName="TicketRegisterID"
                                    Visible="false" />
                                <telerik:GridBoundColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false" />
                                <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false" />
                                <telerik:GridBoundColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                    Visible="false" />
                                <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber"
                                    Visible="false" />
                                <telerik:GridBoundColumn DataField="OldStatusID" UniqueName="OldStatusID" Visible="false" />
                                <telerik:GridBoundColumn DataField="IsMailSent" UniqueName="IsMailSent" HeaderText="IsMailSent"
                                    Visible="false" HeaderStyle-Width="100px" />
                                <telerik:GridBoundColumn DataField="EmailAttachmentID" UniqueName="EmailAttachmentID"
                                    HeaderText="EmailAttachmentID" Visible="false" DataType="System.Guid" HeaderStyle-Width="100px" />
                                <telerik:GridBoundColumn DataField="BranchID" UniqueName="BranchID"
                                    HeaderText="BranchID" Visible="false" DataType="System.String" HeaderStyle-Width="100px" />
                                <telerik:GridBoundColumn DataField="DoctorID" UniqueName="DoctorID" Visible="false" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="EntrySource" UniqueName="EntrySource"
                                    HeaderStyle-Width="80px" DataType="System.DateTime" Visible="false" />
                                <telerik:GridBoundColumn DataField="StepID" UniqueName="StepID"
                                    HeaderStyle-Width="80px" DataType="System.DateTime" Visible="false" />
                                   <telerik:GridNumericColumn DataField="JobTypeSoftwareSubComponentID" UniqueName="JobTypeSoftwareSubComponentID" Visible="false"
                                    NumericType="Number" />
                            </Columns>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlAttempt" runat="server" Visible="false">
            <div class="Control_Holder">
                <telerik:RadGrid ID="grdAttemptInfo" runat="server" SkinID="Pages_Grid_Without_Height_OK"
                    AutoGenerateColumns="false" TabIndex="-1"
                    AllowMultiRowEdit="false" GridLines="Both" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                    OnNeedDataSource="grdAttemptInfo_NeedDataSource" OnPreRender="grdAttemptInfo_PreRender"
                    OnItemCommand="grdAttemptInfo_ItemCommand" OnItemDataBound="grdAttemptInfo_ItemDataBound"
                    OnItemCreated="grdAttemptInfo_ItemCreated" Height="250px">
                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None">
                        <Columns>

                            <telerik:GridTemplateColumn UniqueName="FileContent" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Content" ItemStyle-VerticalAlign="Middle" Visible="true">
                                <ItemTemplate>
                                    <%--<a download="" href='<%# Eval("VirtualFilePath") %>'  runat="server" target="_blank" visible='<%# Eval("FileGroupType").ToString().ToUpper() != "" ? true:false %>'>Download</a>--%>
                                    <asp:LinkButton ID="lnkbtnDownload" runat="server" Text="Download" OnClick="lnkbtnDownload_Click"
                                        Visible='<%# Eval("FileGroupType").ToString().ToUpper() != "" ? true:false %>'>
                                    </asp:LinkButton>
                                    <%-- <telerik:RadBinaryImage ID="rbiFileContent" runat="server" AutoAdjustImageControlSize="false"
                                        visible='<%# Eval("FileGroupType").ToString().ToUpper() == "IMAGE" ? true:false %>' 
                                        ImageAlign="AbsMiddle" DataValue='<%# Eval("FileContent")%>'  ResizeMode="None"
                                        Width="100%" EnableViewState="true" Height="50px" />
                                    <asp:LinkButton ID="lnkbtnview" runat="server" Text="View" OnClick="lnkbtnview1_Click"
                                       visible='<%# Eval("FileGroupType").ToString().ToUpper() == "IMAGE" ? true:false %>'>
                                    </asp:LinkButton>


                                    <audio controls id="auPlayer" runat="server" style="width: 165px;"  visible='<%# Eval("FileGroupType").ToString().ToUpper() == "AUDIO" ? true:false %>'>
                                        <source src=<%# Eval("VirtualFilePath") %>  type="audio/mpeg">                                             
                                   </audio>

                                    <a href='<%# Eval("VirtualFilePath") %>'  runat="server" target="_blank" visible='<%# Eval("FileGroupType").ToString().ToUpper() == "DOWNLOAD" ? true:false %>'>Download</a>
                                 
                                    <video  controls id="vPlayer"  ResizeMode="None" Height="100px" runat="server" visible='<%# Eval("FileGroupType").ToString().ToUpper() == "VIDEO" ? true:false %>'>                                      
                                      <source  src=<%# Eval("VirtualFilePath") %> >   
                                        Your browser does not support the video tag.
                                    </video>--%>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridDateTimeColumn DataField="ResponseDate" UniqueName="ResponseDate#" HeaderText="Response Date"
                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                DataFormatString="{0:dd-MM-yyyy}" ReadOnly="true">
                            </telerik:GridDateTimeColumn>
                            <telerik:GridBoundColumn DataField="ChecklistRemark" UniqueName="ChecklistRemark"
                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                HeaderStyle-Font-Bold="false" Visible="true" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="ChecklistRemark1" UniqueName="ChecklistRemark1"
                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                HeaderStyle-Font-Bold="false" Visible="true" Display="false" />
                            <telerik:GridBoundColumn DataField="ChecklistRemark2" UniqueName="ChecklistRemark2"
                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                HeaderStyle-Font-Bold="false" Visible="true" Display="false" />
                            <telerik:GridBoundColumn DataField="Attempt" UniqueName="Attempt" HeaderText="Communication Type"
                                DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="false"
                                Visible="true" ReadOnly="true" ItemStyle-Wrap="true" />
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="100px" Visible="true" />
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


            </div>
        </asp:Panel>


        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed;" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="-1" Visible="false"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="25" Visible="false">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/" Visible="false"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"
                            Visible="false"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            Visible="false" CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="26"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            Visible="false" CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="27"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="28" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="29" Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="30" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="31" Visible="false" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="32" />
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
        <asp:SqlDataSource ID="dsPriority" runat="server" OnInit="dsPriority_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStatus" runat="server" OnInit="dsStatus_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent1" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <telerik:RadToolTip ID="tltpQuery" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="600px" Height="350px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="txtChecklistRemarks"
                            Enabled="false" TabIndex="33" BorderColor="Blue" Width="570px" Height="300" EditModes="Design"
                            BackColor="GrayText">
                        </telerik:RadEditor>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        
<telerik:RadToolTip ID="tltpPageLoadMessage" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
           
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
            <table class="PanelTable" border="0">
               

             
                 <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color:red; font-weight: bold; font-size: 20px">&#9888; Warning!!! &#9888;</span></td>
                            </tr>

                           <%--  <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <span>
                                        <label  id="PageLoadMsg" runat="server"></label>
                                     </span>

                                </td>
                            </tr>--%>

                            <tr style="color:blue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;background-color: gold;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                      This page will not be available from 11th April. 2022 please login into new labguru updated version on below URL :
                                        <br />
                                       
                                        <asp:HyperLink id="HyperLiveUrl" 
                                             
                                              Target="_new"
                                              runat="server"
                                            style="color: blue;
                                                font-family: 'Arial, Helvetica, sans-serif';
                                                font-size: 20px;
                                                font-weight: bolder;"/>  

                                     </span></h4>
                                          <h4> <span>
                                       
                                           Your user credentials remain the same.<br />
                                              <br />
                                          If you have any question please contact Labguru Team - 8087465527  <h4><span><span>
                                          </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thanks for your kind support </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                
                
            </table>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpSendEmailQuery" Position="Center" Animation="Resize"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="640px"
            Height="420px" ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="txtChecklistEmail"
                            Enabled="true" TabIndex="34" BorderColor="Blue" Width="610px" Height="350" EditModes="Design">
                        </telerik:RadEditor>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Button ID="btnSendEmail" runat="server" OnClick="btnSendEmail_Click" Text="Send Email"
                            OnClientClick="if ( !confirm('Are you sure to send email?')) return false;" Visible="true"
                            CssClass="btnEmail" />
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
    </form>
</body>
</html>
