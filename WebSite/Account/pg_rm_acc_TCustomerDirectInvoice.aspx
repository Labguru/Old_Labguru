<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rm_acc_TCustomerDirectInvoice.aspx.cs"
    Inherits="DentaSoft.Account.pg_rm_acc_TCustomerDirectInvoice" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <%--Sanjay--%>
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
            Number.prototype.round = function (decimals) {
                return Number((Math.round(this + "e" + decimals) + "e-" + decimals));
            }
            var varOperator1ClientID = ""; var varOperator2ClientID = ""; var varOperator3ClientID = ""; var varOperator4ClientID = "";
            //  debugger;
            var newInput1 = "";
            var newInput2 = "";
            var newInput3 = "";
            var newInput4 = "";
            function CalculationOFAmountDiscount() {
                //  debugger;
                args = CalculationOFAmountDiscount.arguments;
                var keycode = (window.event) ? event.keyCode : e.keyCode;
                if (CheckForNonNumericKey(keycode, event) == false) {
                    // debugger
                    var varResult = 0;
                    var varInput1 = document.getElementById(varOperator1ClientID);
                    var varInput2 = document.getElementById(varOperator2ClientID);
                    var varInput3 = document.getElementById(varOperator3ClientID);
                    var varInput4 = document.getElementById(varOperator4ClientID);
                    if (keycode == 9 && event.shiftKey == false) {
                        //  debugger;
                        if (varOperator1ClientID == args[0]) {
                            varInput1.focus();
                        }
                        else if (varOperator2ClientID == args[0]) {
                            varInput2.focus();
                        }
                        else if (varOperator3ClientID == args[0]) {
                            varInput3.focus();
                        }
                        else if (varInput4 != null) {
                            if (varOperator4ClientID == args[0])
                                varInput4.focus();
                        }
                    }

                    MultiplicationDiscount(varInput1, varInput2, varInput3, varInput4, args[0], args[1], args[2], args[3]);
                    if (args[2] == "ar-SA") {
                        ConvertEnglishToArabic(varInput1, a);
                        ConvertEnglishToArabic(varInput2, b);
                        ConvertEnglishToArabic(varInput3, c);
                        if (varInput4 != null) {
                            ConvertEnglishToArabic(varInput4, d);
                        }
                    }
                    else {
                        varInput1.value = a == 0 ? "" : a;
                        // varInput2.value = b == 0 ? "" : b;
                        varInput2.value = b;
                        varInput3.value = c == 0 ? 0 : c;
                        if (varInput4 != null) {
                            varInput4.value = d == 0 ? "" : d;
                        }

                    }
                }
            }

            var a;
            var b;
            var c;
            var d;
            function MultiplicationDiscount(varInput1, varInput2, varInput3, varInput4, args0, args1, args2, args3) {
                //debugger;
                if (args2 == "ar-SA") {
                    // debugger;
                    a = parse(FromArabicToEnglish(varInput1));
                    b = parse(FromArabicToEnglish(varInput2));
                    c = parse(FromArabicToEnglish(varInput3));
                    if (varInput4 != null) {
                        d = parse(FromArabicToEnglish(varInput4));
                    }
                }
                else {
                    //   debugger;
                    a = parse(varInput1.value);
                    b = parse(varInput2.value);
                    c = parse(varInput3.value);
                    if (varInput4 != null) {
                        d = parse(varInput4.value);
                    }
                    else {
                        d = 0;
                    }
                }

                a = a == "" ? 0 : a;
                b = b == "" ? 0 : b;
                c = c == "" ? 0 : c;
                d = d == "" ? 0 : d;
                debugger;


                var Rate; // to allow 0.01 in rate
                if (b.toString().split(".")[1] != undefined && b.toString().split(".")[1].length != "" && b.toString().split(".")[1].length > 2) {
                    Rate = Number(b);
                    b = Rate.round(2).toString();// rouding off to 2 decimals
                }

                //if ((b).toString().substring((b).toString().length - 1) != ".") {
                //    var Rate = Number(b);
                //    b = Rate.round(2).toString();// rouding off to 2 decimals
                //}


                if (varOperator1ClientID == args0 && b != 0) {
                    c = ((a * b - d).toFixed(parseInt(args1)));
                }
                else if (varOperator2ClientID == args0 && a != 0) {
                    c = ((a * b - d).toFixed(parseInt(args1)));
                }
                //else if (varOperator3ClientID == args0 && a != 0) {
                //    //d = 0;
                //    b = ((c + d / a).toFixed(parseInt(args1)));
                //    //if (d == 0) {
                //    //    b = ((c / a).toFixed(parseInt(args1)));
                //    //}
                //    //else {
                //    //    d = 0;
                //    //    b = ((c / a).toFixed(parseInt(args1)));
                //    //}

                //}
                else if (varOperator4ClientID == args0 && b != 0 || c != 0) {

                    c = ((a * b - d).toFixed(parseInt(args1)));

                }

                else if (a == 0 && b == 0 && d == 0) {
                    c = "0";
                }
            }

            var varUnitsClientID = ""; var varRateClientID = ""; var varDiscountClientID = "";
            var varAmountClientID = ""; var varIGSTRateClientID = ""; var varCGSTRateClientID = ""; var varSGSTRateClientID = "";
            var varIGSTAmountClientID = ""; var varCGSTAmountClientID = ""; var varSGSTAmountClientID = "";

            function CalculationOfGST() {
                debugger;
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



                if (args != undefined) {
                    if (varUnitsClientID == args[0]) {
                        varRate.focus();
                    }
                    else if (varRateClientID == args[0]) {
                        varDiscount.focus();
                    }
                }

                //if (varUnitsClientID == args[0]) {
                //    varRate.focus();
                //}
                //else if (varRateClientID == args[0]) {
                //    varDiscount.focus();
                //}



            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTCustomerDirectInvoice" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDirectInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInvoice_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="ImgBalanceAmount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpBalanceAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBalanceAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdBalanceAmount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpBalanceAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBalanceAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInvoice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpInvoiceDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDirectInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Bottom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Top" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Bottom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBulk" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBulk" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Bottom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Top" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInvoiceType_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInvoiceType_Bottom">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Bottom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBulk" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutStandingDueAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleOrderSource" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnInvoiceNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtInvoiceNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="cmbAddress">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfNumberingTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInvoiceNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSaleTypeGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfNumberingTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInvoiceNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSaleTypeGroup" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSaleOrganizationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSaleOrganization">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganizationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrganization" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrganizationID" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDistributionChannelCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDistributionChannel">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDistributionChannel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDistributionChannel" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSaleTypeGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostAsBenchMark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListAsBenchMark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDCode" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSaleTypeGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSaleTypeGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostAsBenchMark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListAsBenchMark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDDescription" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalesPerson" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonID" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfNumberingTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInvoiceNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInvoiceCategory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="rqfvSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSaleTypeGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Bottom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbInvoiceType_Top" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="grdCustomerDirectInvoice" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtInvoiceTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtInvoiceTypeCode" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfInvoiceTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtInvoiceTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnInvoiceTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnInvoiceTypeCode" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="txtInvoiceTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfInvoiceTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtInvoiceTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomerType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblAddressClass" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGridPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGridPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPaymentDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGridPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPaymentDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDDescription" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerBranchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfGridPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfPaymentDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerBranch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfGridPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerName">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerName">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCurrency">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGroupTCDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnGroupTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOtherGroupTCDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDID" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOtherGroupTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOtherGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDID" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPayTermCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCreditDays" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtDueDate" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPaymentDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPayterm">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCreditDays" UpdatePanelRenderMode="Inline" />

                        <%--<telerik:AjaxUpdatedControl ControlID="txtDueDate" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPaymentDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerDirectInvoice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDirectInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCalculateTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCalculate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtNetWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGeneratePenalty">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbRoundingOffTo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGSTAmount_SC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbPenaltyType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPenaltySalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPenaltySalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRecord" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCostCenterEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCostCenterEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRecord_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />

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
                <telerik:AjaxSetting AjaxControlID="cmbRefDocType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnLanguage_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDirectInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnLanguage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnLanguage_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDirectInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnLanguage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDirectInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDirectInvoiceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReceiptDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbSaleOrderSource">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                
                <telerik:AjaxSetting AjaxControlID="btnExport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnExport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="btnExportGST">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnExportGST" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER DIRECT INVOICE"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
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
                        <%--<telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true" DataType="System.Int32"
                        TabIndex="-1">
                    </telerik:RadNumericTextBox>--%>
                        <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="-1" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true">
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
                        <telerik:RadComboBox SkinID="Finance_Combo_Without_Width" EnableEmbeddedSkins="false"
                            ID="cmbInvoice" Visible="false" TabIndex="-1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbInvoice_SelectedIndexChanged">
                        </telerik:RadComboBox>
                        <telerik:RadComboBox ID="cmbInvoiceType_Top" runat="server" SkinID="Finance_Combo_Without_Width"
                            Visible="true" Width="15%" AutoPostBack="true" OnSelectedIndexChanged="cmbInvoice_Top_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Value="1" Text="Without Patient" Selected="true" />
                                <telerik:RadComboBoxItem Value="2" Text="With Patient" />
                                <telerik:RadComboBoxItem Value="3" Text="Export Invoice" />
                            </Items>
                        </telerik:RadComboBox>

                        <asp:Button ID="btnAccountEffect_Top" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                            OnClick="btnAccountEffect_Click" TabIndex="-1" CssClass="Operation_Button" Visible="false"
                            CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnPrint_Click" CommandName="Print"
                            TabIndex="-1" />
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
                            Width="45px" SkinID="Finance_Operation_Button" CommandName="Delete" OnClick="btnDelete_Click"
                            TabIndex="-1" />
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                            TabIndex="-1" />
                        <asp:Button ID="btnSaveAndAuthorize_Top" ValidationGroup="SavingValidation" runat="server"
                            Text="Save & Auth." CssClass="Operation_Button" Width="87px" SkinID="Finance_Operation_Button"
                            CommandName="SaveAndAuthorize" Visible="false" TabIndex="-1" />
                        <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" SkinID="Finance_Operation_Button" TabIndex="-1"
                            OnClick="btnLanguage_Click" />
                        <asp:HiddenField ID="dtpOperationalDate_Top" runat="server" />

                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomerDirectInvoiceInformation" runat="server">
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
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" TabIndex="1"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnit_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingSystem" runat="server" SkinID="Finance_Combo"
                                    HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged"
                                    TabIndex="2">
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
                                                    <%--  <telerik:RadDatePicker ID="dtpEffectiveFrom" SkinID="Finance_DTP" runat="server" Visible="true"
                                                SelectedDate='<%# Eval("EffectiveFrom" ,"dd-mm-yyyy")%>'>
                                            </telerik:RadDatePicker>--%>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                    <%--<telerik:RadDatePicker ID="dtpEffectiveTo" SkinID="Finance_DTP" runat="server" Visible="true"
                                                SelectedDate='<%# Eval("EffectiveTo","dd-mm-yyyy")%>'>
                                            </telerik:RadDatePicker>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtNumberingSystem" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfNumberingTypeID" runat="server" />
                                <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                                <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSaleOrganization" runat="server" Text="Sales org." SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSaleOrganizationCode" SkinID="Finance_Text_Mid" TabIndex="3"
                                    runat="server" AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtSaleOrganization_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSaleOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnSaleOrganization_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSaleOrganization" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSaleOrganizationID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblDistributionChannel" runat="server" Text="Dist. channel" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtDistributionChannelCode" OnTextChanged="txtDistributionChannel_TextChanged"
                                    AutoCompleteType="Disabled" runat="server" AutoPostBack="true" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnDistributionChannel_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDistributionChannel" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDistributionChannel" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblInvoiceNumber" runat="server" Text="Invoice no." SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtInvoiceNumber" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="5" AutoCompleteType="Disabled" MaxLength="16">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnInvoiceNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnInvoiceNumber_Click" TabIndex="-1" />
                            </td>
                            <td>
                                <asp:Label ID="lblInvoiceDate" runat="server" Text="Invoice date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                                <asp:TextBox ID="txtInvoiceDate" runat="server" ValidationGroup="SavingValidation"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                    TabIndex="6" />
                                <asp:Calendar ID="calInvoiceDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calInvoiceDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceInvoiceDate" runat="server" TargetControlID="txtInvoiceDate"
                                    PopupControlID="calInvoiceDate" BehaviorID="InvoiceDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpInvoiceDate" runat="server" SkinID="Finance_DTP" TabIndex="6" AutoPostBack="true" OnSelectedDateChanged="dtpInvoiceDate_SelectedDateChanged">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status :"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblStatusSet" runat="server"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo" Visible="false"
                                    TabIndex="7">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblInvoiceCategory" runat="server" Text="Invoice type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbInvoiceCategory" runat="server" SkinID="Finance_Combo"
                                    TabIndex="8" DropDownWidth="147px" OnSelectedIndexChanged="cmbInvoiceCategory_SelectedIndexChanged"
                                    AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="9">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                    TabIndex="10" />
                                <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                    PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_DTP" TabIndex="10">
                                </telerik:RadDatePicker>
                            </td>
                            <td runat="server" visible="false">
                                <asp:Label ID="lblInvoiceType" Visible="false" runat="server" Text="Invoice type"
                                    SkinID="RequiredField"></asp:Label>
                            </td>
                            <td runat="server" visible="false">
                                <telerik:RadTextBox ID="txtInvoiceTypeCode" runat="server" SkinID="Finance_Text_Mid"
                                    Visible="false" AutoPostBack="True" OnTextChanged="txtInvoiceTypeCode_TextChanged"
                                    TabIndex="11">
                                </telerik:RadTextBox>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnInvoiceTypeCode" Visible="false" runat="server"
                                    ImageUrl="../Image/Component_Search.png" OnClick="imgbtnInvoiceTypeCode_Click" />
                            </td>
                            <td colspan="2" runat="server" visible="false">
                                <telerik:RadTextBox ID="txtInvoiceTypeDescription" Visible="false" runat="server"
                                    SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfInvoiceTypeID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                    TabIndex="12" Width="249.5%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display: none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblScreenInformation2" runat="server" Text="Sales Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlSalesInformation" runat="server">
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
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" >
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label5" runat="server" Text="Reference Document Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlReferenceDocument" runat="server">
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
                                <asp:Label ID="lblRefDocType" runat="server" Text="Ref. doc. type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbRefDocType" runat="server" SkinID="Finance_Combo" OnSelectedIndexChanged="cmbRefDocType_OnSelectedIndexChanged"
                                    AutoPostBack="True" TabIndex="15">
                                </telerik:RadComboBox>
                            </td>
                            <td style="display: none;">
                                <asp:Label ID="lblRefDocNo" runat="server" Text="Ref. doc. no."></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadTextBox ID="txtRefDocNo" SkinID="Finance_Text_Mid" runat="server" OnTextChanged="txtRefDocNo_TextChanged"
                                    AutoCompleteType="Disabled" AutoPostBack="True" TabIndex="16">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRefDocNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgRefDocNo_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfRefDocID" runat="server" />
                                <asp:HiddenField ID="hdfRefDocReferanceID" runat="server" />
                            </td>
                            <td style="display: none;">
                                <asp:Label ID="lblRefDocDate" runat="server" Text="Ref. doc. date"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <asp:TextBox ID="txtRefDocDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                    ReadOnly="true" TabIndex="-1" />
                            </td>
                            <td colspan="2" style="padding-right: 3%;" align="right">
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="btn_Blue"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetail_Click" CommandName="GetDetail"
                                    TabIndex="18" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Customer Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomerDetails" runat="server">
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
                                <asp:Label ID="lblCustomerType" runat="server" Text="Customer type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCustomerType" runat="server" SkinID="Finance_Combo" OnSelectedIndexChanged="cmbCustomerType_SelectedIndexChanged"
                                    AutoPostBack="true" TabIndex="19" Enabled="false">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerInv" runat="server" Text="Customer invoice no." SkinID="RequiredField"
                                    Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtcustomerinv" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="20" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblSaleType" runat="server" Text="Sale Type Group"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSaleTypeGroupCode" runat="server" SkinID="Finance_Text_Mid"
                                    OnTextChanged="txtSaleTypeGroupCode_TextChanged" AutoPostBack="true" TabIndex="13">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSaleTypeGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnSaleTypeGroup_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSaleTypeGroupDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSaleTypeGroupID" runat="server" />
                                <asp:HiddenField ID="hdfCostAsBenchMark" runat="server" />
                                <asp:HiddenField ID="hdfPriceListAsBenchMark" runat="server" />
                                <asp:HiddenField ID="hdfParentPriceListID" runat="server" />
                                <asp:HiddenField ID="hdfPriceListID" runat="server" />

                                <asp:HiddenField ID="hdfTCDCode" runat="server" />
                                <asp:HiddenField ID="hdfTCDDescription" runat="server" />
                                <asp:HiddenField ID="hdfTCDID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblContactPerson" runat="server" Text="Contact person" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text" ID="txtContactPerson" runat="server" TabIndex="21" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"
                                    TabIndex="22">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCustomer_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                <asp:HiddenField ID="hdfGridPriceListID" runat="server" />
                                <telerik:RadTextBox ID="txtPriceList" runat="server" Visible="false">
                                </telerik:RadTextBox>
                                <telerik:RadTextBox ID="txtPriceListDescription" runat="server" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerName" runat="server" Text="Customer name"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox SkinID="Finance_Text" ID="txtCustomerName" runat="server" TabIndex="23">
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
                                <telerik:RadTextBox ID="txtCustomerBranchCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="24" OnTextChanged="txtCustomerBranchCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCustomerBranch_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerBranch" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerBranchID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblSalesPerson" runat="server" Text="Sales person" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSalesPersonCode" runat="server" SkinID="Finance_Text_Mid"
                                    OnTextChanged="txtSalesPersonCode_TextChanged" TabIndex="14" AutoPostBack="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSalesPersonCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnSalesPersonCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSalesPersonID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerAddress" runat="server" Text="Address template" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                    SkinID="Finance_Combo_Without_Width" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                    Width="93%" TabIndex="25" Visible="false">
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
                                                    <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                                &nbsp;
                            <asp:Button ID="btnAddressDetail" Enabled="false" runat="server" Text="..." TabIndex="26"
                                CssClass="Button_Small" Visible="false" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Receipt Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlReceiptDetails" runat="server">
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
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Finance_Combo" TabIndex="27"
                                    HighlightTemplatedItems="true" DropDownWidth="250px" AutoPostBack="true" OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged">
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
                                <%--<telerik:RadNumericTextBox ID="txtExchangeRate" runat="server" SkinID="Finance_Text_Mid"
                                TabIndex="28" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalSeparator="."
                                NumberFormat-DecimalDigits="4" MinValue="0" MaxValue="922337203685477.5807">
                            </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtExchangeRate" TabIndex="28" runat="server" SkinID="Finance_Text_Mid_ExchangeRate"
                                    EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfToleranceLimit" runat="server" />
                                <asp:HiddenField ID="hdfTolerancePercentage" runat="server" />
                            </td>
                            <td>
                                <asp:Button ID="btnExportGST" runat="server" Text="Export GST" CssClass="btn_TurGreen"
                                     OnClick="btnExportGST_Click"/>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPayterm" runat="server" Text="Pay term"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPayTermCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtPayTermCode_TextChanged" TabIndex="30">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPayterm" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnPayterm_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtPayTerm" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfPayTermID" runat="server" />
                                <asp:HiddenField ID="hdfCreditDays" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblDueDate" runat="server" Text="Due date"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                                <asp:TextBox ID="txtDueDate" runat="server" SkinID="Finance_TextBox_For_Date" AutoPostBack="true"
                                    OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="31" />
                                <asp:Calendar ID="calDueDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calDueDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceDueDate" runat="server" TargetControlID="txtDueDate"
                                    PopupControlID="calDueDate" BehaviorID="DueDate" />
                                <asp:HiddenField ID="hdfRefDocDateToID" runat="server" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpDueDate" runat="server" SkinID="Finance_DTP" TabIndex="31">
                                </telerik:RadDatePicker>
                                <asp:HiddenField ID="hdfPaymentDueDate" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSaleOrderSource" runat="server" Text="Sale Order Source" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbSaleOrderSource" runat="server" SkinID="Finance_Combo" AutoPostBack="true" TabIndex="30" OnSelectedIndexChanged="cmbSaleOrderSource_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblSaleOrderNo" runat="server" Text="Sale Order No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSaleOrderNo" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="31" AutoPostBack="true">
                                </telerik:RadTextBox>
                            </td>
                            <%--<td>
                                <asp:Label ID="Label8" runat="server" Text="Sale Order Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpRefDocDate" runat="server" SkinID="Logistic_DTP" TabIndex="5" Enabled="false">
                                </telerik:RadDatePicker>
                            </td>--%>
                        </tr>
                        <tr style="display: none">
                            <td>
                                <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtGroupTCDCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtGroupTCD_TextChanged" TabIndex="29">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnGroupTCD_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtGroupTCDDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfGroupTCDID" runat="server" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <%--        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSearchCriteriaInformation" runat="server" Text="Search Criteria Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlSearchCriteriaInformation" runat="server">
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
                                <asp:Label ID="lblSaleOrderSource" runat="server" Text="Sale Order Source" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbSaleOrderSource" runat="server" SkinID="Finance_Combo" AutoPostBack="true" TabIndex="30" OnSelectedIndexChanged="cmbSaleOrderSource_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblSaleOrderNo" runat="server" Text="Sale Order No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSaleOrderNo" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="31" AutoPostBack="true">
                                </telerik:RadTextBox>
                            </td>
                            <%--<td>
                                <asp:Label ID="Label8" runat="server" Text="Sale Order Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpRefDocDate" runat="server" SkinID="Logistic_DTP" TabIndex="5" Enabled="false">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>--%>


        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader4" runat="server" Text="Item/Expense Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlItemInformation" runat="server">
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
                        <tr style="display: none;">
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtPenalty" runat="server" TabIndex="-1" ReadOnly="true"
                                    Height="10px" Width="10px" BorderColor="Red" BorderWidth="3px">
                                </telerik:RadTextBox>
                                <asp:Label ID="lblPenalty" runat="server" Text="Represents Penalty"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Button ID="btnShowColumn" runat="server" Text="Show/Hide column" CssClass="Button"
                                    OnClick="btnShowColumn_Click" TabIndex="-1" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <telerik:RadGrid ID="grdCustomerDirectInvoice" runat="server" OnNeedDataSource="grdCustomerDirectInvoice_NeedDataSource"
                                    OnPreRender="grdCustomerDirectInvoice_PreRender" OnItemDataBound="grdCustomerDirectInvoice_ItemDataBound"
                                    OnItemCommand="grdCustomerDirectInvoice_ItemCommand" OnItemCreated="grdCustomerDirectInvoice_ItemCreated"
                                    AutoGenerateColumns="false" AllowMultiRowSelection="true" SkinID="Finance_Grid_Without_Height"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" OnCustomAggregate="grdCustomerDirectInvoice_CustomAggregate"
                                    Height="250px" ShowFooter="true">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <table id="tblCommandItem" runat="server">
                                                <tr>
                                                    <td>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdCustomerDirectInvoice)" TabIndex="32">
                                                        </asp:LinkButton>
                                                    </td>
                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:Label ID="lblFixedColumnText" Text="" runat="server" Font-Bold="true" SkinID="NoSkin"></asp:Label>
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
                                            <telerik:GridNumericColumn NumericType="Number" DataField="SerialNo" UniqueName="SerialNo"
                                                HeaderText="Sr. No." HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.Int16" Visible="false">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="CustomerDirectInvoiceDetailID" UniqueName="CustomerDirectInvoiceDetailID"
                                                HeaderText="CustomerDirectInvoiceDetailID" DataType="System.Int32" HeaderStyle-Width="150px"
                                                NumericType="Number" Visible="false" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="CustomerDirectInvoiceID" UniqueName="CustomerDirectInvoiceID"
                                                HeaderText="CustomerDirectInvoiceID" DataType="System.Int32" HeaderStyle-Width="150px"
                                                NumericType="Number" Visible="false" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                                HeaderText="RefDocSoftwaresubcomponent" HeaderStyle-Width="200px" DataType="System.Byte"
                                                Visible="false">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RevenueTypeAccountDefinationID" UniqueName="RevenueTypeAccountDefinationID#"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="RevenueTypeAccountDefinationCode" UniqueName="RevenueTypeAccountDefinationCode@"
                                                HeaderText="Revenue Type Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="RevenueTypeAccountDefination" UniqueName="RevenueTypeAccountDefination$"
                                                HeaderText="Particulars" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient#"
                                                HeaderText="Patient" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left"
                                                ItemStyle-VerticalAlign="middle" DataType="system.string" Visible="false" HeaderStyle-Font-Bold="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDropDownColumn DataField="ItemNatureID" UniqueName="ItemNatureID#" HeaderText="Item Nature"
                                                DataSourceID="dsItemNature" ListTextField="Description" ListValueField="ItemNatureID"
                                                DataType="System.Byte" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="ItemNature" UniqueName="ItemNature" HeaderText="ItemNature"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID#" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" HeaderStyle-Width="200px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Item1" UniqueName="Item1" HeaderText="Item Description (Org. Lang.)"
                                                HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Top"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="CustomerPONo" UniqueName="CustomerPONo" HeaderText="P.O. No."
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="false" HeaderStyle-Font-Italic="false" />
                                            <telerik:GridBoundColumn DataField="CustomerPONo1" UniqueName="CustomerPONo1" HeaderText="P.O. No. (Org. Lang.)"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="false" HeaderStyle-Font-Italic="false" />
                                            <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID#" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Bold="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM$" HeaderText="UOM" HeaderStyle-Width="100px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridCheckBoxColumn DataField="DecimalAllowed" UniqueName="DecimalAllowed"
                                                DataType="System.Boolean" Visible="false">
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridDropDownColumn DataField="StockTypeID" UniqueName="StockTypeID" HeaderText="Stock Type"
                                                DataType="System.Byte" HeaderStyle-Width="150px" DataSourceID="dsStockType" ListTextField="Description"
                                                ListValueField="stocktypeid">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="StockType" UniqueName="StockType" HeaderText="StockType"
                                                HeaderStyle-Width="50px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDropDownColumn DataField="StockSubTypeID" UniqueName="StockSubTypeID"
                                                HeaderText="Stock Sub Type" DataType="System.Byte" HeaderStyle-Width="150px"
                                                DataSourceID="dsStockSubType" ListTextField="Description" ListValueField="StockSubTypeID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="StockSubType" UniqueName="StockSubType" HeaderText="StockSubType"
                                                HeaderStyle-Width="50px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDropDownColumn DataField="StockStatusID" UniqueName="StockStatusID"
                                                HeaderText="Stock Status" DataType="System.Byte" HeaderStyle-Width="150px" DataSourceID="dsStockStatusID"
                                                ListTextField="Description" ListValueField="StockStatusID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="StockStatus"
                                                HeaderStyle-Width="50px" Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                                HeaderText="OrganizationUnitID" HeaderStyle-Width="100px" Visible="false" />
                                            <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                                                DataType="System.String" HeaderStyle-Font-Italic="false" HeaderText="Organization Unit Code"
                                                HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit$$"
                                                HeaderStyle-Font-Italic="true" DataType="System.String" HeaderText="Organization Unit"
                                                HeaderStyle-Width="250px" />
                                            <telerik:GridNumericColumn DataField="WarehouseID" UniqueName="WarehouseID" HeaderText="WarehouseID"
                                                HeaderStyle-Width="100px" Visible="false" />
                                            <telerik:GridBoundColumn DataField="WarehouseCode" UniqueName="WarehouseCode@" HeaderStyle-Font-Italic="false"
                                                DataType="System.String" HeaderText="Warehouse Code" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="Warehouse" UniqueName="Warehouse$$" HeaderStyle-Font-Italic="true"
                                                DataType="System.String" HeaderText="Warehouse" HeaderStyle-Width="250px" />
                                            <telerik:GridNumericColumn DataField="StorageLocationID" UniqueName="StorageLocationID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="StorageLocationCode" UniqueName="StorageLocationCode@"
                                                HeaderText="Storage Location Code" HeaderStyle-Width="150px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="StorageLocation" UniqueName="StorageLocation$$"
                                                HeaderText="Storage Location" HeaderStyle-Width="220px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="OUWarehouseCurrentStock" UniqueName="OUWarehouseCurrentStock"
                                                HeaderText="OU/WH Current Stock" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Decimal" HeaderStyle-Width="130px" HeaderStyle-Font-Bold="false"
                                                HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="CurrentStock" UniqueName="CurrentStock" HeaderText="Current Stock"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                                                HeaderStyle-Width="100px" HeaderStyle-Font-Bold="false" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Packing" UniqueName="Packing" HeaderText="Packing"
                                                HeaderStyle-Width="100px" DataType="System.String" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Units" UniqueName="Units#" HeaderText="Units"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                                                HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0}">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="FreeUnits" UniqueName="FreeUnits" HeaderText="Free Units"
                                                DataType="System.Int32" HeaderStyle-Width="100px" Visible="false">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="AdhocRate" UniqueName="AdhocRate" HeaderText="Adhoc Cost"
                                                DataType="System.Int32" HeaderStyle-Width="100px" Visible="true" ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Bottom" HeaderStyle-Font-Bold="false">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="PriceListID" UniqueName="PriceListID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="PriceListCode" UniqueName="PriceListCode@" HeaderText="PriceList Code"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="PriceList" UniqueName="PriceList$$" HeaderText="PriceList"
                                                HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate" ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" HeaderStyle-Width="100px"
                                                HeaderStyle-Font-Bold="false" DataFormatString="{0:#####0.00}">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="BaseUOMUnitsRate" UniqueName="BaseUOMUnitsRate"
                                                HeaderText="BaseUOMUnitsRate" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" NumericType="Number" HeaderStyle-Font-Bold="true"
                                                Visible="false" />
                                            <telerik:GridNumericColumn DataField="CompareRate" UniqueName="CompareRate" HeaderText="CompareRate"
                                                Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="PenaltyAmount" UniqueName="PenaltyAmount" HeaderText="Penalty Amount"
                                                Visible="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                                DataType="System.Decimal" FooterText="Total : " FooterStyle-VerticalAlign="Middle"
                                                FooterStyle-HorizontalAlign="Justify">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridBoundColumn DataField="Amount" Aggregate="Custom" UniqueName="Amount"
                                                HeaderText="Amount" HeaderStyle-Width="100px" AllowFiltering="false" FooterText=" "
                                                DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right"
                                                FooterStyle-VerticalAlign="Top" ItemStyle-VerticalAlign="Top" FooterStyle-Width="250" DataFormatString="{0:#####0.00}" />
                                            <telerik:GridNumericColumn DataField="DiscountAmount" UniqueName="DiscountAmount" HeaderText="Discount Amount"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                                                HeaderStyle-Width="100px" HeaderStyle-Font-Bold="false" Aggregate="Custom" FooterText=" "
                                                FooterStyle-HorizontalAlign="Right">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="ItemNetAmount" Aggregate="Custom" FooterText=" "
                                                UniqueName="ItemNetAmount" HeaderText="Item Net Amount" HeaderStyle-Width="100px"
                                                AllowFiltering="false" DataType="System.Decimal" ItemStyle-HorizontalAlign="Right"
                                                FooterStyle-HorizontalAlign="Right" FooterStyle-VerticalAlign="Top" ItemStyle-VerticalAlign="Top">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="TCDAmount" UniqueName="TCDAmount" HeaderText="TCDAmount"
                                                Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="ItemTCDAmount" Aggregate="Custom" UniqueName="ItemTCDAmount"
                                                FooterText="Total ItemTCD: " HeaderText="Item TCD Amount" Visible="false" HeaderStyle-Width="100px"
                                                DataType="System.Decimal" NumericType="Number" />
                                            <%--<telerik:GridNumericColumn DataField="ItemTCDDiscountAmount" Aggregate="Custom" UniqueName="ItemTCDDiscountAmount"
                                                FooterText="Total ItemTCD Disc: " HeaderText="Item TCD Discount Amount" Visible="false"
                                                HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />--%>

                                            <telerik:GridNumericColumn DataField="ItemTCDDiscountAmount" UniqueName="ItemTCDDiscountAmount" HeaderText="Discount Amount"
                                                ItemStyle-HorizontalAlign="Right" DataType="System.Decimal" HeaderStyle-Width="150px" ReadOnly="true" Visible="true"
                                                DataFormatString="{0:#####0.00}" />

                                            <telerik:GridNumericColumn DataField="SuspenseAmount" UniqueName="SuspenseAmount"
                                                HeaderText="SuspenseAmount" Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal"
                                                NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="NetAmount" UniqueName="NetAmount" HeaderText="NetAmount"
                                                Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="NetSaleRate" UniqueName="NetSaleRate" HeaderText="NetSaleRate"
                                                Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="NetSaleRateExcludingOtherGroupTCD" UniqueName="NetSaleRateExcludingOtherGroupTCD"
                                                HeaderText="NetSaleRateExcludingOtherGroupTCD" Visible="false" HeaderStyle-Width="100px"
                                                DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="NetSaleRateInLocal" UniqueName="NetSaleRateInLocal"
                                                HeaderText="NetSaleRateInLocal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" NumericType="Number" HeaderStyle-Font-Bold="true"
                                                Visible="false" />
                                            <telerik:GridNumericColumn DataField="Cost" UniqueName="Cost" HeaderText="Cost" DataType="System.Decimal"
                                                HeaderStyle-Width="100px" NumericType="Number" Visible="false" />
                                            <telerik:GridBoundColumn DataField="PurchaseInvoiceNo" UniqueName="PurchaseInvoiceNo"
                                                HeaderText="Purchase Invoice No" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />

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

                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.Lang.)"
                                                HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridNumericColumn DataField="BaseUOMUnits" UniqueName="BaseUOMUnits" Visible="false"
                                                NumericType="Number" DataType="System.Decimal" />
                                            <telerik:GridNumericColumn DataField="ReferenceUnits" UniqueName="ReferenceUnits"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridNumericColumn DataField="NetSaleRateIncludingOtherGroupTCDExcludingTCD"
                                                UniqueName="NetSaleRateIncludingOtherGroupTCDExcludingTCD" HeaderText="NetSaleRateIncludingOtherGroupTCDExcludingTCD"
                                                Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal"
                                                UniqueName="NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal" HeaderText="NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal"
                                                Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="Maximum" UniqueName="Maximum" HeaderText="Maximum"
                                                HeaderStyle-Width="100px" DataType="System.Decimal" ItemStyle-VerticalAlign="Middle" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Minimum" UniqueName="Minimum" HeaderText="Minimum"
                                                HeaderStyle-Width="100px" DataType="System.Decimal" ItemStyle-VerticalAlign="Middle" Visible="false" />
                                            <telerik:GridCheckBoxColumn DataField="FixedRate" UniqueName="FixedRate" HeaderText="Fixed Rate"
                                                DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" Visible="false" ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode" ReadOnly="true"
                                                HeaderText="Purchase Type Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="TCDDescription" UniqueName="TCDDescription"
                                                HeaderText="TCDDescription" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false">
                                            </telerik:GridBoundColumn>

                                             <telerik:GridNumericColumn DataField="ENESalesPersonID" UniqueName="ENESalesPersonID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />

                                              <telerik:GridBoundColumn DataField="ENESalesPerson" UniqueName="ENESalesPerson"
                                                HeaderText="ENE Sales Person" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String"  >
                                            </telerik:GridBoundColumn>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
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
                        <tr style="display: none;">
                            <td>
                                <asp:Label ID="lblPenaltyType" runat="server" Text="Penalty type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPenaltyType" runat="server" SkinID="Finance_Combo" AutoPostBack="true"
                                    TabIndex="33" OnSelectedIndexChanged="cmbPenaltyType_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPenaltyAmount" runat="server" Text="Penalty Amount"></asp:Label>
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox TabIndex="-1" ID="txtPenaltyAmount" runat="server" Enabled="false"
                                SkinID="Finance_Text_Mid" NumberFormat-DecimalDigits="4" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0">
                            </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox TabIndex="-1" ID="txtPenaltyAmount" runat="server" Enabled="false"
                                    SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr style="display: none;">
                            <td>
                                <asp:Label ID="lblPenaltySalesPerson" runat="server" Text="Sales person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPenaltySalesPersonCode" OnTextChanged="txtPenaltySalesPersonCode_TextChanged"
                                    runat="server" SkinID="Finance_Text_Mid" TabIndex="34" AutoPostBack="true" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPenaltySalesPersonCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" Enabled="false" OnClick="imgbtnPenaltySalesPersonCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtPenaltySalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfPenaltySalesPersonID" runat="server" />
                            </td>
                            <td colspan="2">
                                <asp:Button ID="btnGeneratePenalty" runat="server" Text="Generate Penalty" CssClass="Button"
                                    OnClick="btnGeneratePenalty_Click" TabIndex="35" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display: none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label4" runat="server" Text="Other Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlOtherInfo" runat="server">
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
                                <asp:Label ID="lblModeOfShipment" runat="server" Text="Mode of shipment"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtModeOfShipment" runat="server" SkinID="Finance_Text" TabIndex="36">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPlaceOrPortOfLoading" runat="server" Text="Place/port of loading"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtPlaceOrPortOfLoading" runat="server" SkinID="Finance_Text"
                                    TabIndex="36">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPortOfDestination" runat="server" Text="Port of destination"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtPortOfDestination" runat="server" SkinID="Finance_Text"
                                    TabIndex="37">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblFinalDestination" runat="server" Text="Final destination"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtFinalDestination" runat="server" SkinID="Finance_Text"
                                    TabIndex="38">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTypesOfGoods" runat="server" Text="Types of goods"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtTypesOfGoods" runat="server" SkinID="Finance_Text" TabIndex="39">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblBankInfo" runat="server" Text="Bank"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtBankCode" AutoCompleteType="Disabled"
                                    runat="server" AutoPostBack="true" OnTextChanged="txtBank_TextChanged" TabIndex="40">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnBank" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnBank_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtBank" runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfBankID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblWeightUOM" runat="server" Text="Weight UOM"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtWeightUOMCode" AutoCompleteType="Disabled"
                                    runat="server" TabIndex="-1" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnWeightUOM" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" Enabled="false" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtWeightUOM" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfWeightUOMID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblNetWeight" Text="Net Weight" runat="server" />
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox TabIndex="41" ID="txtNetWeight" runat="server" Enabled="true"
                                SkinID="Finance_Text_Mid" NumberFormat-DecimalDigits="2" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0">
                            </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtNetWeight" TabIndex="41" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_2"
                                    EnabledStyle-HorizontalAlign="Right" Enabled="true">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblGrossWeight" Text="Gross Weight" runat="server" />
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox TabIndex="42" ID="txtGrossWeight" runat="server" Enabled="true"
                                SkinID="Finance_Text_Mid" NumberFormat-DecimalDigits="2" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0">
                            </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtGrossWeight" TabIndex="42" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_2"
                                    EnabledStyle-HorizontalAlign="Right" Enabled="true">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnCalculate" Text="Calculate" runat="server" CssClass="Button" TabIndex="43"
                                    OnClick="btnCalculate_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblManufacturer" runat="server" Text="Manufacturer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtManufacturerCode" AutoCompleteType="Disabled"
                                    runat="server" AutoPostBack="true" OnTextChanged="txtManufacturer_TextChanged"
                                    TabIndex="44">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnManufacturer" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnManufacturer_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtManufacturer" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfManufacturerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <asp:CheckBox runat="server" ID="chkShipperAsManufacturer" Text="Shipper as Manufacturer"
                                    TabIndex="45" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader5" runat="server" Text="TCD Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <br />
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
                                <telerik:RadGrid ID="grdInvoiceTCD" TabIndex="28" runat="server" SkinID="Finance_Grid_Without_Height_Max_Width_NoAddRow"
                                    AllowMultiRowEdit="true" Height="190px" OnNeedDataSource="grdInvoiceTCD_NeedDataSource"
                                    OnPreRender="grdInvoiceTCD_PreRender" OnItemDataBound="grdInvoiceTCD_ItemDataBound" OnItemCommand="grdInvoiceTCD_ItemCommand"
                                    OnItemCreated="grdInvoiceTCD_ItemCreated" ShowFooter="true" OnCustomAggregate="grdInvoiceTCD_CustomAggregate">
                                    <MasterTableView Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <table id="tblCommandItem" runat="server">
                                                <tr>
                                                    <td>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdInvoiceTCD)" TabIndex="30">
                                                        </asp:LinkButton>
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
                                            <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID#" HeaderText="TCDID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode@" ReadOnly="true"
                                                DataType="System.String" HeaderText="TCD Code" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD$" DataType="System.String"
                                                HeaderText="TCD" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="TCDType" HeaderText="TCD Type" DataType="System.String"
                                                HeaderStyle-Font-Italic="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" UniqueName="TCDType">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridCheckBoxColumn DataField="HasEffectOnNetRate" HeaderText="Affecting Net Rate"
                                                DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                                Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />
                                            <telerik:GridBoundColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%"
                                                DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Bottom" DataFormatString="{0:#####0.00}" />
                                            <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                                Aggregate="Custom" FooterText="Total: " DataType="System.Decimal" HeaderStyle-Width="75px"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" FooterStyle-VerticalAlign="Top"
                                                FooterStyle-HorizontalAlign="Right" DataFormatString="{0:#####0.00}" />
                                            <telerik:GridNumericColumn DataField="SupplierID" UniqueName="SupplierID" HeaderText="SupplierID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="SupplierCode" UniqueName="SupplierCode" DataType="System.String"
                                                HeaderText="Supplier Code" HeaderStyle-Width="150px" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier" DataType="System.String"
                                                HeaderText="Supplier" HeaderStyle-Width="250px" Visible="false" />
                                            <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                                HeaderText="GeneralLedgerAccountID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" Visible="false" UniqueName="GeneralLedgerAccountCode"
                                                DataType="System.String" HeaderText="Account Code" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccount" Visible="false" UniqueName="GeneralLedgerAccount"
                                                DataType="System.String" HeaderText="Account" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridNumericColumn DataField="CommonGroupTCDDetailID" UniqueName="CommonGroupTCDDetailID"
                                                HeaderText="CommonGroupTCDDetailID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                                HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                                HeaderText="ModuleReferenceID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridCheckBoxColumn DataField="Fixed" HeaderText="Fixed" DataType="System.Boolean"
                                                ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                                Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="Fixed" />
                                            <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="TCDTypeID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="TCDBasisID" UniqueName="TCDBasisID" HeaderText="TCDBasisID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="TCDLevelID" UniqueName="TCDLevelID" HeaderText="TCDLevelID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="SerialNo"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" Visible="true" DataType="System.String"
                                                HeaderText="Remark" HeaderStyle-Width="250px" />
                                            <telerik:GridNumericColumn DataField="TCDAppliedOnID" UniqueName="TCDAppliedOnID"
                                                HeaderText="TCDAppliedOnID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="TCDAccountRuleID" UniqueName="TCDAccountRuleID"
                                                HeaderText="TCDAccountRuleID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Decimal" />
                                            <telerik:GridNumericColumn DataField="RoundTypeID" UniqueName="RoundTypeID" HeaderText="RoundTypeID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridCheckBoxColumn DataField="SupplierIsMandatory" HeaderText="SupplierIsMandatory"
                                                DataType="System.Boolean" ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                                Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="SupplierIsMandatory" />
                                            <telerik:GridCheckBoxColumn DataField="SlabBased" UniqueName="SlabBased" HeaderText="SlabBased"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Boolean" />
                                            <telerik:GridCheckBoxColumn DataField="CalculateGST" UniqueName="CalculateGST" HeaderText="CalculateGST"
                                                HeaderStyle-Width="100px" Visible="true" DataType="System.Boolean" />
                                            <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" HeaderText="GroupTCDID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                           
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                            <td colspan="4" valign="top">
                                <asp:Panel ID="pnlTCDAmount" runat="server">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td valign="top">
                                                <asp:Label ID="lblRoundingOffTo" runat="server" Text="Rounding off to"></asp:Label>
                                            </td>
                                            <td valign="top">
                                                <telerik:RadComboBox ID="cmbRoundingOffTo" runat="server" SkinID="Finance_Combo"
                                                    TabIndex="-1" AutoPostBack="true" OnSelectedIndexChanged="cmbRoundingOffTo_SelectedIndexChanged">
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGrossAmount" runat="server" Text="Gross Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <%--<telerik:RadNumericTextBox ID="txtGrossAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                                <telerik:RadTextBox ID="txtGrossAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <%-- <telerik:RadNumericTextBox ID="txtDiscountAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                                <telerik:RadTextBox ID="txtDiscountAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                                <asp:Button ID="btnDiscountLogin" runat="server" Visible="false" Text="..." TabIndex="-1"
                                                    Width="12%" CssClass="Button_Small" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTCDAmount" runat="server" Text="Tax and Charge Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <%--<telerik:RadNumericTextBox ID="txtTCDAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                                <telerik:RadTextBox ID="txtTCDAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblSuspenseAmount" ForeColor="Red" runat="server" Text="Suspense Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <%--<telerik:RadNumericTextBox ID="txtSuspenseAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                                <telerik:RadTextBox ID="txtSuspenseAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAdjustmentAmount" runat="server" Text="Adjustment Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <%--<telerik:RadNumericTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server"
                                                ReadOnly="true" SkinID="Finance_Text_Mid" NumberFormat-DecimalDigits="4" EnabledStyle-HorizontalAlign="Right"
                                                MinValue="0" MaxValue="1">
                                            </telerik:RadNumericTextBox>--%>
                                                <%--  <telerik:RadTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="Finance_Text_Mid_AllowNegativeValues"
                                                    EnabledStyle-HorizontalAlign="Right"  Width="80%">
                                                </telerik:RadTextBox>--%>

                                                <%--<telerik:RadNumericTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="Pages_Text_Mid_AllowNegativeValues"
                                                    EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadNumericTextBox>--%>

                                                <telerik:RadNumericTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="Finance_Text_Mid_AllowNegativeValues"
                                                    Style="color: black; background-color: rgb(219, 234, 240); border-color: rgb(0, 98, 139);"
                                                    EnabledStyle-HorizontalAlign="Right" Width="126px" AutoCompleteType="Disabled">
                                                </telerik:RadNumericTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGST" runat="server" Text="GST Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox TabIndex="-1" ID="txtGSTAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGSTShipping" runat="server" Text="GST Amount(Shipping)"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox TabIndex="-1" ID="txtGSTAmount_SC" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblNetAmount" runat="server" Text="Net Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <%--<telerik:RadNumericTextBox ID="txtNetAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                                <telerik:RadTextBox ID="txtNetAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblNetAmountIncludingOH" runat="server" Text="Net Amount (deducting OH)"></asp:Label>
                                            </td>
                                            <td>
                                                <%--<telerik:RadNumericTextBox ID="txtNetAmountDeductingOH" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                                <telerik:RadTextBox ID="txtNetAmountDeductingOH" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" ReadOnly="true" EnabledStyle-HorizontalAlign="Right">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblBalanceAmount" runat="server" Text="Balance Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadNumericTextBox ID="txtBalanceAmount" runat="server" SkinID="Finance_Text_ReadOnly_WithoutWidth"
                                                    EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                                                </telerik:RadNumericTextBox>
                                                <asp:ImageButton ID="ImgBalanceAmount" runat="server" ImageUrl="~/Image/Ship.jpeg" Height="20px" OnClick="ImgBalanceAmount_Click"
                                                    ImageAlign="Top" ToolTip="Click to view Balance Amount Details" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:Button ID="btnCalculateTCD" runat="server" Text="Calculate TCD" CssClass="btn_Blue"
                                                    ValidationGroup="GetValidation" CommandName="btnCalculateTCD" TabIndex="47" OnClick="btnCalculateTCD_Click" />
                                            </td>
                                        </tr>
                                        <tr style="visibility: hidden">
                                            <td>
                                                <asp:Label ID="lblTotalItemTCDAmount" runat="server" Visible="false" Text="Total Item TCD Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <%--<telerik:RadNumericTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server"
                                                SkinID="Finance_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                NumberFormat-DecimalDigits="4" ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                                <telerik:RadTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                    TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr style="visibility: hidden">
                                            <td>
                                                <asp:Label ID="lblTotalItemDiscountAmount" runat="server" Visible="false" Text="Total Item Discount Amount"></asp:Label>
                                            </td>
                                            <td>
                                                <%--<telerik:RadNumericTextBox ID="txtTotalItemDiscountAmount" Visible="false" runat="server"
                                                SkinID="Finance_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                NumberFormat-DecimalDigits="4" ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                                <telerik:RadTextBox ID="txtTotalItemDiscountAmount" Visible="false" runat="server"
                                                    SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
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
        <div class="Control_Holder_Head" style="display: none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader6" runat="server" Text="Other TCD Information" SkinID="SectionHeaderLabel"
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
                        <tr>
                            <td>
                                <asp:Label ID="lblOtherGroupTCD" runat="server" Text="Other Group TCD"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOtherGroupTCDCode" runat="server"
                                    TabIndex="48" SkinID="Finance_Text_Mid" AutoPostBack="true" OnTextChanged="txtOtherGroupTCDCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnOtherGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOtherGroupTCD_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOtherGroupTCDDescription"
                                    runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOtherGroupTCDID" runat="server" />
                                <asp:HiddenField ID="hdfOtherGroupTCDAmount" runat="server" />
                            </td>
                            <td valign="middle" align="center">
                                <asp:LinkButton ID="lnkbtnOtherTCD" Enabled="false" TabIndex="49" runat="server"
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
                    <asp:Label ID="lblSectionHeader7" Visible="true" runat="server" Text="Reversal Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlReversalInfo" runat="server">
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
                                <telerik:RadTextBox ID="txtReversalNumber" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" TabIndex="50" OnTextChanged="txtReversalNumber_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnReversalNumber" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnReversalNumber_Click" />
                            </td>
                            <td>
                                <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                                <asp:TextBox ID="txtReversalDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="51" />
                                <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                    PopupControlID="calReversalDate" BehaviorID="ReversalDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpReversalDate" runat="server" SkinID="Finance_DTP" TabIndex="51">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                    TabIndex="52" AutoCompleteType="Disabled" Width="98%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" id="ene" runat="server">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label7" runat="server" Text="Generate Bulk Invoice for ENE (This section is applicable for ENE Bulk invoice generation only.)" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlBulk" runat="server">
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
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server"
                                    SkinID="Finance_DTP" TabIndex="-1">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Finance_DTP" TabIndex="-1">
                                </telerik:RadDatePicker>
                            </td>

                            <td align="center">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Process" CssClass="btn_Blue"
                                    TabIndex="-1" OnClick="btnGetDetails_Click" />
                            </td>
                            <td align="center">
                                <asp:Button ID="btnExport" runat="server" Text="Export Bills" CssClass="btn_Blue"
                                    TabIndex="-1" OnClick="btnExport_Click" />
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation1" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    TabIndex="53" CssClass="Operation_Button"></asp:LinkButton>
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
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="62"></asp:LinkButton>
                        <%--<telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        AutoPostBack="true" DataType="System.Int32" OnTextChanged="txtRecord_TextChanged"
                        TabIndex="63">
                    </telerik:RadNumericTextBox>--%>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="63" OnTextChanged="txtRecord_TextChanged" AutoPostBack="true">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"
                            TabIndex="64"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="65"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="66"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <telerik:RadComboBox SkinID="Finance_Combo_Without_Width" EnableEmbeddedSkins="false"
                            ID="cmbInvoice_top" Visible="false" TabIndex="54" runat="server" OnSelectedIndexChanged="cmbInvoice_top_SelectedIndexChanged"
                            AutoPostBack="true">
                        </telerik:RadComboBox>
                        <telerik:RadComboBox ID="cmbInvoiceType_Bottom" runat="server" SkinID="Finance_Combo_Without_Width"
                            Visible="true" Width="15%" AutoPostBack="true" OnSelectedIndexChanged="cmbInvoice_Top_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Value="1" Text="Without Patient" Selected="true" />
                                <telerik:RadComboBoxItem Value="2" Text="With Patient" />
                            </Items>
                        </telerik:RadComboBox>
                        <asp:Button ID="btnAccountEffect" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                            OnClick="btnAccountEffect_Click" TabIndex="54" CssClass="Operation_Button" Visible="false"
                            CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnPrint_Click" CommandName="Print"
                            TabIndex="55" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" TabIndex="56" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click"
                            TabIndex="57" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                            TabIndex="58" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" CommandName="Delete" OnClick="btnDelete_Click"
                            TabIndex="59" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                            TabIndex="60" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation"
                            CommandName="SaveAndAuthorize" Visible="false" TabIndex="61" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="62" OnClick="btnLanguage_Click" />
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
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" SkinID="lblMessage"></asp:Label>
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
                <tr style="display: none;">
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
        <telerik:RadToolTip ID="tltpBalanceAmount" Position="Center" Animation="Resize"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px"
            Height="300px" ShowEvent="FromCode" ContentScrolling="Auto">
            <telerik:RadGrid ID="grdBalanceAmount" runat="server" AutoGenerateColumns="true" SkinID="Logistic_Grid_StockReport_AutoColumns"
                TabIndex="-1" AllowMultiRowEdit="true" GridLines="Both" Skin="Simple" ItemStyle-BorderStyle="Solid"
                HeaderStyle-BorderStyle="Solid">
                <ExportSettings FileName="Balance Amount Detail">
                    <Excel Format="Html" FileExtension=".xls" />
                    <Pdf PageTitle="Report" Title="Report" />
                </ExportSettings>
                <MasterTableView ShowHeader="true" CommandItemDisplay="None">
                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                            Text="Export to Excel" Style="color: #9a9681" />
                    </CommandItemTemplate>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpAccountEffect" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="400px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label6" runat="server" Text="Account Transaction Effect:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>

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
                        <telerik:RadGrid ID="grdAccountEffect" runat="server" AutoGenerateColumns="false" SkinID="Finance_Grid_Without_Height_AutoResizeFalse"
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
                        <asp:Label ID="Label12" runat="server" Text="Total Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdTotalDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label13" runat="server" Text="Total Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdTotalCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                </tr>
                <tr>

                    <td colspan="8">
                        <hr />
                        <asp:Label ID="Label14" runat="server" Text="Cost Center Effect:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>
                        <br />
                        <br />
                        <telerik:RadGrid ID="grdCostCenterEffect" runat="server" AutoGenerateColumns="false" SkinID="Finance_Grid_Without_Height_AutoResizeFalse"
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
                                    <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Cost Center" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount" HeaderText="Account" ReadOnly="true"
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
                        <asp:Label ID="Label15" runat="server" Text="Total Cost Center Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdCostCenterDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label17" runat="server" Text="Total Cost Center Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdCostCenterCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>

                </tr>
                <tr>
                    <td colspan="8">
                        <hr />
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:SqlDataSource ID="dsItemNature" runat="server" OnInit="dsItemNature_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStockStatusID" runat="server" OnInit="dsStockStatusID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStockType" runat="server" OnInit="dsStockType_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:Button runat="server" ID="Button1" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingSystem" runat="server" ControlToValidate="cmbNumberingSystem"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSaleOrganization" runat="server" ControlToValidate="txtSaleOrganizationCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDistributionChannel" runat="server" ControlToValidate="txtDistributionChannelCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvInvoiceNumber" runat="server" ControlToValidate="txtInvoiceNumber"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" Enabled="false"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvInvoiceDate" runat="server" ControlToValidate="dtpInvoiceDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvInvoiceCategory" runat="server" ControlToValidate="cmbInvoiceCategory"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvInvoiceType" runat="server" ControlToValidate="txtInvoiceTypeCode"
                Display="None" ErrorMessage="*" Enabled="false" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSaleTypeGroup" runat="server" ControlToValidate="txtSaleTypeGroupCode" Enabled="false"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSalesPersonCode" runat="server" ControlToValidate="txtSalesPersonCode"
                Display="None" ErrorMessage="*" Enabled="true" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefDocNumber" runat="server" ControlToValidate="txtRefDocNo"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Enabled="false"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomertype" runat="server" ControlToValidate="cmbCustomerType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerInv" runat="server" ControlToValidate="txtCustomerInv"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" Enabled="false"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" Enabled="false"
                ControlToValidate="txtCustomerCode" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerName" runat="server" Enabled="false"
                ControlToValidate="txtCustomerName" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvExchangeRate" runat="server" ControlToValidate="txtExchangeRate"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <%-- <asp:RequiredFieldValidator ID="rqfvReversalDate" Enabled="false" runat="server"
                ControlToValidate="dtpReversalDate" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
