<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_TGoodsReceipt.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_TGoodsReceipt" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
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
    </style>
    <style type="text/css">
        .styled-button {
            background-color: #606c88;
            color: #fff;
            font-family: 'Helvetica Neue',sans-serif;
            font-size: 12px;
            line-height: 30px;
            border-radius: 20px;
            -webkit-border-radius: 20px;
            -moz-border-radius: 20px;
            border: 0;
            text-shadow: #C17C3A 0 -1px 0;
            width: 100px;
            height: 32px;
        }

        .ShowCleander {
            z-index: 9999;
        }
    </style>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            Number.prototype.round = function (decimals) {
                return Number((Math.round(this + "e" + decimals) + "e-" + decimals));
            }

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnViewFile") != -1) || eventArgs.EventTarget.indexOf("btnExportToExcel") != -1
                    || eventArgs.EventTarget.indexOf("btnExportToExcelError") != -1) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnExport") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                if ((eventArgs.EventTarget.indexOf("gridBtnExcelError") != -1)
                ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Confirm() {
                var confirm_value = document.createElement("INPUT");
                confirm_value.type = "hidden";
                confirm_value.name = "confirm_value";
                if (confirm("Do you want to AutoGenerate Number?")) {
                    confirm_value.value = "Yes";
                } else {

                    confirm_value.value = "No";
                }
                document.forms[0].appendChild(confirm_value);

            }

            function Open_SupplierOrderInvoice(varSOITranstionNo, varPaymentDueDate) {
                var oWnd = radopen("../Account/pg_pm_acc_TSupplierOrderInvoice.aspx?TransactionNumber=" + varSOITranstionNo + "&PaymentDueDate=" + varPaymentDueDate, "RadWindow1");
                oWnd.Center();
            }
            function Confirmation(BTN) {
                return confirm("Are you sure to Proceed ?");
            }
            function Open_LinkReport(varTransNo, varFileName, varFlag) {
                var oWnd = radopen("../General/pg_General_TUploadScannedFiles.aspx?TransNo=" + varTransNo + "&FileName=" + varFileName + "&Flag=" + varFlag, "RadWindow1");
                oWnd.Center();
            }

            function Open_PP_TDocuments(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varPageNameForUploadFiles, varPageID) {
                var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_Documents.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID + "&PageNameForUploadFiles=" + varPageNameForUploadFiles + "&PageID=" + varPageID, "rdWinLinkPage");
                oWnd.Cente
                ClientShow(oWnd);
            }
            function Open_TUpdatelotnumber(varSoftwareSubcomponentID, varGoodsReceiptID, varReferenceID, varItemID) {
                debugger;
                var oWnd = radopen("../ProductionPlanning1/pg_pp_TUpdatelotnumber.aspx?SoftwareSubcomponentID=" + varSoftwareSubcomponentID + "&GoodsReceiptID=" + varGoodsReceiptID + "&ReferenceID=" + varReferenceID + "&ItemID=" + varItemID, "RadWindow1");
                oWnd.Center();
            }

            function Open_TInspection(varSoftwareSubcomponentID, varGoodsReceiptID, varReferenceID, varItemID, varGoodsReceiptDatailID, varItem) {
                debugger;
                var oWnd = radopen("../LinkForms/pg_mm_TGoodsReceipt_Inspection.aspx?SoftwareSubcomponentID=" + varSoftwareSubcomponentID + "&GoodsReceiptID=" + varGoodsReceiptID + "&ReferenceID=" + varReferenceID + "&ItemID=" + varItemID + "&GoodsReceiptDatailID=" + varGoodsReceiptDatailID + "&Item=" + varItem, "RadWindow1");
                oWnd.Center();
            }
            function ChooseFileFunction() {
                debugger;
               <%-- //var fileToUpload = document.getElementById('<%= fuBtnUpload.ClientID %>');--%>
                var formData = new FormData();
                var totalFiles = document.getElementById("fuBtnUpload").files.length;
                for (var i = 0; i < totalFiles; i++) {
                    var file = document.getElementById("fuBtnUpload").files[i];
                    formData.append("fuBtnUpload", file);
                }
                var Datavalue = { "fileCount": totalFiles };
                $.ajax({
                    type: "POST",
                    url: '<%= ResolveUrl("~/pg_mm_TGoodsReceipt.aspx/btnAttached_fn") %>',
                    data: Datavalue,
                    contentType: 'application/json; charset=utf-8',
                    error: function (XMLHttpRequest, textStatus, errorThrown) {
                        alert("Request: " + XMLHttpRequest.toString() + "\n\nStatus: " + textStatus + "\n\nError: " + errorThrown);
                    },
                    success: function (result) {
                        alert("We returned: " + result);
                    }
                });


            }

            function RoundToNumber(Number, digits) {

                if (digits === undefined) {
                    digits = 0;
                }

                var multiplicator = Math.pow(10, digits);
                Number = parseFloat((Number * multiplicator).toFixed(11));
                return Math.round(Number) / multiplicator;
            }

            var varUnitsClientID = ""; var varRateClientID = ""; var varDiscountClientID = "";
            var varAmountClientID = ""; var varIGSTRateClientID = ""; var varCGSTRateClientID = ""; var varSGSTRateClientID = "";
            var varIGSTAmountClientID = ""; var varCGSTAmountClientID = ""; var varSGSTAmountClientID = "";

            function CalculationOfGST() {
                // debugger
                var varResult = 0;

                var varUnits = document.getElementById(varUnitsClientID);
                var varRate = document.getElementById(varRateClientID);
                var varDiscount = document.getElementById(varDiscountClientID);

                var varAmount = document.getElementById(varAmountClientID);

                var varIGSTRate = document.getElementById(varIGSTRateClientID);
                var varCGSTRate = document.getElementById(varCGSTRateClientID);
                var varSGSTRate = document.getElementById(varSGSTRateClientID);

                var varIGSTAmount = document.getElementById(varIGSTAmountClientID);
                var varCGSTAmount = document.getElementById(varCGSTAmountClientID);
                var varSGSTAmount = document.getElementById(varSGSTAmountClientID);

                varIGSTAmount.value = ((parse(varAmount.value) * parse(varIGSTRate.value)) / 100).round(2);
                varCGSTAmount.value = ((parse(varAmount.value) * parse(varCGSTRate.value)) / 100).round(2);
                varSGSTAmount.value = ((parse(varAmount.value) * parse(varSGSTRate.value)) / 100).round(2);


                if (varUnitsClientID == args[0]) {
                    varRate.focus();
                }
                else if (varRateClientID == args[0]) {
                    //varDiscount.focus();
                }
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTGoodsReceipt" runat="server" defaultbutton="btnrdwinClose">

        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" OnAjaxRequest="ajxmngr_AjaxRequest" runat="server"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="false" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdReferenceDocItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGoodsReceipt_TCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdReferenceDocItemDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdReferenceDocItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUStockIsManagedInSubDivision" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblGoodsReceiptNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingSystemDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUStockIsManagedInSubDivision" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblGoodsReceiptNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingSystemDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingSystemDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblGoodsReceiptNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnGoodsReceipt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbLotNumberUpdateType">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="cmbLotNumberUpdateType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="divfileupload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="divmanualupload" UpdatePanelRenderMode="Inline" />

                        <%--<telerik:AjaxUpdatedControl ControlID="tltpLotNumberDetails" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnViewErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpLotNumberDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpImportErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnExport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnExport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnAttached">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtSupplierDocumentNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDocumentNumber" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtSupplierDocumentDate" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierDocumentDate">
                    <UpdatedControls>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGateEntryNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtGateEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGateEntryDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGateEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGateEntryReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnGageEntryNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnGageEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGateEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGateEntryDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGateEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGateEntryReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReferenceDocType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbReferenceDocType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGoodsReceiptNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnGoodsReceipt">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOtherGroupTCDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOtherGroupTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOtherGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchaseCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasecategorycode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchaseCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--<telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchaseCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasecategorycode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchaseCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchaseCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasecategorycode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchaseCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%-- <telerik:AjaxSetting AjaxControlID="btnAutoGenerateNumber">
                     <UpdatedControls>
                          <telerik:AjaxUpdatedControl ControlID="tltpAssetDetails" UpdatePanelRenderMode="Inline" />
                     </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbSupplierType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPurchaseCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchasecategorycode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurchaseCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpPaymentDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSupplierDocumentDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdGoodsReceipt_TCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGoodsReceipt_TCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- Assets--%>
                <telerik:AjaxSetting AjaxControlID="btnAssociatedInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpAssetDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAssociatedInfo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpAssetDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnupdateLOTNumber_Top">

                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpLotNumberDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnupdateLOTNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpLotNumberDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnUpdate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpAssetDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExportToExcel">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdReferenceDocItemDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExportToExcelError">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="chkSupplierOrderInvoice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingSystemsoi">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdFinanceReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFinanceReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnUpdateRate_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnUpdateRate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>

                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnShowBarcodeDetail_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnShowBarcodeDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- Assets--%>

                <telerik:AjaxSetting AjaxControlID="btnUpdateExtTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnInspectionReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnInspectionReport_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGoodReciept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplierInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentManagement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSupOrdInv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumsystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystemsoi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierinvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpReceiptDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdReferenceDocItemDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnUpdatelotNumberdetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUpdatelotnumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdUpdatelotnumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUpdatelotnumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLotNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnok" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSequence" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkSetLotNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLotNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSequence" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpMfgDate" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtLotNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUpdatelotnumber" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSequence">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUpdatelotnumber" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpSelectAll">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUpdatelotnumber" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpMfgDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUpdatelotnumber" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnok">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLotNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSequence" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkSetLotNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUpdatelotnumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpMfgDate" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <asp:Panel ID="pnlMain" runat="server">
            <asp:HiddenField ID="hdfItemLotNumberingID" runat="server" Value="0" />
            <asp:HiddenField ID="hdfItemBatchLevelID" runat="server" Value="0" />
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td align="center">
                        <div style="border: 2px solid #a1a1a1; padding: 10px 40px; width: 300px; background-color: Olive; text-align: center; font-weight: bold; border-radius: 25px;">
                            GOODS RECEIPT
                        </div>
                        <%--<asp:Label ID="lblScreenInformation" runat="server" CssClass="Screen_HeaderInformation"
                        Text="GOODS RECEIPT" SkinID="ScreenInformation"></asp:Label>--%>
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


                            <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" TabIndex="-1" OnClick="lnkbtnPrevious_Click"
                                Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadTextBox ID="txtRecord_Top" AutoPostBack="true" OnTextChanged="txtRecord_Top_TextChanged"
                                runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount" DataType="System.Int32"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                                Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext_Top" runat="server" TabIndex="-1" OnClick="lnkbtnNext_Click"
                                Text=">" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo_Top" runat="server" TabIndex="-1" OnClick="lnkbtnGo_Click"
                                Text="Go" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton_Top" runat="server">
                            <asp:Button ID="btnupdateLOTNumber_Top" runat="server" Text="Update Lot Number" ToolTip="Click To update Lot Number"
                                OnClick="btnUpdatelotnumbertooltip_Click" TabIndex="25" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnInspectionReport_Top" runat="server" Text="Print Inspection Report" ToolTip="Click To View Inspection Report"
                                OnClick="btnInspectionReport_Click" TabIndex="25" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnShowBarcodeDetail_Top" runat="server" Text="Show Barcode Detail" ToolTip="Click To View Barcode Detail"
                                OnClick="btnShowBarcodeDetail_Click" TabIndex="24" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnAccountEffect_Top" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                                OnClick="btnAccountEffect_Click" TabIndex="24" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnUpdateRate_Top" runat="server" Text="Update"
                                OnClick="btnUpdateRate_Click" TabIndex="24" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnAssociatedInfo_Top" runat="server" Text="View/Edit Assets Information"
                                OnClick="btnAssociatedInfo_click" TabIndex="24" CssClass="Operation_Button" Visible="false"
                                CommandName="Print" />
                            <asp:Button ID="lnkbtnPrintBarcode_Top" runat="server" Text="Print Barcode" OnClick="lnkbtnPrintBarcode_click"
                                TabIndex="24" CssClass="Operation_Button" Enabled="false" />
                            <asp:Button ID="lnkbtnPrintNewBarcode_Top" runat="server" Text="Print New Barcode" OnClick="lnkbtnPrintNewBarcode_Click"
                                TabIndex="24" CssClass="Operation_Button" Enabled="false" />
                            <asp:Button ID="lnkbtnPrintBarcodeSerialNo_Top" runat="server" Text="Print Barcode Serial No" OnClick="lnkbtnPrintBarcodeSerialNo_Click"
                                TabIndex="31" CssClass="Operation_Button" Enabled="false" />
                            <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                                Width="45px" TabIndex="-1" OnClick="btnPrint_Click" CommandName="Print" />
                            <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                                TabIndex="-1" Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                                CommandName="Save" />
                            <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                                TabIndex="-1" Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                                TabIndex="-1" Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                            <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" Visible="true" CssClass="Operation_Button"
                                TabIndex="-1" Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                            <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                                TabIndex="-1" Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                            <%--<asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                                TabIndex="-1" OnClick="btnSaveAndAuthorize_Click" ValidationGroup="SavingValidation"
                                Width="87px" CommandName="SaveAndAuthorize" />--%>
                            <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                                TabIndex="-1" Width="60px" CommandName="Language" OnClick="btnLanguage_Click" />
                            <asp:Button ID="btnUpdateExtTCD_Top" runat="server" Text="Update Ext TCD" CssClass="Operation_Button"
                                TabIndex="-1" OnClick="btnUpdateExtTCD_Click" Width="87px" ValidationGroup="SavingValidation"
                                CommandName="UpdateExtTCD" OnClientClick="if ( ! Confirmation(btnUpdateExtTCD)) return false;" />
                            <asp:HiddenField ID="dtpOperationalDate_Top" runat="server" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <asp:Panel ID="pnlGoodReciept" runat="server">
                        <table class="PanelTable">
                            <tr>
                                <td class="TD1_1"></td>
                                <td class="TD1_3"></td>
                                <td class="TD1_3"></td>
                            </tr>
                            <%--  <tr>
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
                           
                        </tr>--%>
                            <tr>
                                <td>
                                    <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                        AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" TabIndex="1"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton TabIndex="-1" ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnOrganizationUnit_Click" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Logistic_Text_ReadOnly"
                                        TabIndex="-1" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                    <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                                    <asp:HiddenField ID="hdfOUStockIsManagedInSubDivision" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblNumberingSystem" runat="server" SkinID="RequiredField" Text="Num. system"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbNumberingSystem" runat="server" SkinID="Logistic_Combo"
                                        TabIndex="2" HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged"
                                        AutoPostBack="true">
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
                                    <telerik:RadTextBox ID="txtNumberingSystemDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblGoodsReceiptNumber" runat="server" Text="Goods receipt no." SkinID="RequiredAndUniqueField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtGoodsReceiptNumber" runat="server"
                                        TabIndex="3">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton TabIndex="-1" ID="imgbtnGoodsReceipt" OnClick="imgbtnGoodsReceipt_Click"
                                        runat="server" ImageUrl="../Image/Component_Search.png" />
                                    <asp:HiddenField ID="hdfGoodsReceiptNumber" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblReceiptDate" runat="server" Text="Receipt date" SkinID="RequiredField"></asp:Label>
                                </td>
                                <%--<td class="calendar">
                                    <asp:TextBox ID="txtReceiptDate" runat="server" ValidationGroup="SavingValidation"
                                        AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                        TabIndex="4" />
                                    <asp:Calendar ID="calReceiptDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                        OnSelectionChanged="calReceiptDate_SelectionChanged"></asp:Calendar>
                                    <asp:PopupControlExtender ID="pceReceiptDate" runat="server" TargetControlID="txtReceiptDate"
                                        PopupControlID="calReceiptDate" BehaviorID="ReceiptDate" />
                                </td>--%>
                                <td>
                                    <telerik:RadDatePicker ID="dtpReceiptDate" runat="server" SkinID="Logistic_DTP" AutoPostBack="true"
                                        TabIndex="4" OnSelectedDateChanged="dtpReceiptDate_SelectedDateChanged">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                                </td>

                                <td>
                                    <asp:Label ID="lblStatusSet" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Logistic_Combo" AutoPostBack="false"
                                        OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" TabIndex="5" Visible="false">
                                    </telerik:RadComboBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtReferenceEntryNumber" runat="server"
                                        TabIndex="6">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                                </td>
                                <%--<td class="calendar">
                                    <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                        AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                        TabIndex="8" />
                                    <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                        OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                                    <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                        PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                                </td>--%>
                                <td>
                                    <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Logistic_DTP" TabIndex="7">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Label ID="lblSupplierinvno" runat="server" Text="Supplier Inv. No." SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierinvno" runat="server" TabIndex="8"
                                        AutoPostBack="true">
                                    </telerik:RadTextBox>
                                </td>
                                <td style="display: none;">
                                    <asp:Label ID="lblSupplierDocumentNumber" runat="server" Text="Supplier doc. no."></asp:Label>
                                </td>
                                <td style="display: none;">
                                    <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierDocumentNumber" runat="server"
                                        OnTextChanged="txtSupplierDocumentNumber_TextChanged" AutoPostBack="true" TabIndex="9">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblSupplierDocumentDate" runat="server" Text="Supplier Inv. Date" SkinID="RequiredField"></asp:Label>
                                </td>
                                <%-- <td class="calendar">
                                    <asp:TextBox ID="txtSupplierDocumentDate" runat="server" ValidationGroup="SavingValidation"
                                        AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                        TabIndex="10" />
                                    <asp:Calendar ID="calSupplierDocumentDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                        OnSelectionChanged="calSupplierDocumentDate_SelectionChanged"></asp:Calendar>
                                    <asp:PopupControlExtender ID="pceSupplierDocumentDate" runat="server" TargetControlID="txtSupplierDocumentDate"
                                        PopupControlID="calSupplierDocumentDate" BehaviorID="SupplierDocumentDate" />
                                </td>--%>
                                <td>
                                    <telerik:RadDatePicker SkinID="Logistic_DTP" ID="dtpSupplierDocumentDate" runat="server"
                                        TabIndex="10" Enabled="true">
                                    </telerik:RadDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblFormtoissue" runat="server" Text="Form To Issue"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbFormtoissue" runat="server" SkinID="Logistic_Combo" AutoPostBack="true"
                                        OnSelectedIndexChanged="cmbFormtoissue_SelectedIndexChanged" TabIndex="11">
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lbltxtFormSerialNo" runat="server" Text="Form Serial No"></asp:Label>
                                </td>
                                <td colspan="1">
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtFormSerialNo" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblFormIssueDate" runat="server" Text="Form Issue Date"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker SkinID="Logistic_DTP" ID="dtpFormIssueDate" runat="server" Enabled="false" TabIndex="12">
                                    </telerik:RadDatePicker>
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkIsRCMinvoice" runat="server" Text="Is RCM Invoice" TabIndex="13" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBillOfEntryNumber" runat="server" Text="Bill of entry no."></asp:Label>
                                </td>
                                <td colspan="3">
                                    <telerik:RadTextBox SkinID="Logistic_Text" ID="txtBillOfEntryNumber" runat="server" TextMode="SingleLine"
                                        TabIndex="14">
                                    </telerik:RadTextBox>
                                </td>

                                <td>
                                    <asp:Label ID="lblFromDate" runat="server" Text="GR From Date"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker SkinID="Logistic_DTP" ID="dtpFromDate" runat="server" TabIndex="15">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Label ID="lblToDate" runat="server" Text="GR To Date"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker SkinID="Logistic_DTP" ID="dtpToDate" runat="server" TabIndex="16">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Button ID="btnExportToExcel" runat="server" OnClick="btnExportToExcel_Click" Text="Export To Excel" CssClass="btn_Red" TabIndex="17" />
                                </td>
                            </tr>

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
                    <asp:Panel ID="pnlReference" runat="server">
                        <table class="PanelTable">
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
                                    <asp:Label ID="lblReferenceDocType" runat="server" Text="Ref. doc. type" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbReferenceDocType" runat="server"
                                        TabIndex="18" OnSelectedIndexChanged="cmbReferenceDocType_SelectedIndexChanged"
                                        AutoPostBack="true">
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblRefDocNo" runat="server" Text="Ref. doc. no." SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtRefDocNo" runat="server" TabIndex="19"
                                        OnTextChanged="txtRefDocNo_TextChanged" AutoPostBack="true">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnRefDocNo" TabIndex="-1" OnClick="imgbtnRefDocNo_Click"
                                        runat="server" ImageUrl="../Image/Component_Search.png" />
                                    <asp:HiddenField ID="hdfRefDocID" runat="server" />
                                    <asp:HiddenField ID="hdfRefDocReferenceID" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblRefDocDate" runat="server" Text="Ref. doc. date"></asp:Label>
                                </td>
                                <%--<td>
                                    <asp:TextBox ID="txtRefDocDate" ReadOnly="true" runat="server" SkinID="Logistic_TextBox_For_Date"
                                        TabIndex="-1">
                                    </asp:TextBox>
                                </td>--%>
                                <td>
                                    <telerik:RadDatePicker ID="txtRefDocDate" Enabled="false" runat="server" SkinID="Logistic_DTP" TabIndex="-1">
                                    </telerik:RadDatePicker>
                                </td>
                                <td colspan="2">
                                    <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_LightBlue" Text="Get Detail"
                                        TabIndex="20" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                                </td>
                            </tr>
                            <tr style="display: none">
                                <td>
                                    <asp:Label ID="lblGateEntryNo" runat="server" Text="Gate entry no."></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtGateEntryNo" runat="server"
                                        TabIndex="-1" OnTextChanged="txtGateEntryNo_TextChanged" AutoPostBack="true">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton TabIndex="-1" ID="imgbtnGageEntryNo" OnClick="imgbtnGageEntryNo_Click"
                                        runat="server" ImageUrl="../Image/Component_Search.png" />
                                    <asp:HiddenField ID="hdfGateEntryID" runat="server" />
                                    <asp:HiddenField ID="hdfGateEntryReferenceID" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblGateEntryDate" runat="server" Text="Gate entry date"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtGateEntryDate" ReadOnly="true" runat="server" SkinID="Logistic_TextBox_For_Date"
                                        TabIndex="-1">
                                    </asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label7" runat="server" Text="Supplier Order Invoice"
                            SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlSupOrdInv" runat="server">
                        <table class="PanelTable">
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
                                <td colspan="2">
                                    <asp:CheckBox ID="chkSupplierOrderInvoice" runat="server" Text="Generate Supplier Order Invoice" TabIndex="21"
                                        AutoPostBack="true" Enabled="false" OnCheckedChanged="chkSupplierOrderInvoice_CheckedChanged" />
                                </td>
                                <td>
                                    <asp:Label ID="lblNumberingSystemsoi" runat="server" SkinID="RequiredField" Text="Num. system"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbNumberingSystemsoi" runat="server" SkinID="Logistic_Combo"
                                        TabIndex="22">
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblSOITransactionNo" runat="server" Text="SOI Transaction No." SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <asp:LinkButton ID="lnkbtnSOITransactionNo" runat="server" ForeColor="Blue"
                                        ToolTip="Click to Supplier Oreder Invoice Information" OnClick="lnkbtnSOITransactionNo_Click"></asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader3" runat="server" Text="Supplier Document Information"
                            SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlSupplierInformation" runat="server">
                        <table class="PanelTable">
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
                                    <asp:Label ID="lblSupplierType" runat="server" Text="Supplier type"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbSupplierType" Enabled="false" runat="server" SkinID="Logistic_Combo"
                                        TabIndex="-1" AutoPostBack="false" OnSelectedIndexChanged="cmbSupplierType_SelectedIndexChanged">
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblPurchaseCategory" runat="server" Text="Purchase type Group"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPurchasecategorycode" runat="server"
                                        TabIndex="-1" SkinID="Logistic_Text_Mid" ReadOnly="true">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfPurchaseCategoryID" runat="server" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPurchaseCategory" runat="server"
                                        SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblSupplierCode" runat="server" Text="Supplier"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtSupplierCode" runat="server" SkinID="Logistic_Text_Mid"
                                        ReadOnly="true" TabIndex="-1" AutoPostBack="false" OnTextChanged="txtSupplierCode_TextChanged">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton TabIndex="-1" ID="imgbtnSupplierCode" Visible="false" OnClick="imgbtnSupplierCode_Click"
                                        Enabled="false" runat="server" ImageUrl="../Image/Component_Search.png" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtSupplierDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfSupplierID" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblBranch" runat="server" Text="Branch"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtBranchCode" runat="server"
                                        ReadOnly="true" TabIndex="-1" AutoPostBack="true" OnTextChanged="txtBranchCode_TextChanged"
                                        SkinID="Logistic_Text_Mid">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton TabIndex="-1" ID="imgbtnBranch" Enabled="false" Visible="false"
                                        runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnBranch_Click" />
                                    <asp:HiddenField ID="hdfSupplierBranchID" runat="server" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtBranch" runat="server" SkinID="Logistic_Text_ReadOnly"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr id="trSupName" runat="server">
                                <td>
                                    <asp:Label ID="lblSupplierName" runat="server" Text="Supplier name"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtSupplierName" runat="server" ReadOnly="true" SkinID="Logistic_Text_Mid"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfSupplierRight" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblPayTerm" runat="server" Text="Pay term"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtPayTermCode" TabIndex="23" runat="server" SkinID="Logistic_Text_Mid" ReadOnly="true">
                                    </telerik:RadTextBox>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtPayTermDescription" runat="server" SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfPayTermID" runat="server" />
                                    <asp:HiddenField ID="hdfDueDays" runat="server" />
                                </td>
                                <td>
                                    <asp:Label ID="lblPaymentDueDate" runat="server" Text="Payment due date"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpPaymentDueDate" SkinID="Logistic_DTP" DateInput-ReadOnly="true" runat="server" TabIndex="24">
                                    </telerik:RadDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblCurrency" runat="server" Text="Currency"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbCurrency" runat="server" TabIndex="-1" HighlightTemplatedItems="true"
                                        SkinID="Logistic_Combo" AutoPostBack="true" DropDownWidth="200" Enabled="false">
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
                                                        <asp:Label ID="lblCurrencyDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblExchangeRate" runat="server" Text="Exchange rate"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Logistic_Text_Mid_ExchangeRate" ID="txtExchangeRate"
                                        ReadOnly="true" runat="server" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                    </telerik:RadTextBox>
                                </td>

                                <td>
                                    <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD" Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtGroupTCDCode" ReadOnly="true"
                                        runat="server" TabIndex="-1" SkinID="Logistic_Text_Mid" AutoPostBack="true" Visible="false">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton TabIndex="-1" ID="imgbtnGroupTCD" Visible="false" Enabled="false"
                                        runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnOtherGroupTCD_click" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtGroupTCDDescription" runat="server"
                                        SkinID="Logistic_Text_ReadOnly" TabIndex="-1" Visible="false">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfGroupTCDID" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader4" runat="server" Text="Item Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlItemDetails" runat="server">
                        <br />
                        <telerik:RadGrid ID="grdReferenceDocItemDetails" runat="server" TabIndex="25" SkinID="Logistic_Grid_Without_Height"
                            Height="300px" OnPreRender="grdReferenceDocItemDetails_PreRender" OnNeedDataSource="grdReferenceDocItemDetails_NeedDataSource"
                            OnItemCreated="grdReferenceDocItemDetails_ItemCreated" OnItemDataBound="grdReferenceDocItemDetails_ItemDataBound"
                            OnItemCommand="grdReferenceDocItemDetails_ItemCommand" OnCustomAggregate="grdReferenceDocItemDetails_CustomAggregate"
                            ShowFooter="true">
                            <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Item : " runat="server" SkinID="No_Skin"></asp:Label>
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
                                    <telerik:GridNumericColumn DataType="System.Int32" DataField="GoodsReceiptDetailID"
                                        UniqueName="GoodsReceiptDetailID" Visible="false">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="GoodsReceiptID" UniqueName="GoodsReceiptID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                        DataType="System.Int32" Visible="false" NumericType="Number" />
                                    <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                                        HeaderStyle-Width="60px" DataType="System.Int16" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridDropDownColumn DataField="ItemNatureID" HeaderText="Item Nature" UniqueName="ItemNatureID"
                                        DataType="System.Byte" HeaderStyle-Width="100px" ListTextField="Description"
                                        ListValueField="ItemNatureID" DataSourceID="dsItemNature" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                        DataType="System.Int32" NumericType="Number" HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="Code"
                                        HeaderStyle-Width="70px" DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" HeaderStyle-Width="150px"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Item1" UniqueName="Item1" HeaderText="Item Description (Org. Lang.)"
                                        HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Top"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID" Visible="false" DataType="System.Int32"
                                        NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                                        HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" DataType="System.String"
                                        ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM$$" HeaderText="UOM" HeaderStyle-Width="200px"
                                        DataType="System.String" HeaderStyle-Font-Italic="true" />

                                    <telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="Lot Number" DataField="LotNumber"
                                        UniqueName="LotNumber" DataType="System.string" ItemStyle-HorizontalAlign="Center" Visible="true">
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="lnkbtnUpdateLotNumber" runat="server" ForeColor="Blue" Text="..." ToolTip="UPDATE LOT NUMBER"
                                                OnClick="btnUpdatelotnumber_Click"></asp:LinkButton>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="Inspection" DataField="Inspection"
                                        UniqueName="Inspection" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="lnkbtnInspection" runat="server" ForeColor="Blue" Text="..." ToolTip="SPECIFIC REQUIREMENT"
                                                OnClick="btnInspection_Click"></asp:LinkButton>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridCheckBoxColumn DataField="DecimalAllowed" HeaderText="DecimalAllowed"
                                        Visible="false" DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="75px"
                                        ItemStyle-HorizontalAlign="Center" />
                                    <telerik:GridNumericColumn DataField="RefDocUnits" UniqueName="RefDocUnits" HeaderText="RefDocUnits"
                                        DataType="System.Decimal" HeaderStyle-Width="100px" NumericType="Number" Visible="false" />
                                    <telerik:GridNumericColumn DataField="RefDocBalanceUnits" UniqueName="RefDocBalanceUnits"
                                        HeaderText="RefDocBalanceUnits" DataType="System.Decimal" HeaderStyle-Width="100px"
                                        NumericType="Number" Visible="false" />

                                    <telerik:GridBoundColumn DataField="ReceivedUnits" UniqueName="ReceivedUnits#" HeaderText="Ordered Units"
                                        DataType="System.Decimal" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="false" Aggregate="Custom"
                                        FooterText=" " FooterStyle-HorizontalAlign="Center" FooterStyle-Width="250px"
                                        FooterStyle-VerticalAlign="Top" DataFormatString="{0:#####0}" />

                                    <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate"
                                        DataType="System.Decimal" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="false" Aggregate="Custom"
                                        FooterText=" " FooterStyle-HorizontalAlign="Center" FooterStyle-Width="250px"
                                        FooterStyle-VerticalAlign="Top" DataFormatString="{0:#####0.00}" />

                                    <telerik:GridBoundColumn DataField="AcceptedUnits" UniqueName="AcceptedUnits#" HeaderText="Accepted Units" HeaderStyle-Font-Bold="true"
                                        DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:#####0}" />
                                    <telerik:GridNumericColumn DataField="AcceptedStorageLocationID" UniqueName="AcceptedStorageLocationID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />

                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                        DataType="System.Decimal" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="false" Aggregate="Custom"
                                        FooterText=" " FooterStyle-HorizontalAlign="Center" FooterStyle-Width="250px"
                                        FooterStyle-VerticalAlign="Top" DataFormatString="{0:#####0.00}" />

                                    <%--  <telerik:GridBoundColumn DataField="Amount" Aggregate="Custom" FooterText="Total : "
                                    UniqueName="Amount" HeaderText="Amount" HeaderStyle-Width="150px" AllowFiltering="false"
                                    DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right"
                                    FooterStyle-Width="250px" FooterStyle-VerticalAlign="Top" ItemStyle-VerticalAlign="Top" />--%>
                                    <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                        HeaderText="OrganizationUnitID" HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" HeaderText="Organization Unit Code"
                                        HeaderStyle-Width="150px" Visible="false" />
                                    <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit$$"
                                        HeaderStyle-Font-Italic="true" DataType="System.String" HeaderText="Organization Unit"
                                        HeaderStyle-Width="250px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="WarehouseID" UniqueName="WarehouseID" HeaderText="WarehouseID"
                                        HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridBoundColumn DataField="WarehouseCode" UniqueName="WarehouseCode@" HeaderStyle-Font-Italic="true"
                                        ReadOnly="true" DataType="System.String" Visible="false" HeaderText="Warehouse Code"
                                        HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="Warehouse" UniqueName="Warehouse$$" HeaderStyle-Font-Italic="true"
                                        DataType="System.String" HeaderText="Warehouse" Visible="false" HeaderStyle-Width="250px" />

                                    <telerik:GridBoundColumn DataField="AcceptedStorageLocationCode" UniqueName="AcceptedStorageLocationCode@"
                                        HeaderText="Accepted SL Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="AcceptedStorageLocation" UniqueName="AcceptedStorageLocation$$"
                                        HeaderText="Accepted SL" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="RejectedUnits" UniqueName="RejectedUnits" HeaderText="Rejected/Less Units"
                                        DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:#####0}" />
                                    <telerik:GridNumericColumn DataField="RejectedStorageLocationID" UniqueName="RejectedStorageLocationID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="RejectedStorageLocationCode" UniqueName="RejectedStorageLocationCode@"
                                        HeaderText="Rejected-In SL Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="RejectedStorageLocation" UniqueName="RejectedStorageLocation$$"
                                        HeaderText="Rejected-In SL" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="RejectionReasonUserDefineTypeID" UniqueName="RejectionReasonUserDefineTypeID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="RejectionReasonUserDefineTypeCode" UniqueName="RejectionReasonUserDefineTypeCode@"
                                        HeaderText="Rejection Reason Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="RejectionReasonUserDefineType" UniqueName="RejectionReasonUserDefineType$$"
                                        HeaderText="Rejected/Less Reason" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDropDownColumn DataField="StockTypeID" HeaderText="Stock Type" UniqueName="StockTypeID#"
                                        DataType="System.Byte" HeaderStyle-Width="200px" ListTextField="Description"
                                        ListValueField="StockTypeID" DataSourceID="dsStockType" Visible="false" />
                                    <telerik:GridDropDownColumn DataField="StockSubTypeID" HeaderText="Stock Sub Type"
                                        UniqueName="StockSubTypeID#" DataType="System.Byte" HeaderStyle-Width="200px"
                                        ListTextField="Description" ListValueField="StockSubTypeID" DataSourceID="dsStockSubType"
                                        Visible="false" />
                                    <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode@" HeaderText="Employee Code"
                                        HeaderStyle-Width="150px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                        HeaderStyle-Width="100px" DataType="System.String" />
                                    <telerik:GridDateTimeColumn DataField="MfgDate" UniqueName="MfgDate" HeaderText="Manufacturing Date"
                                        HeaderStyle-Width="150px" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime"
                                        Visible="false" />
                                    <telerik:GridDateTimeColumn DataField="ExpiryDate" UniqueName="ExpiryDate" HeaderText="Expiry Date"
                                        HeaderStyle-Width="150px" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        HeaderStyle-Width="250px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org. Lang.)"
                                        HeaderStyle-Width="500px" DataType="System.String" />

                                    <%-- New columns start--%>


                                    <telerik:GridNumericColumn DataField="SupTCDAmountPerUnit" UniqueName="SupTCDAmountPerUnit" HeaderText="Supp. TCD Per Unit"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true"
                                        ReadOnly="true" DataFormatString="{0:#####0.00}" />

                                    <telerik:GridNumericColumn DataField="SupTCDAmount" UniqueName="SupTCDAmount" HeaderText="Supp. TCD Amount"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true"
                                        ReadOnly="true" DataFormatString="{0:#####0.00}" />

                                    <telerik:GridNumericColumn DataField="Amount_INR" UniqueName="Amount_INR" HeaderText="Supp. TCD Amount (INR)"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true"
                                        ReadOnly="true" DataFormatString="{0:#####0.00}" />

                                    <telerik:GridNumericColumn DataField="ExtTCDAmountPerUnit" UniqueName="ExtTCDAmountPerUnit" HeaderText="Ext. TCD Amount Per Unit (INR)"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="ExtTCDAmount" UniqueName="ExtTCDAmount" HeaderText="Ext. TCD Amount (INR)"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="ActualRatePerOrder" UniqueName="ActualRatePerOrder" HeaderText="Actule Rate per Order Unit"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="NetAmount_INR" UniqueName="NetAmount_INR" HeaderText="Actule Amount Order Unit (INR)"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="ConsumableUnit" UniqueName="ConsumableUnit" HeaderText="Consumable Unit"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="ConsumableUnitRate" UniqueName="ConsumableUnitRate" HeaderText="Consumable Unit Rate"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0}"
                                        ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="ConsumableUnitAmount" UniqueName="ConsumableUnitAmount" HeaderText="Consumable Unit Amount"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" ReadOnly="true" DataFormatString="{0:#####0}" />


                                    <telerik:GridNumericColumn DataField="SupTCDAmountPerUnit_Consumable" UniqueName="SupTCDAmountPerUnit_Consumbale" HeaderText="Supp. TCD Amount per Consumable Unit"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="SupTCDAmount_Consumable" UniqueName="SupTCDAmount_Consumable" HeaderText="Supp. TCD Amount Consumable Unit"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="ExtTCDAmountPerUnit_Consumable" UniqueName="ExtTCDAmountPerUnit_Consumable" HeaderText="Ext. TCD Amount Per Consumable Unit (INR)"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="ExtTCDAmount_Consumable" UniqueName="ExtTCDAmount_Consumable" HeaderText="Ext. TCD Amount Consumable Unit (INR)"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="ActuleRatePerConsumableUnit" UniqueName="ActuleRatePerConsumableUnit" HeaderText="Actule Rate Per Consumable Unit"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="Amount_INR_Consumable" UniqueName="Amount_INR_Consumable" HeaderText="Actule Amount Consumable Unit (INR)"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true" DataFormatString="{0:#####0.00}"
                                        ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="PurchaseReturnUnits" UniqueName="PurchaseReturnUnits" HeaderText="Purchase Return Units"
                                        HeaderStyle-Width="130px" NumericType="Number" Visible="true" ReadOnly="true" DataFormatString="{0:#####0.00}" />

                                    <%-- New columns start--%>
                                    <telerik:GridNumericColumn DataField="SupDiscountAmountPerUnit" UniqueName="SupDiscountAmountPerUnit" HeaderText="Supp. Discount Amount Per Unit"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true"
                                        ReadOnly="true" DataFormatString="{0:#####0.00}" />

                                    <telerik:GridNumericColumn DataField="SupDiscountAmount" UniqueName="SupDiscountAmount" HeaderText="Supp. Discount Amount"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true"
                                        ReadOnly="true" DataFormatString="{0:#####0.00}" />

                                    <telerik:GridNumericColumn DataField="SupDiscountAmount_INR" UniqueName="SupDiscountAmount_INR" HeaderText="Supp. Discount Amount (INR)"
                                        DataType="System.Decimal" HeaderStyle-Width="130px" NumericType="Number" Visible="true"
                                        ReadOnly="true" DataFormatString="{0:#####0.00}" />




                                    <telerik:GridNumericColumn DataField="ItemTCDDiscountAmount" Aggregate="Custom" UniqueName="ItemTCDDiscountAmount"
                                        FooterText="Total ItemTCD Disc: " HeaderText="Discount Amount" DataFormatString="{0:#####0.00}"
                                        HeaderStyle-Width="150px" DataType="System.Decimal" NumericType="Number" Visible="false" />
                                    <telerik:GridNumericColumn DataField="SuspenseAmount" UniqueName="SuspenseAmount"
                                        HeaderText="SuspenseAmount" DataType="System.Decimal" HeaderStyle-Width="100px"
                                        NumericType="Number" Visible="false" />
                                    <telerik:GridNumericColumn DataField="NetAmountLocal" UniqueName="NetAmountLocal" Visible="false"
                                        HeaderText="Net Amount (INR)" DataType="System.Decimal" HeaderStyle-Width="100px"
                                        NumericType="Number" />
                                    <telerik:GridNumericColumn DataField="NetRate" UniqueName="NetRate" HeaderText="NetRate"
                                        DataType="System.Decimal" HeaderStyle-Width="100px" NumericType="Number" Visible="false" />
                                    <telerik:GridNumericColumn DataField="Cost" Visible="false" UniqueName="Cost" HeaderText="Cost"
                                        ItemStyle-HorizontalAlign="Right" DataType="System.Decimal" HeaderStyle-Width="100px"
                                        NumericType="Number" ReadOnly="true" />

                                    <telerik:GridBoundColumn DataField="CGSTRate" UniqueName="CGSTRate" HeaderText="CGST Rate %"
                                        DataType="System.Decimal" HeaderStyle-Width="85px" ItemStyle-VerticalAlign="Middle"
                                        DataFormatString="{0:#####0.00}" />
                                    <telerik:GridBoundColumn DataField="CGSTAmount" UniqueName="CGSTAmount" HeaderText="CGST Amount"
                                        DataType="System.Decimal" HeaderStyle-Width="85px" ItemStyle-VerticalAlign="Middle" Aggregate="Sum"
                                        FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px" DataFormatString="{0:#####0.00}"
                                        FooterStyle-VerticalAlign="Top" />


                                    <telerik:GridBoundColumn DataField="SGSTRate" UniqueName="SGSTRate" HeaderText="SGST Rate %"
                                        DataType="System.Decimal" HeaderStyle-Width="85px" ItemStyle-VerticalAlign="Middle"
                                        DataFormatString="{0:#####0.00}" />
                                    <telerik:GridBoundColumn DataField="SGSTAmount" UniqueName="SGSTAmount" HeaderText="SGST Amount"
                                        DataType="System.Decimal" HeaderStyle-Width="85px" ItemStyle-VerticalAlign="Middle" Aggregate="Sum"
                                        FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px" DataFormatString="{0:#####0.00}"
                                        FooterStyle-VerticalAlign="Top" />


                                    <telerik:GridBoundColumn DataField="IGSTRate" UniqueName="IGSTRate" HeaderText="IGST Rate %"
                                        DataType="System.Decimal" HeaderStyle-Width="85px" ItemStyle-VerticalAlign="Middle" Aggregate="Sum"
                                        FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"
                                        DataFormatString="{0:#####0.00}" />
                                    <telerik:GridBoundColumn DataField="IGSTAmount" UniqueName="IGSTAmount" HeaderText="IGST Amount"
                                        DataType="System.Decimal" HeaderStyle-Width="85px" ItemStyle-VerticalAlign="Middle" Aggregate="Sum"
                                        FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px" DataFormatString="{0:#####0.00}"
                                        FooterStyle-VerticalAlign="Top" />

                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="StockTaxAmount" UniqueName="StockTaxAmount" HeaderText="Stock Tax Amount"
                                        Visible="true" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" ReadOnly="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>

                    </asp:Panel>
                </div>
            </div>
            <br />
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader5" runat="server" Text="TCD Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlTCDInformation" runat="server">
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1"></td>
                                <td class="TD2"></td>
                                <td class="TD3"></td>
                                <td class="TD4"></td>
                                <td class="TD5"></td>
                                <td class="TD6"></td>
                                <td class="TD7"></td>
                                <td class="TD8"></td>
                            </tr>
                            <tr>
                                <td colspan="4" valign="top">
                                    <telerik:RadGrid ID="grdInvoiceTCD" TabIndex="26" runat="server" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                                        AllowMultiRowEdit="true" Height="200px" OnNeedDataSource="grdInvoiceTCD_NeedDataSource"
                                        OnPreRender="grdInvoiceTCD_PreRender" OnItemDataBound="grdInvoiceTCD_ItemDataBound"
                                        OnItemCreated="grdInvoiceTCD_ItemCreated" ShowFooter="true" OnCustomAggregate="grdInvoiceTCD_CustomAggregate">
                                        <MasterTableView Width="100%">
                                            <Columns>
                                                <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" HeaderText="GroupTCDID"
                                                    ReadOnly="true" HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID" HeaderText="TCDID"
                                                    ReadOnly="true" HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode@" ReadOnly="true"
                                                    DataType="System.String" HeaderText="TCD Code" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD" DataType="System.String"
                                                    ReadOnly="true" HeaderText="TCD" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="TCD1" UniqueName="TCD1" DataType="System.String"
                                                    ReadOnly="true" HeaderText="TCD(Org. Lang.)" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="TCDType" HeaderText="TCD Type" DataType="System.String"
                                                    HeaderStyle-Font-Italic="true" ReadOnly="true" HeaderStyle-Width="55px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" UniqueName="TCDType">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridCheckBoxColumn DataField="HasEffectOnNetRate" HeaderText="Has Effect On Net Rate"
                                                    DataType="System.Boolean" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center"
                                                    Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />
                                                <telerik:GridBoundColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%" DataFormatString="{0:#####0.00}"
                                                    DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-VerticalAlign="Bottom" />
                                                <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                                    Aggregate="Custom" FooterText="Total: " DataType="System.Decimal" HeaderStyle-Width="75px"
                                                    ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" FooterStyle-VerticalAlign="Top"
                                                    FooterStyle-HorizontalAlign="Right" DataFormatString="{0:#####0.00}" />
                                                <telerik:GridNumericColumn DataField="SupplierID" UniqueName="SupplierID" HeaderText="SupplierID"
                                                    HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridBoundColumn DataField="SupplierCode" UniqueName="SupplierCode" DataType="System.String"
                                                    HeaderText="Supplier Code" HeaderStyle-Width="150px" Visible="false" />
                                                <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier" DataType="System.String"
                                                    HeaderText="Supplier" HeaderStyle-Width="250px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                                    HeaderText="GeneralLedgerAccountID" HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" Visible="false" UniqueName="GeneralLedgerAccountCode"
                                                    DataType="System.String" HeaderText="Account Code" HeaderStyle-Width="150px" />
                                                <telerik:GridBoundColumn DataField="GeneralLedgerAccount" Visible="false" UniqueName="GeneralLedgerAccount"
                                                    DataType="System.String" HeaderText="Account" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridNumericColumn DataField="CommonGroupTCDDetailID" UniqueName="CommonGroupTCDDetailID"
                                                    HeaderText="CommonGroupTCDDetailID" HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                                    HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                                    HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                                    HeaderText="ModuleReferenceID" HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Fixed" HeaderText="Fixed" DataType="System.Boolean"
                                                    ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                                    Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="Fixed" />
                                                <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="TCDTypeID"
                                                    HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="TCDBasisID" UniqueName="TCDBasisID" HeaderText="TCDBasisID"
                                                    HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="TCDLevelID" UniqueName="TCDLevelID" HeaderText="TCDLevelID"
                                                    HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="SerialNo"
                                                    HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" Visible="true" DataType="System.String"
                                                    HeaderText="Remark" HeaderStyle-Width="250px" />
                                                <telerik:GridNumericColumn DataField="TCDAppliedOnID" UniqueName="TCDAppliedOnID"
                                                    HeaderText="TCDAppliedOnID" HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="TCDAccountRuleID" UniqueName="TCDAccountRuleID"
                                                    HeaderText="TCDAccountRuleID" HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                                    HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridNumericColumn DataField="RoundTypeID" UniqueName="RoundTypeID" HeaderText="RoundTypeID"
                                                    HeaderStyle-Width="100px" Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="SupplierIsMandatory" HeaderText="SupplierIsMandatory"
                                                    DataType="System.Boolean" ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                                    Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="SupplierIsMandatory" />
                                                <telerik:GridCheckBoxColumn DataField="ExcludefromReport" UniqueName="ExcludefromReport"
                                                    DataType="System.Boolean" HeaderText="Ex. From Report" ReadOnly="true" HeaderStyle-Width="80px">
                                                </telerik:GridCheckBoxColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </td>
                                <td colspan="4" valign="top">
                                    <asp:Panel ID="pnlTCDAmount" runat="server">
                                        <table class="PanelTable" border="0">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblGrossAmount" runat="server" Text="Gross Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox ID="txtGrossAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox ID="txtDiscountAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTCDAmount" runat="server" Text="Tax and charges Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox ID="txtTCDAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSuspenseAmount" runat="server" Text="Suspense Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox ID="txtSuspenseAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblAdjustmentAmount" runat="server" Text="Adjustment Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadNumericTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="Logistic_Text_Mid_AllowNegativeValues"
                                                        EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                                                    </telerik:RadNumericTextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblGST" runat="server" Text="GST Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox TabIndex="-1" ID="txtGSTAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled" ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblNetAmount" runat="server" Text="Net Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox ID="txtNetAmount" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblStockTaxAmt" runat="server" Text="Stock Tax Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox TabIndex="30" ID="txtStockTaxAmt" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        EnabledStyle-HorizontalAlign="Right" MinValue="0" MaxValue="1" ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td>
                                                    <asp:Button ID="btnCalculateTCD" runat="server" Text="Calculate TCD" CssClass="btn_LightBlue"
                                                        ValidationGroup="GetValidation" Enabled="false" CommandName="btnCalculateTCD"
                                                        TabIndex="24" OnClick="btnCalculateTCD_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblNetAmountIncludingOH" runat="server" Text="Net Amount (including OH in local currency)"
                                                        Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox ID="txtNetAmountIncludingOH" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        TabIndex="-1" EnabledStyle-HorizontalAlign="Right" Visible="false">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTotalItemTCDAmount" runat="server" Visible="false" Text="Total Item TCD Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                                        TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTotalItemDiscountAmount" runat="server" Visible="false" Text="Total Item Discount Amount"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadTextBox ID="txtTotalItemDiscountAmount" Visible="false" runat="server"
                                                        SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                        ReadOnly="true">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label6" runat="server" Text="External TCD Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <br />
                <div class="Control_Holder">
                    <asp:Panel ID="pnlTCDDetails" runat="server" Visible="true">
                        <br />
                        <telerik:RadGrid ID="grdGoodsReceipt_TCD" TabIndex="25" runat="server" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                            Height="200px" AllowMultiRowEdit="true" OnNeedDataSource="grdGoodsReceipt_TCD_NeedDataSource"
                            OnItemDataBound="grdGoodsReceipt_TCD_ItemDataBound" OnItemCreated="grdGoodsReceipt_TCD_ItemCreated"
                            ShowFooter="true" OnCustomAggregate="grdGoodsReceipt_TCD_CustomAggregate"
                            OnItemCommand="grdGoodsReceipt_TCD_ItemCommand" OnPreRender="grdGoodsReceipt_TCD_PreRender">
                            <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" Width="100%">
                                <CommandItemTemplate>
                                    <table id="tblCommandItem" runat="server">
                                        <tr>
                                            <td>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    onkeydown="AddNewRow(grdGoodsReceipt_TCD)">
                                                </asp:LinkButton>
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
                                    <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID" HeaderText="TCDID"
                                        HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode" Visible="false"
                                        DataType="System.String" HeaderText="TCD Code" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD" DataType="System.String"
                                        HeaderText="TCD" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TCDType" HeaderText="TCD Type" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" UniqueName="TCDType">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridCheckBoxColumn DataField="HasEffectOnNetRate" HeaderText="Affecting Net Rate"
                                        DataType="System.Boolean" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center"
                                        Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />
                                    <telerik:GridNumericColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%"
                                        DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Bottom">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                        Aggregate="Custom" FooterText="Total:" DataType="System.Decimal" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Bottom" FooterStyle-VerticalAlign="Top" FooterStyle-HorizontalAlign="Right">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                        HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                        HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                        HeaderText="ModuleReferenceID" HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="TCDTypeID"
                                        HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="TCDBasisID" UniqueName="TCDBasisID" HeaderText="TCDBasisID"
                                        HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="TCDLevelID" UniqueName="TCDLevelID" HeaderText="TCDLevelID"
                                        HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridTemplateColumn DataField="FileNames" UniqueName="FileNames" HeaderText="File"
                                        DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%; vertical-align: text-top;">
                                                <tr>
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblAttachedFile" runat="server" Text="Attached File"></asp:Label>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lblAttachNew" runat="server" Text="Attach New File"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <EditItemTemplate>
                                            <table border="1" style="width: 100%; vertical-align: text-top;">
                                                <tr>
                                                    <td style="text-align: left;">
                                                        <asp:LinkButton ID="btnViewFile" runat="server" Text=' <%# Eval("FileName") %>' ForeColor="Blue"
                                                            OnClick="btnViewFile_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="btnUploadFile" runat="server" Text="Attach" ForeColor="Blue"
                                                            OnClick="lnkbtnFile_Click"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" DataType="System.String"
                                        HeaderText="Remark" HeaderStyle-Width="150px" />
                                    <telerik:GridNumericColumn DataField="TCDAppliedOnID" UniqueName="TCDAppliedOnID"
                                        HeaderText="TCDAppliedOnID" HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="TCDAccountRuleID" UniqueName="TCDAccountRuleID"
                                        HeaderText="TCDAccountRuleID" HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="RoundTypeID" UniqueName="RoundTypeID" HeaderText="RoundTypeID"
                                        HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridNumericColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                        HeaderStyle-Width="100px" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Fixed" HeaderText="Fixed" DataType="System.Boolean"
                                        ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                        Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="Fixed" />
                                    <telerik:GridCheckBoxColumn DataField="SlabBased" HeaderText="SlabBased" DataType="System.Boolean"
                                        ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                        Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="SlabBased" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                        DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="FilePath" UniqueName="FilePath" HeaderText="FilePath"
                                        DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                                    <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName" HeaderText="FileName"
                                        DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <table class="PanelTable_1" border="0">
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
                                    <asp:Label ID="lblCTotalTCdAmount" runat="server" Text="Total Tax and Charges Amount :"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblTotalTaxAndChragesAmount" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblCDiscountAmount" runat="server" Text="Total Discount Amount :"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblExtTCDDiscountAmount" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblCTCDAmount" runat="server" Text="Total TCD Amount :"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblExtTCDAmount" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <br />
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <asp:Panel ID="pnlremark" runat="server">
                        <table class="PanelTable_1" border="0">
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
                                    <asp:Label ID="lblRemark" runat="server" Text="Remarks"></asp:Label>
                                </td>
                                <td colspan="7">
                                    <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Logistic_Text_Remark_SingleLine"
                                        AutoCompleteType="Disabled" TabIndex="26" Width="99%">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <br />
            <div class="Control_Holder_Head" style="display: none">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label3" runat="server" Text="Other TCD Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlAdditionalInformation" runat="server">
                        <table class="PanelTable">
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
                            <tr style="display: none">
                                <td>
                                    <asp:Label ID="lblOtherGroupTCD" runat="server" Text="Other Group TCD"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOtherGroupTCDCode" runat="server"
                                        TabIndex="19" SkinID="Logistic_Text_Mid" AutoPostBack="true" OnTextChanged="txtOtherGroupTCDCode_TextChanged">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton TabIndex="-1" ID="imgbtnOtherGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnOtherGroupTCD_click" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOtherGroupTCDDescription"
                                        runat="server" SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfOtherGroupTCDID" runat="server" />
                                    <asp:HiddenField ID="hdfOtherGroupTCDAmount" runat="server" />
                                </td>
                                <td valign="middle" align="center">
                                    <asp:LinkButton ID="lnkbtnOtherTCD" Enabled="false" TabIndex="-1" runat="server"
                                        Text="Set Other Group TCD" CssClass="Operation_Button"></asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <div class="Control_Holder_Head" style="display: none;">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label4" runat="server" Text="Reversal Information" SkinID="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlReverseInformation" runat="server">
                        <table class="PanelTable">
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
                                    <asp:Label ID="lblReversalNumber" runat="server" Text="Reversal number"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtReversalNumber" runat="server" SkinID="Logistic_Text_Mid"
                                        AutoCompleteType="Disabled" TabIndex="21">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnReversalNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnReversalNumber_Click" TabIndex="-1" />
                                </td>
                                <td>
                                    <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                                </td>
                                <td class="calendar">
                                    <asp:TextBox ID="txtReversalDate" runat="server" ValidationGroup="SavingValidation"
                                        AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                                        TabIndex="22" />
                                    <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                        OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                                    <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                        PopupControlID="calReversalDate" BehaviorID="ReversalDate" />
                                </td>
                                <td>
                                    <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                                </td>
                                <td colspan="3">
                                    <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="Logistic_Text_Remark_SingleLine"
                                        AutoCompleteType="Disabled" Width="85.5%" TabIndex="23">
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
                        <asp:Label ID="Label5" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlDocumentManagement" runat="server">
                        <table class="PanelTable_1">
                            <tr>
                                <td style="width: 25%">
                                    <asp:LinkButton ID="lnkbtnUploadDocuments" runat="server" Text="Upload Documents"
                                        CssClass="Operation_Button" TabIndex="27"></asp:LinkButton>
                                </td>
                                <td style="width: 25%; display: none">
                                    <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                        TabIndex="-1" CssClass="Operation_Button"></asp:LinkButton>
                                </td>
                                <td style="width: 25%">
                                    <asp:LinkButton ID="lnkbtnCostCenterDetail" runat="server" Text="Define Cost Center"
                                        TabIndex="28" CssClass="Operation_Button" OnClick="lnkbtnCostCenter_Click"></asp:LinkButton>
                                </td>
                                <td style="width: 25%"></td>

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
                                TabIndex="41" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadTextBox ID="txtRecord" AutoPostBack="true" OnTextChanged="txtRecord_TextChanged"
                                runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount" DataType="System.Int32"
                                TabIndex="42">
                            </telerik:RadTextBox>
                            <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                                CssClass="Operation_Button" CommandName="Next" TabIndex="43"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" TabIndex="44"
                                Text="Go" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnupdateLOTNumber" runat="server" Text="Update Lot Number" ToolTip="Click To update Lot Numer"
                                OnClick="btnUpdatelotnumbertooltip_Click" TabIndex="25" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnInspectionReport" runat="server" Text="Print Inspection Report" ToolTip="Click To View Inspection Report"
                                OnClick="btnInspectionReport_Click" TabIndex="25" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnShowBarcodeDetail" runat="server" Text="Show Barcode Detail" ToolTip="Click To View Barcode Detail"
                                OnClick="btnShowBarcodeDetail_Click" TabIndex="24" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnAccountEffect" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                                OnClick="btnAccountEffect_Click" TabIndex="24" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                            <asp:Button ID="btnUpdateRate" runat="server" Text="Update"
                                OnClick="btnUpdateRate_Click" TabIndex="29" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />

                            <asp:Button ID="btnAssociatedInfo" runat="server" Text="View/Edit Assets Information"
                                OnClick="btnAssociatedInfo_click" TabIndex="30" CssClass="Operation_Button" Visible="false"
                                CommandName="Print" />
                            <asp:Button ID="lnkbtnPrintBarcode" runat="server" Text="Print Barcode" OnClick="lnkbtnPrintBarcode_click"
                                TabIndex="31" CssClass="Operation_Button" Enabled="false" />
                            <asp:Button ID="lnkbtnPrintNewBarcode" runat="server" Text="Print New Barcode" OnClick="lnkbtnPrintNewBarcode_Click"
                                TabIndex="31" CssClass="Operation_Button" Enabled="false" />
                            <asp:Button ID="lnkbtnPrintBarcodeSerialNo" runat="server" Text="Print Barcode Serial No" OnClick="lnkbtnPrintBarcodeSerialNo_Click"
                                TabIndex="31" CssClass="Operation_Button" Enabled="false" />
                            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                                Width="45px" TabIndex="32" OnClick="btnPrint_Click" CommandName="Print" />
                            <asp:Button ID="btnSave" runat="server" Text="Save" Visible="true" CssClass="Operation_Button"
                                Width="45px" TabIndex="33" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                                CommandName="Save" />
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                                TabIndex="34" Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                TabIndex="35" Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                                TabIndex="36" Width="45px" OnClick="btnDelete_Click" Visible="true" CommandName="Delete" />
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                                TabIndex="37" Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                            <%-- <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                                TabIndex="38" OnClick="btnSaveAndAuthorize_Click" ValidationGroup="SavingValidation"
                                Width="87px" CommandName="SaveAndAuthorize" />--%>
                            <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                                TabIndex="39" Width="60px" CommandName="Language" OnClick="btnLanguage_Click" />
                            <asp:Button ID="btnUpdateExtTCD" runat="server" Text="Update Ext TCD" CssClass="Operation_Button"
                                TabIndex="40" OnClick="btnUpdateExtTCD_Click" Width="87px" ValidationGroup="SavingValidation"
                                CommandName="UpdateExtTCD" OnClientClick="if ( ! Confirmation(btnUpdateExtTCD)) return false;" />
                            <asp:HiddenField ID="dtpOperationalDate" runat="server" />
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
                                <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage" CssClass="lblMessage"></asp:Label>
                                <asp:ValidationSummary ID="vSummary" runat="server" SkinID="MetaCube_vSummary" ValidationGroup="SavingValidation" />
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
        </asp:Panel>
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:HiddenField ID="hdfFixedColumnText2" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
        <asp:SqlDataSource ID="dsItemNature" runat="server" OnInit="dsItemNature_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStockType" runat="server" OnInit="dsStockType_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init"></asp:SqlDataSource>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingtype" runat="server" ControlToValidate="cmbNumberingSystem"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvGoodsReceiptNumber" runat="server" ControlToValidate="txtGoodsReceiptNumber"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvGoodsReceiptDate" runat="server" ControlToValidate="dtpReceiptDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%-- <asp:RequiredFieldValidator ID="rqfvStatusID" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefDocType" runat="server" ControlToValidate="cmbReferenceDocType"
                Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefDocNo" runat="server" ControlToValidate="txtRefDocNo"
                Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSupplierinvno" runat="server" ControlToValidate="txtSupplierinvno"
                Display="None" ErrorMessage="Please Provide Supplier Invoice No." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--  <asp:RequiredFieldValidator ID="rqfvReversalDate" runat="server" ControlToValidate="txtReversalDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>

            <asp:RequiredFieldValidator ID="rqfvSupplierDocumentDate" runat="server" ControlToValidate="dtpSupplierDocumentDate"
                Display="None" ErrorMessage="Please select Supplier Invoice Date." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
        <%-- Assets--%>
        <telerik:RadToolTip ID="tltpAssetDetails" Position="TopCenter" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="500px"
            BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto">
            <table>
                <tr>
                    <td align="center">
                        <div style="border: 2px solid #a1a1a1; padding: 10px 40px; width: 300px; background-color: Olive; font-weight: bold; border-radius: 25px;">
                            Assets Warranty Information
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdAssetDetails" runat="server" AutoGenerateColumns="false"
                            TabIndex="-1" AllowMultiRowEdit="true" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                            OnPreRender="grdAssetDetails_PreRender" OnItemDataBound="grdAssetDetails_ItemDataBound"
                            OnNeedDataSource="grdAssetDetails_NeedDataSource" MasterTableView-NoMasterRecordsText="No data found">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView ShowHeader="true" CommandItemDisplay="None" GroupsDefaultExpanded="false"
                                GroupLoadMode="Client">
                                <%--  <GroupByExpressions>
                                <telerik:GridGroupByExpression>
                                    <SelectFields>
                                        <telerik:GridGroupByField FieldName="Item" HeaderText="Item" HeaderValueSeparator=" : "
                                            FormatString="<strong>{0}</strong>" />
                                    </SelectFields>
                                    <GroupByFields>
                                        <telerik:GridGroupByField FieldName="Item" SortOrder="Ascending" />
                                    </GroupByFields>
                                </telerik:GridGroupByExpression>
                            </GroupByExpressions>--%>
                                <%-- <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                    Text="Export to Excel" />
                            </CommandItemTemplate>--%>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" HeaderStyle-Width="50px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true" HeaderStyle-Font-Italic="true" Visible="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" HeaderStyle-Width="250px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true" HeaderStyle-Font-Italic="true" Visible="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="BarcodeNo" UniqueName="BarcodeNo" HeaderText="Barcode No."
                                        HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Serial No."
                                        HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" HeaderStyle-Font-Italic="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDateTimeColumn DataField="PurchaseDate" UniqueName="PurchaseDate" HeaderText="Purchase Date"
                                        DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="false">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridNumericColumn DataField="WarantyInDays" UniqueName="WarantyInDays" HeaderText="Warranty (In Days)"
                                        DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Bottom">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridBoundColumn DataField="remark" UniqueName="remark" HeaderText="remark"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" HeaderStyle-Font-Italic="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                        Visible="false" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <%-- OnClick="btnAutoGenertaeSerialNo_Click"--%>
                    <%--  OnClientClick="Confirm()" OnClick ="OnConfirm"--%> <%-- For Conformation Alert--%>
                    <td align="center">
                        <asp:Button ID="btnAutoGenerateNumber" runat="server" Text="Auto Generate Number" CssClass="button-success pure-button"
                            OnClick="btnAutoGenertaeSerialNo_Click" />
                        &nbsp;&nbsp;&nbsp;
                         <asp:Button ID="btnUpdate" runat="server" Text="Save" OnClick="btnUpdate_Click" CssClass="button-success pure-button" />
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>

        <%-- Lot No--%>

        <telerik:RadToolTip ID="tltpLotNumberDetails" Position="TopCenter" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="600px"
            BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto">
            <div class="Control_Holder">
                <asp:Panel ID="pnlAccountDefination" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <div style="border: 2px solid #a1a1a1; padding: 3px 40px; width: 300px; background-color: Olive; font-weight: bold; border-radius: 25px; margin-left: 265px; text-align: center">
                                    LOT Number Information
                                </div>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:Table runat="server">
                        <asp:TableRow>
                            <asp:TableCell VerticalAlign="Middle">
                                <asp:Label ID="lbllotNumberUpdateType" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                    Text="Lot No. Update Type" Visible="true"></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle">
                                <asp:Label ID="lblColon6f" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                    Visible="true"></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle">
                                <telerik:RadComboBox ID="cmbLotNumberUpdateType" runat="server" SkinID="Logistic_Combo" TabIndex="1" ZIndex="50001" Style="color: Black; font-family: Tahoma; font-size: 11px; width: 200px;"
                                    AccessibilityMode="true" AutoPostBack="true" Visible="true" OnSelectedIndexChanged="cmbLotNumberUpdateType_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="1" Text="File Upload" />
                                        <telerik:RadComboBoxItem Value="2" Text="Manual" />
                                    </Items>
                                </telerik:RadComboBox>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                    <br />
                    <div id="divfileupload" runat="server">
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

                                <h3 class="trigger">
                                    <a>
                                        <asp:Label ID="Label12" runat="server" Text="UPDATE LOT NUMBER UPLOAD INFORMATION " SkinID="SectionHeaderLabel"
                                            CssClass="SectionHeaderLabel"></asp:Label>
                                    </a>
                                </h3>

                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:LinkButton ID="btnExport" runat="server" Text="Download Lot Number File" TabIndex="15" Font-Bold="true"
                                        OnClick="btnExports_Click">
                                    </asp:LinkButton>

                                </td>
                                <%--  <td colspan="2" runat="server">

                                  
                                <asp:FileUpload   id="fuBtnUpload" runat="server"/>

                              </td>
                                <td colspan="2">
                                   <asp:Button ID="btnAttached" runat="server" Text="Attach And Save" CssClass="btn_LightBlue" OnClick="btnAttached_Click"  />
                                  
                              </td>--%>

                                <asp:UpdatePanel runat="server" UpdateMode="Conditional">

                                    <Triggers>

                                        <asp:PostBackTrigger ControlID="btnAttached" />

                                    </Triggers>

                                    <ContentTemplate>
                                        <td colspan="2" runat="server">
                                            <asp:FileUpload ID="fuBtnUpload" runat="server" />
                                        </td>
                                        <td colspan="2">
                                            <asp:Button ID="btnAttached" runat="server" Text="Attach And Save" CssClass="btn_LightBlue" OnClick="btnAttached_Click" />
                                        </td>
                                    </ContentTemplate>

                                </asp:UpdatePanel>

                                <td colspan="2">

                                    <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click"
                                        Font-Bold="true">
                                    </asp:LinkButton>
                                </td>
                                <%-- <td colspan="2">

                                <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click" 
                                    Font-Bold="true" >
                                </asp:LinkButton>
                            </td>--%>
                                <%-- <td colspan="2">

                                    <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail"
                                        Font-Bold="true">
                                    </asp:LinkButton>
                                </td>--%>
                            </tr>




                        </table>
                    </div>









                    <div id="divmanualupload" runat="server">
                        <%-- Lot No update From Grid start---%>
                        <table class="PanelTable" id="tblLotNumberManualHead">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="Label14" runat="server" Text="UPDATE LOT NUMBER FROM GRID INFORMATION" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                        </table>
                        <table class="PanelTable" border="0" id="tblLotNumberManualMain">
                            <tr>
                                <td class="TD1"></td>
                                <td class="TD1"></td>
                                <td class="TD1"></td>
                                <td class="TD1"></td>
                                <td class="TD1"></td>
                                <td class="TD1"></td>
                                <td class="TD1"></td>
                                <td class="TD1"></td>
                                 <td class="TD1"></td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkSetLotNumber" runat="server" Text="Set Same Lot No. & Lot No.Expiry Date For All Barcode(s)" TabIndex="1"
                                        AutoPostBack="true" OnCheckedChanged="chkSetLotNumber_CheckedChanged" />
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Logistic_Text" ID="txtLotNumber" runat="server" ReadOnly="true" placeholder="Lot Number"
                                        TabIndex="2">
                                    </telerik:RadTextBox></td>

                                <td>
                                    <telerik:RadNumericTextBox SkinID="Logistic_Text" ID="txtSequence" runat="server" ReadOnly="true" placeholder="Sequence Number"
                                        TabIndex="3">
                                    </telerik:RadNumericTextBox></td>

                                <td>
                                    <asp:Label ID="lblExpDate" runat="server" Text="Lot No. Expiry Date"></asp:Label>
                                </td>
                                <td>

                                    <telerik:RadDatePicker ID="dtpSelectAll" runat="server" SkinID="Logistic_DTP" Enabled="false" ToolTip="Lot No. Expiry Date" DateInput-EmptyMessage="DD/MM/YYYY" ZIndex="9999">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Label ID="lblMfgDate" runat="server" Text="Manufacturing Date"></asp:Label>
                                </td>
                                <td>

                                    <telerik:RadDatePicker ID="dtpMfgDate" runat="server" SkinID="Logistic_DTP" Enabled="false" ToolTip="Manufacturing Date" DateInput-EmptyMessage="DD/MM/YYYY" ZIndex="9999">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>

                                    <asp:Button ID="btnok" runat="server" Text="Set All" OnClick="btnok_Click" CssClass="button-success pure-button" TabIndex="4" />
                                </td>
                            </tr>


                        </table>
                        <table class="PanelTable" id="tblLotNumberManualSave">
                            <tr>
                                <td>
                                    <telerik:RadGrid ID="grdUpdatelotnumber" runat="server" AutoGenerateColumns="false"
                                        TabIndex="-1" AllowMultiRowEdit="true" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                                        OnPreRender="grdUpdatelotnumber_PreRender" OnItemDataBound="grdUpdatelotnumber_ItemDataBound"
                                        OnNeedDataSource="grdUpdatelotnumber_NeedDataSource" MasterTableView-NoMasterRecordsText="No data found">
                                        <ExportSettings>
                                            <Excel Format="Html" FileExtension=".xls" />
                                            <Pdf PageTitle="Report" Title="Report" />
                                        </ExportSettings>
                                        <MasterTableView ShowHeader="true" CommandItemDisplay="None" GroupsDefaultExpanded="false"
                                            GroupLoadMode="Client">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" HeaderStyle-Width="50px"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                    ReadOnly="true" HeaderStyle-Font-Italic="true" Visible="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" HeaderStyle-Width="100px"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                    ReadOnly="true" HeaderStyle-Font-Italic="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="BarcodeNo" UniqueName="BarcodeNo" HeaderText="Barcode No."
                                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                                </telerik:GridBoundColumn>

                                                <telerik:GridNumericColumn DataField="SequenceNumber" UniqueName="SequenceNumber" Visible="true"
                                                    HeaderText="Sequence Number" HeaderStyle-Width="50px" NumericType="Number" DataType="System.Int32" />

                                                <telerik:GridBoundColumn DataField="LotNo" UniqueName="LotNo" HeaderText="Lot No."
                                                    HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String" HeaderStyle-Font-Italic="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridDateTimeColumn DataField="LotNoExpiryDate" UniqueName="LotNoExpiryDate"
                                                    HeaderText="Lot No. Expiry Date" HeaderStyle-Width="115px" DataType="System.DateTime"
                                                    DataFormatString="{0:dd-MM-yyyy}" ItemStyle-CssClass="ShowCleander" />
                                                <telerik:GridDateTimeColumn DataField="ManufacturingDate" UniqueName="ManufacturingDate"
                                                    HeaderText="Manufacturing Date" HeaderStyle-Width="115px" DataType="System.DateTime"
                                                    DataFormatString="{0:dd-MM-yyyy}" ItemStyle-CssClass="ShowCleander" />

                                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                    ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="100px"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridNumericColumn DataField="BarcodeDetailID" UniqueName="BarcodeDetailID"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="BarcodeID" UniqueName="BarcodeID"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                            </Columns>
                                        </MasterTableView>
                                        <ClientSettings AllowKeyboardNavigation="true">
                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                UseStaticHeaders="true" />
                                            <KeyboardNavigationSettings FocusKey="G" />
                                        </ClientSettings>
                                        <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                                    </telerik:RadGrid>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <asp:Button ID="btnUpdatelotNumberdetail" runat="server" Text="Save" OnClick="btnUpdatelotNumberdetail_Click" CssClass="button-success pure-button" />
                                </td>
                            </tr>
                        </table>
                        <%--Lot No update From Grid end---%>
                    </div>

                </asp:Panel>
            </div>
        </telerik:RadToolTip>

        <%-- Lot No---%>


        <telerik:RadToolTip ID="tltpImportErrorDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="700px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblHeader" runat="server" SkinID="lblMessage" Text="File upload error details"></asp:Label>
                        <asp:Label ID="lblCount" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnExportToExcelError" runat="server" OnClick="btnExportToExcelError_Click" Text="Export To Excel" CssClass="btn_Red" TabIndex="17" />

                        <telerik:RadGrid ID="grdUploadErrorDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="25px" OnItemCommand="grdUploadErrorDetails_ItemCommand">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcelError" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>


        <telerik:RadToolTip ID="tltpAccountEffect" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="380px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label8" runat="server" Text="Account Transaction Effect:" Style="font-weight: bold; color: #9A9681; text-decoration: underline; padding-left: 34em"></asp:Label>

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
                        <telerik:RadGrid ID="grdAccountEffect" runat="server" AutoGenerateColumns="false" SkinID="Logistic_Grid_Without_Height"
                            TabIndex="-1" AllowMultiRowEdit="true" OnItemCreated="grdAccountEffect_ItemCreated">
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
                        <asp:Label ID="Label9" runat="server" Text="Total Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdTotalDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label10" runat="server" Text="Total Credit Amount :" Style="font-weight: bold;"></asp:Label>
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


        <telerik:RadToolTip ID="tltpAccountEffect1" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1250px" Height="600px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label11" runat="server" Text="Barcode Detail:" Style="font-weight: bold; color: #b3b097; text-decoration: underline; padding-left: 50em"></asp:Label>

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

                        <telerik:RadGrid ID="grdFinanceReport" runat="server" HeaderStyle-Width="150px" OnPreRender="grdFinanceReport_PreRender"
                            AllowMultiRowEdit="true" Height="600px" AutoGenerateColumns="false" Width="800px"
                            OnNeedDataSource="grdFinanceReport_NeedDataSource" TabIndex="-1" GridLines="Both"
                            SkinID="Logistic_Grid_Without_Height_AutoResizeFalse" AllowFilteringByColumn="false" OnItemCreated="grdFinanceReport_ItemCreated"
                            ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-FileName="FinanceReports" ExportSettings-IgnorePaging="true">
                            <ExportSettings>
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <GroupingSettings CaseSensitive="false"></GroupingSettings>
                            <MasterTableView TableLayout="Fixed" CommandItemDisplay="None" Width="100%" GroupLoadMode="Client" ShowGroupFooter="true" HierarchyDefaultExpanded="false" GroupsDefaultExpanded="false">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                        runat="server" />
                                </CommandItemTemplate>
                                <GroupByExpressions>
                                    <telerik:GridGroupByExpression>
                                        <SelectFields>
                                            <telerik:GridGroupByField FieldName="Code" HeaderText="Code" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                        </SelectFields>
                                        <GroupByFields>
                                            <telerik:GridGroupByField FieldName="Code" />
                                        </GroupByFields>
                                    </telerik:GridGroupByExpression>
                                </GroupByExpressions>
                                <Columns>
                                    <telerik:GridBoundColumn UniqueName="Code" DataField="Code" HeaderStyle-Width="80px" HeaderText="Code"
                                        HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                        DataType="System.String"
                                        ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" HeaderStyle-Width="150px"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridDateTimeColumn DataField="BarcodeNo" UniqueName="BarcodeNo" HeaderText="Barcode No."
                                        Visible="true" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-VerticalAlign="Top" DataType="System.String" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="ConsumableUnits" UniqueName="ConsumableUnits" HeaderText="Consumable Units"
                                        HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:#####0}"
                                        DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="ConsumedUnits" UniqueName="ConsumedUnits" HeaderText="Consumed Units" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="60px" DataFormatString="{0:#####0}" ReadOnly="true" DataType="System.Int32" FooterStyle-HorizontalAlign="Center" />
                                    <telerik:GridBoundColumn DataField="AvailableUnits" UniqueName="AvailableUnits" HeaderText="Available Units" ItemStyle-HorizontalAlign="Center"
                                        DataType="System.Int32" HeaderStyle-Width="60px" DataFormatString="{0:#####0}" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Source" UniqueName="Source" HeaderText="Source" HeaderStyle-VerticalAlign="Top"
                                        FooterStyle-HorizontalAlign="Right"
                                        HeaderStyle-Width="120px" ReadOnly="true" ItemStyle-HorizontalAlign="Center" />


                                    <telerik:GridBoundColumn DataField="Shelves" UniqueName="Shelves" HeaderText="Shelves" HeaderStyle-VerticalAlign="Top"
                                        FooterStyle-HorizontalAlign="Right"
                                        HeaderStyle-Width="120px" ReadOnly="true" ItemStyle-HorizontalAlign="Center" />
                                    <telerik:GridBoundColumn DataField="ShelvesConsumableUnits" UniqueName="ShelvesConsumableUnits" HeaderText="Shelves Consumable Units"
                                        HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:#####0}"
                                        DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="ShelvesConsumedUnits" UniqueName="ShelvesConsumedUnits" HeaderText="Shelves Consumed Units" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="60px" DataFormatString="{0:#####0}" ReadOnly="true" DataType="System.Int32" FooterStyle-HorizontalAlign="Center" />
                                    <telerik:GridBoundColumn DataField="ShelvesAvailableUnits" UniqueName="ShelvesAvailableUnits" HeaderText="Shelves Available Units" ItemStyle-HorizontalAlign="Center"
                                        DataType="System.Int32" HeaderStyle-Width="60px" DataFormatString="{0:#####0}" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="ShelvesSource" UniqueName="ShelvesSource" HeaderText="Shelves Source" HeaderStyle-VerticalAlign="Top"
                                        FooterStyle-HorizontalAlign="Right"
                                        HeaderStyle-Width="120px" ReadOnly="true" ItemStyle-HorizontalAlign="Center" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="true"></GroupingSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
    </form>
</body>
</html>
