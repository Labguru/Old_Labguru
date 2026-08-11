<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TDepartment_INOUT1.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TDepartment_INOUT1"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" EnableEventValidation="false" %>


<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <style type="text/css">
        .Myheader_IN {
            background-color: green !important;
            background-image: none !important;
        }

        .Myheader_OUT {
            background-color: red !important;
            background-image: none !important;
        }
    </style>

    <script type="text/javascript">

        //  setInterval(RefreshGrid, 30000); ///5 min

        function CheckScanner() {

            var keyupFiredCount = 0;

            function DelayExecution(f, delay) {
                var timer = null;
                return function () {
                    var context = this, args = arguments;

                    clearTimeout(timer);
                    timer = window.setTimeout(function () {
                        f.apply(context, args);
                    },
                        delay || 30);
                };
            }
            $.fn.ConvertToBarcodeTextbox = function () {

                debugger;
                $(this).focus(function () { $(this).select(); $("#lblMessage").html(""); });

                $(this).keydown(function (event) {
                    var keycode = (event.keyCode ? event.keyCode : event.which);

                    if ($(this).val() == '') {
                        keyupFiredCount = 0;
                    }
                    if (keycode == 13) {//enter key
                        //$(".nextcontrol").focus();
                        return false;
                        // event.stopPropagation();
                    }
                });

                $(this).keyup(DelayExecution(function (event) {
                    var keycode = (event.keyCode ? event.keyCode : event.which);
                    keyupFiredCount = keyupFiredCount + 1;
                }));

                $(this).blur(function (event) {
                    debugger;
                    if ($(this).val() == '')
                        return false;

                    if (keyupFiredCount <= 1) {
                        //$(this).focus();
                        //$("#lblMessage").html("<span style='color:green'>Its Scanner! whoa</span>");
                        //$('#btnImpression').click();
                        $($(this).attr('buttonnear')).click();
                    }
                    else {
                        var key_Allowed = checkCookie();
                        if (key_Allowed == "False") {
                            $($(this).attr('buttonnear')).click();
                        }
                        else {
                            $(this).focus();
                            //$("#lblMessage").html("<span style='color:red'>Manual Entry Not Allowed</span>");
                            alert("Manual Entry Not Allowed");
                            $(this).val('');

                            return false;
                        }
                    }

                    keyupFiredCount = 0;
                });
            };
            try {
                debugger;
                $(".barcodeinput").ConvertToBarcodeTextbox();
                //if ($(".barcodeinput").val() == '')
                //    $(".barcodeinput").focus();
                //else
                //    // $(".nextcontrol").focus();
                //    $(".barcodeinput").focus();
            } catch (e) { }


        }

        function getCookie(cname) {
            var name = cname + "=";
            var ca = document.cookie.split(';');
            for (var i = 0; i < ca.length; i++) {
                var c = ca[i];
                while (c.charAt(0) == ' ') {
                    c = c.substring(1);
                }
                if (c.indexOf(name) == 0) {
                    return c.substring(name.length, c.length);
                }
            }
            return "";
        }

        function checkCookie() {
            var key_Allow = getCookie("KeyBoard=KeyBoard");
            if (key_Allow != "") {
                return key_Allow;
            } else {
                return key_Allow;
            }
        }

        function RefreshGrid() {
            var combo = $find("cmbDepartment");
            var cmbValue = combo.get_selectedItem().get_value();
            debugger;
            $.ajax({
                type: "POST",
                url: "pg_pp_TDepartment_INOUT1.aspx/RefreshGridAjax",
                data: JSON.stringify({ departmentID: cmbValue }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    // alert("Success");
                    debugger;
                    updateGrid(result.d);
                },
                failure: function () {
                    // alert("error");
                }
            });
        }

        function updateGrid(result) {
            debugger;
            var data = JSON.parse(result);
            var tableView = $find("grdDeptInOutDashboard").get_masterTableView();
            tableView.set_dataSource(data);
            tableView.dataBind();
        }

        function SetColor(varName, varColor) {
            $(document).ready(function () {
                $("#C" + varName).css("background-color", varColor); //edit, body must be in quotes!
            });
            if (varName == 1) {
                $("#DivIN").css("background-color", varColor); //edit, body must be in quotes!
                $("#DivOUT").css("background-color", varColor); //edit, body must be in quotes!
            }
            if (varColor == "#F4F2F6" || varColor == "faf9f9") {

                // $("#lnkbtnIN").css("color", "blue");
                // $("#lnkbtnOUT").css("color", "blue");
                $("#" + $("#C" + varName)[0].children[0].id).css("color", "blue");
            }

        }

        function Open_Department_INOUT1_IdelTime(varDepartment, varlocation, varFilter, varIdleTime, SituationID, OrganizationUnitID) {
            var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_TDepartment_INOUT1_IdelTime.aspx?DepartmentID=" + varDepartment + "&locationID=" + varlocation + "&Filter=" + varFilter + "&IdleTime=" + varIdleTime + "&SituationID=" + SituationID + "&OrganizationUnitID=" + OrganizationUnitID, "rdWinLinkPage1");
            ClientShow(oWnd);
        }



    </script>
    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">



            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                debugger;

                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
                var varbtnSave = document.getElementById("btnSave");
                varbtnSave.disabled = true;

            }

            function Open_JobProgressDetail(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TProgressDetail.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }

            function OnResponseEnd_DI(sender, args) {

                var varbtnSave = document.getElementById("btnSave");
                varbtnSave.disabled = false;

            }

            var time = 0; //-- Timer of 120 seconds i.e. 2 minutes
            var Min = 0;
            var temp = 0;
            var Sec = 0;
            window.onload = function () {
                setInterval(function () {
                    Min = document.getElementById("<%=lblMin.ClientID %>").innerHTML;
                    Sec = document.getElementById("<%=lblSec.ClientID %>").innerHTML;
                    temp = Min;
                    var timer = document.getElementById("<%=lblSec.ClientID %>");
                    time = document.getElementById("<%=lblSec.ClientID %>").innerHTML;
                    time--;
                    timer.innerHTML = time;
                    if (time == 0 && temp == 0) {
                        document.getElementById("<%=lblMin.ClientID %>").innerHTML = 14;
                        document.getElementById("<%=lblSec.ClientID %>").innerHTML = 59;
                        document.getElementById("<%=btnTotal.ClientID %>").click();
                        return;
                    }
                    if (time == 0) {
                        temp = parseInt(Min) - 1;
                        document.getElementById("<%=lblMin.ClientID %>").innerHTML = temp;
                        document.getElementById("<%=lblSec.ClientID %>").innerHTML = 59;
                    }


                }, 1000)
            };

            function RowDblClick(sender, eventArgs) {
                debugger;
                var grid = $find("<%=grdDepartmentIdleTime.ClientID %>");
                var masterTable = grid.get_masterTableView();
                var editedRow = eventArgs.get_itemIndexHierarchical()
                masterTable.fireCommand("RowClick", editedRow);
            }

            function RowDblClick1(sender, eventArgs) {
                debugger;
                var grid = $find("<%=grdpProcessIdleTime.ClientID %>");
                var masterTable = grid.get_masterTableView();
                var editedRow = eventArgs.get_itemIndexHierarchical()
                masterTable.fireCommand("RowClick", editedRow);

            }
        </script>

    </telerik:RadScriptBlock>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            font-size: smaller;
        }

        .button-success {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: smaller;
        }

        .button-Confirm {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: 12px;
        }

        .circle {
            width: 30px;
            height: 30px;
            border-radius: 50%;
            font-size: 12px;
            /*color: black;*/
            line-height: 30px;
            text-align: center;
            font-weight: bold;
        }

        .circle_P {
            width: 45px;
            height: 32px;
            border-radius: 50%;
            font-size: 12px;
            /*color: black;*/
            line-height: 30px;
            text-align: center;
            font-weight: bold;
        }

        .circle a {
            color: white;
        }


        .circleTotal {
            width: 60px;
            height: 60px;
            border-radius: 50%;
            font-size: 30px;
            color: black;
            line-height: 60px;
            text-align: center;
            border: solid;
            background: orange;
            font-weight: bold;
        }

        .circle_Extra {
            width: 30px;
            height: 30px;
            border-radius: 50%;
            font-size: 12px;
            color: #9C9C9C;
            line-height: 30px;
            text-align: center;
            background-color: blue;
            font-weight: bold;
        }

        .circle_INOUT {
            width: 75px;
            height: 25px;
            border-radius: 35%;
            font-size: 15px;
            color: #9C9C9C;
            line-height: 20px;
            text-align: center;
            background-color: blue;
            font-weight: bold;
            border: solid;
        }

        .circle_24_I {
            width: 50px;
            height: 50px;
            border-radius: 50%;
            font-size: 15px;
            color: #9C9C9C;
            line-height: 50px;
            text-align: center;
            background-color: blue;
            font-weight: bold;
            border: solid;
        }

        .circle_24_O {
            width: 50px;
            height: 50px;
            border-radius: 50%;
            font-size: 15px;
            color: grey;
            line-height: 50px;
            text-align: center;
            background-color: blue;
            font-weight: bold;
            border: solid;
        }

        .circle_Ring {
            width: 30px;
            height: 30px;
            border-radius: 50%;
            font-size: 12px;
            /*color: black;*/
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border: 1px solid;
            border-color: blue;
        }

        .circle_Ring_1 {
            width: 43px;
            height: 32px;
            border-radius: 50%;
            font-size: 12px;
            /*color: black;*/
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border: 1px solid;
            border-color: blue;
        }

        .circle_Ring a {
            color: white;
        }
    </style>
</head>
<body>
    <form id="frmTDepartmentINOUT" runat="server" defaultbutton="btnrdwinClose" style="background-color: white;">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0" EnablePartialRendering="true">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd_DI" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnRedoCorrection">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbDepartment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmbJobEntryLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdDepartmentInOutReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentInOutReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdDeptInOutDashboard">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDeptInOutDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDept">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDept" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDoneBy">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoneBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoneBYID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGivenBy">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtGivenBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGivenByID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkSU">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkM">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkT">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkW">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkTH">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkF">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkS">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnk8">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkRush1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkRush2">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnTotal">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkTotal">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnIN">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnOUT">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProcessTime">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDepartmentIdleTime">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInOutDashboardCases_1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInOutDashboardCases_2">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInOutDashboardCases_3">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInOutDashboardCases_4">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="LnkbtnDueToday">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnMultipleProduct">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnDueYesterday">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="LnkbtnDueTomorrow">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn2Hr">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn4Hr">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn6Hr">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn9Hr">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn12Hr">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn15Hr">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn1Unit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn2Unit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="Lnkbtn4Unit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmblastWeek">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmblocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdINOUTDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnIdle">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnInProcess">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpINOUTDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdINOUTDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnTotalPoint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpALL" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdall" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnTotalUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpALL" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdall" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdall">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdall" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>






        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td align="left">
                    <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Pages_Combo_WithoutWidth"
                        Width="180PX" AutoPostBack="true" OnSelectedIndexChanged="cmblocation_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
                <td align="right" style="width: 50%;">
                    <marquee direction="right" behavior="alternate" scrollamount="10">
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label5"
                        runat="server" Text="SCREEN WILL REFRESH IN :- "  ></asp:Label>&nbsp;
                <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="lblMin"
                    runat="server" Text="14"    ></asp:Label>
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label6"
                        runat="server" Text=":"    ></asp:Label>
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="lblSec"
                        runat="server" Text="59"  ></asp:Label>
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label7"
                        runat="server" Text="SEC."  ></asp:Label>
                </td>
                <td></td>
                <td class="Screen_Information" align="left">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DEPARTMENT IN/OUT MOVEMENT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                    <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="100px" DropDownWidth="150px" ID="cmblocation" runat="server" TabIndex="-1"
                        AutoPostBack="true" OnSelectedIndexChanged="cmblocation_SelectedIndexChanged">
                    </telerik:RadComboBox>

               <%-- </td>
                <td class="Screen_Information" align="left">--%>
                    <asp:Label ID="lblJobEntryLocation" runat="server" Text="JOB ENTRY LOCATION" SkinID="ScreenInformation"  CssClass="Screen_HeaderInformation" ></asp:Label>
                    <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo_WithoutWidth" TabIndex="-1" Width="100px"
                        runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbJobEntryLocation_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
               

            </tr>
        </table>

        <asp:Panel ID="pnlTDepartmentINOUT" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>

                </tr>
                <tr style="border: double;">

                    <td>
                        <asp:Label ID="lblDepartment" runat="server" Text="Department" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>

                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbType" runat="server" TabIndex="1" Visible="false">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="" />
                                <telerik:RadComboBoxItem Value="1" Text="In" Selected="true" />
                                <telerik:RadComboBoxItem Value="2" Text="Out" />
                            </Items>
                        </telerik:RadComboBox>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDepartment" runat="server" TabIndex="2" AutoPostBack="true"
                            OnSelectedIndexChanged="cmbDepartment_SelectedIndexChanged" Width="65px" DropDownWidth="250px">
                        </telerik:RadComboBox>

                    </td>
                    <td>
                        <asp:Label ID="lblImpNo" runat="server" Text="Imp. No." SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>

                        <telerik:RadTextBox ID="txtImpressionNo" runat="server" SkinID="Pages_Text_Withoutwidth" OnTextChanged="txtImpressionNo_TextChanged"
                            Width="65px" AutoPostBack="true" AutoCompleteType="Disabled"
                            TabIndex="3">
                        </telerik:RadTextBox>
                    </td>

                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Done By" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtDoneBy" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="false" AutoCompleteType="Disabled"
                            TabIndex="4" CssClass="barcodeinput" buttonnear="#btnDoneBy">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfDoneBYID" runat="server" />
                        <asp:Button OnClick="txtDoneBy_TextChanged" Style="display: none;" runat="server" ID="btnDoneBy" />
                    </td>

                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Given By" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtGivenBy" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="false" AutoCompleteType="Disabled"
                            TabIndex="5" CssClass="barcodeinput" buttonnear="#btnGivenBy">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfGivenByID" runat="server" />
                        <asp:Button OnClick="txtGivenBy_TextChanged" Style="display: none;" runat="server" ID="btnGivenBy" />
                    </td>
                    <td align="center">

                        <asp:Button ID="btnSave" CssClass="btn_TurGreen" runat="server" OnClick="btnSave_Click"
                            Text="Confirm" TabIndex="6" />
                    </td>
                    <td>
                        <asp:Button ID="btnRefresh" CssClass="btn_TurGreen" runat="server" OnClick="btnRefresh_Click"
                            Text="Refresh" TabIndex="6" />
                    </td>

                    <td colspan="3">
                        <asp:Label ID="lbllastWeek" runat="server" Text="Last Week" SkinID="RequiredField"></asp:Label>

                        <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="70px" ID="cmblastWeek" runat="server" TabIndex="1" DropDownWidth="100px"
                            AutoPostBack="true" OnSelectedIndexChanged="cmblastWeek_SelectedIndexChanged">
                        </telerik:RadComboBox>

                        <asp:Label ID="lblEmployeeCount" runat="server" Text="" SkinID="RequiredField"></asp:Label>
                    </td>

                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td style="display: none;" valign="top">
                        <table border="0">

                            <tr>
                                <td valign="top">
                                    <telerik:RadGrid ID="grdDept" runat="server"
                                        SkinID="Pages_Grid_Without_Height_DI"
                                        Height="80px" TabIndex="-1"
                                        AllowPaging="false" AllowCustomPaging="false"
                                        OnNeedDataSource="grdDept_NeedDataSource"
                                        OnPreRender="grdDept_PreRender" OnItemCommand="grdDept_ItemCommand">
                                        <ExportSettings FileName="ScannedImpressions">
                                            <Excel Format="Html" FileExtension=".xls" />
                                            <Pdf PageTitle="Report" Title="Report" />
                                        </ExportSettings>
                                        <MasterTableView CommandItemDisplay="None" TableLayout="Auto">
                                            <CommandItemTemplate>
                                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                    Text="Export to Excel" />
                                            </CommandItemTemplate>
                                            <Columns>
                                                <telerik:GridEditCommandColumn HeaderText="Update" UniqueName="Edit" Visible="false"
                                                    ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                    UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                                    EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                                </telerik:GridEditCommandColumn>
                                                <telerik:GridButtonColumn CommandName="Delete" HeaderText="X" ButtonType="ImageButton"
                                                    HeaderStyle-Width="25px" ImageUrl="../Image/False1.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle">
                                                </telerik:GridButtonColumn>
                                                <telerik:GridBoundColumn DataField="Count" UniqueName="Count" HeaderText="No."
                                                    HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" DataType="System.String" Visible="false" ReadOnly="true" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="Imp. No."
                                                    HeaderStyle-Width="60px" DataType="System.String" Visible="true" ReadOnly="true" />
                                                <telerik:GridBoundColumn DataField="TypeID" UniqueName="TypeID" HeaderText="TypeID"
                                                    HeaderStyle-Width="80px" DataType="System.String" Visible="false" />
                                                <telerik:GridBoundColumn DataField="DepartmentID" UniqueName="DepartmentID" HeaderText="DepartmentID"
                                                    HeaderStyle-Width="80px" DataType="System.String" Visible="false" />
                                                <telerik:GridBoundColumn DataField="UserID" UniqueName="UserID" HeaderText="UserID"
                                                    HeaderStyle-Width="80px" DataType="System.String" Visible="false" />
                                                <telerik:GridBoundColumn DataField="LocationID" UniqueName="LocationID" HeaderText="LocationID"
                                                    HeaderStyle-Width="80px" DataType="System.String" Visible="false" />

                                            </Columns>
                                        </MasterTableView>

                                    </telerik:RadGrid>
                                </td>
                            </tr>
                        </table>
                    </td>

                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Day1" runat="server" style="font-weight: bold;"><b>MON</b></span>
                        <div class="circle" id="C7" runat="server">
                            <asp:LinkButton ID="lnkM" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                        <%--<br />--%>
                        <%-- <br />--%>
                        <span id="Span1" runat="server" style="font-weight: bold; margin-top: 7px"><b>2 Hr</b></span>
                        <div class="circle_Ring" id="dv2Hr" runat="server">
                            <asp:LinkButton ID="lnkbtn2Hr" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Day2" runat="server" style="font-weight: bold;"><b>TUE</b></span>
                        <div class="circle" id="C6" runat="server">
                            <asp:LinkButton ID="lnkT" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                        <%--    <br />--%>
                        <%-- <br />--%>
                        <span id="Span2" runat="server" style="font-weight: bold; margin-top: 7px"><b>4 Hr</b></span>
                        <div class="circle_Ring" id="dv4Hr" runat="server">
                            <asp:LinkButton ID="lnkbtn4Hr" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>

                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Day3" runat="server" style="font-weight: bold;"><b>WED</b></span>
                        <div class="circle" id="C5" runat="server">
                            <asp:LinkButton ID="lnkW" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                        <%-- <br />--%>
                        <%-- <br />--%>
                        <span id="Span3" runat="server" style="margin-top: 7px"><b>6 Hr</b></span>
                        <div class="circle_Ring" id="dv6Hr" runat="server">
                            <asp:LinkButton ID="lnkbtn6Hr" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Day4" runat="server" style="font-weight: bold;"><b>THU</b></span>
                        <div class="circle" id="C4" runat="server">
                            <asp:LinkButton ID="lnkTH" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                        <%-- <br />--%>
                        <%--   <br />--%>
                        <span id="Span11" runat="server" style="margin-top: 7px"><b>9 Hr</b></span>
                        <div class="circle_Ring" id="dv9Hr" runat="server">
                            <asp:LinkButton ID="lnkbtn9Hr" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Day5" runat="server" style="font-weight: bold;"><b>FRI</b></span>
                        <div class="circle" id="C3" runat="server">
                            <asp:LinkButton ID="lnkF" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                        <%--<br />--%>
                        <%--     <br />--%>
                        <span id="Span4" runat="server" style="margin-top: 7px"><b>12 Hr</b></span>
                        <div class="circle_Ring" id="dv12Hr" runat="server">
                            <asp:LinkButton ID="lnkbtn12Hr" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Day6" runat="server" style="font-weight: bold;"><b>SAT</b></span>
                        <div class="circle" id="C2" runat="server">
                            <asp:LinkButton ID="lnkS" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                        <%-- <br />--%>
                        <%-- <br />--%>
                        <span id="Span10" runat="server" style="font-weight: bold; margin-top: 7px"><b>15+ Hr</b></span>
                        <div class="circle_Ring" id="dv15Hr" runat="server">
                            <asp:LinkButton ID="lnkbtn15Hr" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Day7" runat="server" style="font-weight: bold;"><b>SUN</b></span>
                        <div class="circle" id="C1" runat="server">
                            <asp:LinkButton ID="lnkSU" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                        <%-- <br />--%>
                        <%-- <br />--%>
                        <span id="Span5" runat="server" style="margin-top: 7px"><b>1 Unit</b></span>
                        <div class="circle_Ring" id="dv1Unit" runat="server">
                            <asp:LinkButton ID="lnkbtn1Unit" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Day8" runat="server" style="font-weight: bold;">7+</span>
                        <div class="circle_Extra" id="C8" runat="server" style="background-color: black">
                            <asp:LinkButton ID="lnk8" runat="server">0</asp:LinkButton>
                        </div>
                        <%-- <br />--%>
                        <%-- <br />--%>
                        <span id="Span9" runat="server" style="margin-top: 7px"><b>2-3 Unit</b></span>
                        <div class="circle_Ring" id="dv2Unit" runat="server">
                            <asp:LinkButton ID="lnkbtn2Unit" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>

                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Rush1" runat="server" style="font-weight: bold;">1 Day Rush</span>
                        <div class="circle_Extra" id="C9" runat="server" style="background-color: pink">
                            <asp:LinkButton ID="lnkRush1" runat="server">0</asp:LinkButton>

                        </div>
                        <%-- <br />--%>
                        <%--<br />--%>
                        <span id="Span6" runat="server" style="margin-top: 7px"><b>4+ Unit</b></span>
                        <div class="circle_Ring" id="dv4Unit" runat="server">
                            <asp:LinkButton ID="lnkbtn4Unit" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Rush2" runat="server" style="font-weight: bold;">2 Day Rush</span>
                        <div class="circle_Extra" id="C10" runat="server" style="background-color: yellow">
                            <asp:LinkButton ID="lnkRush2" runat="server">0</asp:LinkButton>
                        </div>
                        <%--  <br />--%>
                        <%-- <br />--%>
                        <span id="Span14" runat="server" style="font-weight: bold;">Due Yesterday</span>
                        <div class="circle_Ring" id="Div6" runat="server">
                            <asp:LinkButton ID="lnkbtnDueYesterday" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>

                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span id="Span13" runat="server" style="font-weight: bold;">Multi Products</span>
                        <div class="circle_Ring" id="Div5" runat="server">
                            <asp:LinkButton ID="lnkbtnMultipleProduct" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>

                        <span id="Span7" runat="server" style="margin-top: 7px"><b>Due Today</b></span>
                        <div class="circle_Ring" id="Div1" runat="server">
                            <asp:LinkButton ID="lnkbtnDueToday" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span><b>TOTAL</b></span>
                        <div class="circle" id="dvTotal" runat="server" style="background-color: orange;">
                            <asp:LinkButton ID="lnkTotal" runat="server"></asp:LinkButton>
                        </div>
                        <%-- <br />--%>
                        <%--      <br />--%>
                        <span id="Span8" runat="server" style="margin-top: 7px"><b>Due Tomorrow</b></span>
                        <div class="circle_Ring" id="Div2" runat="server" style="color: blue;">
                            <asp:LinkButton ID="lnkbtnDueTomorrow" runat="server" Style="color: blue;">0</asp:LinkButton>
                        </div>

                    </td>
                    <td valign="top" style="width: 10%;" align="center">
                        <span><b>IDLE</b></span>
                        <div class="circle" id="Div3" runat="server" style="background-color: red;">
                            <asp:LinkButton ID="lnkbtnIdle" runat="server" Style="color: white;">0</asp:LinkButton>
                        </div>
                        <span id="Span12" runat="server" style="margin-top: 7px"><b>IN PROCESS</b></span>
                        <div class="circle_Ring" id="Div4" runat="server" style="background-color: green;">
                            <asp:LinkButton ID="lnkbtnInProcess" runat="server" Style="color: white;">0</asp:LinkButton>
                        </div>

                    </td>

                    <td valign="top" style="width: 10%;" align="center">
                        <span><b>Total Points</b></span>
                        <div class="circle_P" id="Div9" runat="server" style="background-color: red;">
                            <asp:LinkButton ID="lnkbtnTotalPoint" runat="server" Style="color: white; font-size: 12px;">0</asp:LinkButton>
                        </div>
                        <span id="Span15" runat="server" style="margin-top: 7px"><b>Total Units</b></span>
                        <div class="circle_Ring_1" id="Div10" runat="server" style="background-color: green;">
                            <asp:LinkButton ID="lnkbtnTotalUnit" runat="server" Style="color: white; font-size: 12px;">0</asp:LinkButton>
                        </div>

                    </td>

                </tr>
                <tr>
                    <td colspan="12">
                        <asp:Label ID="lblMessage" runat="server" Style="color: red; font: bold; font-size: large; font-family: 'Times New Roman'; animation: alternate-reverse;"></asp:Label>

                    </td>
                </tr>

                <tr style="display: none;">
                    <td colspan="7" style="text-align: center">
                        <asp:Label ID="lbl_ProcessIdleTime" runat="server" Text="DEPARTMENT IDLE TIME" Font-Bold="true" Style="text-align: center; color: darkgreen;"></asp:Label>
                    </td>
                    <td colspan="6" style="text-align: center">
                        <asp:Label ID="lblProcessTime" runat="server" Text="PROCESS IDLE TIME" Font-Bold="true" Style="text-align: center; color: darkgreen;"></asp:Label>
                    </td>
                </tr>
                <tr style="display: none;">
                    <td colspan="7" valign="top">

                        <telerik:RadGrid ID="grdDepartmentIdleTime" runat="server"
                            AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                            AllowSorting="false" AllowCustomPaging="false"
                            AllowPaging="false" OnItemCommand="grdDepartmentIdleTime_ItemCommand"
                            ShowFooter="false" ExportSettings-ExportOnlyData="true"
                            OnNeedDataSource="grdDepartmentIdleTime_NeedDataSource" OnPreRender="grdDepartmentIdleTime_PreRender"
                            Skin="PagesSkin" EnableEmbeddedSkins="false" Font-Names="Tahoma" Font-Size="11px"
                            PagerStyle-Visible="true" MasterTableView-NoMasterRecordsText="" MasterTableView-TableLayout="Auto"
                            MasterTableView-EditMode="InPlace" MasterTableView-HeaderStyle-HorizontalAlign="Center"
                            MasterTableView-HeaderStyle-VerticalAlign="Middle" Style="height: auto; width: auto;">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="false">
                                <Excel Format="Html" FileExtension="xls" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                GroupLoadMode="Client" ShowGroupFooter="true">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                            <ClientSettings ClientEvents-OnRowDblClick="RowDblClick">
                                <ClientEvents />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="true" />
                        </telerik:RadGrid>

                    </td>
                    <td colspan="6" valign="top">
                        <telerik:RadGrid ID="grdpProcessIdleTime" runat="server"
                            AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                            AllowSorting="false" AllowCustomPaging="false"
                            AllowPaging="false" OnItemCommand="grdpProcessIdleTime_ItemCommand"
                            ShowFooter="false" ExportSettings-ExportOnlyData="true"
                            OnNeedDataSource="grdpProcessIdleTime_NeedDataSource" OnPreRender="grdpProcessIdleTime_PreRender"
                            OnItemCreated="grdpProcessIdleTime_ItemCreated"
                            Skin="PagesSkin" EnableEmbeddedSkins="false" Font-Names="Tahoma" Font-Size="11px"
                            PagerStyle-Visible="true" MasterTableView-NoMasterRecordsText="" MasterTableView-TableLayout="Auto"
                            MasterTableView-EditMode="InPlace" MasterTableView-HeaderStyle-HorizontalAlign="Center"
                            MasterTableView-HeaderStyle-VerticalAlign="Middle" Style="height: auto; width: auto;">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="false">
                                <Excel Format="Html" FileExtension="xls" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                GroupLoadMode="Client" ShowGroupFooter="true">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                            <ClientSettings ClientEvents-OnRowDblClick="RowDblClick1">
                                <ClientEvents />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="true" />
                        </telerik:RadGrid>

                    </td>


                </tr>


                <tr>
                    <td rowspan="2" style="font-weight: bold; border: solid; border-color: #3b84aa; border-width: thin; background-color: green; color: white;" align="center">Total IN
                        <div id="Div8" runat="server">
                            <asp:LinkButton ID="lnkbtnIN" runat="server" Style="color: white; font-size: 25px;">0</asp:LinkButton>
                        </div>
                    </td>
                    <td colspan="13">

                        <telerik:RadGrid ID="grdInOutDashboardCases_1" runat="server" SkinID="Pages_Grid_Without_Height_DI"
                            TabIndex="-1" Height="80px" AllowMultiRowEdit="true" GridLines="Both"
                            OnNeedDataSource="grdInOutDashboardCases_1_NeedDataSource"
                            OnPreRender="grdInOutDashboardCases_1_PreRender">
                            <MasterTableView CommandItemDisplay="None">
                                <HeaderStyle CssClass="Myheader_IN" />
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Time"
                                        DataType="System.String" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center"
                                        ReadOnly="true" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Green" />

                                    <telerik:GridTemplateColumn UniqueName="00:00" HeaderText="00:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_24" runat="server" Text='<%# Eval("00:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="00:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="00:30" HeaderText="00:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_1" runat="server" Text='<%# Eval("00:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="00:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="01:00" HeaderText="01:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_2" runat="server" Text='<%# Eval("01:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="01:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="01:30" HeaderText="01:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_3" runat="server" Text='<%# Eval("01:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="01:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="02:00" HeaderText="02:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_4" runat="server" Text='<%# Eval("02:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="02:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="02:30" HeaderText="02:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_5" runat="server" Text='<%# Eval("02:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="02:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="03:00" HeaderText="03:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_6" runat="server" Text='<%# Eval("03:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="03:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="03:30" HeaderText="03:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_7" runat="server" Text='<%# Eval("03:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="03:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="04:00" HeaderText="04:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_8" runat="server" Text='<%# Eval("04:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="04:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="04:30" HeaderText="04:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_9" runat="server" Text='<%# Eval("04:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="04:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="05:00" HeaderText="05:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_10" runat="server" Text='<%# Eval("05:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="05:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="05:30" HeaderText="05:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_11" runat="server" Text='<%# Eval("05:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="05:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="06:00" HeaderText="06:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_12" runat="server" Text='<%# Eval("06:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="06:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="06:30" HeaderText="06:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_13" runat="server" Text='<%# Eval("06:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="06:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="07:00" HeaderText="07:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_14" runat="server" Text='<%# Eval("07:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="07:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="07:30" HeaderText="07:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_15" runat="server" Text='<%# Eval("07:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="07:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="08:00" HeaderText="08:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_16" runat="server" Text='<%# Eval("08:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="08:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="08:30" HeaderText="08:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_17" runat="server" Text='<%# Eval("08:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="08:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="09:00" HeaderText="09:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_18" runat="server" Text='<%# Eval("09:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="09:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="09:30" HeaderText="09:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_19" runat="server" Text='<%# Eval("09:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="09:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="10:00" HeaderText="10:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_20" runat="server" Text='<%# Eval("10:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="10:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="10:30" HeaderText="10:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_21" runat="server" Text='<%# Eval("10:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="10:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="11:00" HeaderText="11:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_22" runat="server" Text='<%# Eval("11:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="11:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="11:30" HeaderText="11:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_23" runat="server" Text='<%# Eval("11:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="11:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>


                </tr>
                <tr>
                    <td colspan="13">

                        <telerik:RadGrid ID="grdInOutDashboardCases_2" runat="server" SkinID="Pages_Grid_Without_Height_DI"
                            TabIndex="-1" Height="80px" AllowMultiRowEdit="true" GridLines="Both"
                            OnNeedDataSource="grdInOutDashboardCases_2_NeedDataSource"
                            OnPreRender="grdInOutDashboardCases_2_PreRender">
                            <MasterTableView CommandItemDisplay="None">
                                <HeaderStyle CssClass="Myheader_IN" />
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Time"
                                        DataType="System.String" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center"
                                        ReadOnly="true" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Green" />

                                    <telerik:GridTemplateColumn UniqueName="12:00" HeaderText="12:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_24" runat="server" Text='<%# Eval("12:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="12:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="12:30" HeaderText="12:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_1" runat="server" Text='<%# Eval("12:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="12:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="13:00" HeaderText="13:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_2" runat="server" Text='<%# Eval("13:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="13:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="13:30" HeaderText="13:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_3" runat="server" Text='<%# Eval("13:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="13:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="14:00" HeaderText="14:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_4" runat="server" Text='<%# Eval("14:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="14:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="14:30" HeaderText="14:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_5" runat="server" Text='<%# Eval("14:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="14:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="15:00" HeaderText="15:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_6" runat="server" Text='<%# Eval("15:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="15:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="15:30" HeaderText="15:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_7" runat="server" Text='<%# Eval("15:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="15:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="16:00" HeaderText="16:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_8" runat="server" Text='<%# Eval("16:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="16:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="16:30" HeaderText="16:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_9" runat="server" Text='<%# Eval("16:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="16:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="17:00" HeaderText="17:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_10" runat="server" Text='<%# Eval("17:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="17:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="17:30" HeaderText="17:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_11" runat="server" Text='<%# Eval("17:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="17:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="18:00" HeaderText="18:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_12" runat="server" Text='<%# Eval("18:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="18:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="18:30" HeaderText="18:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_13" runat="server" Text='<%# Eval("18:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="18:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="19:00" HeaderText="19:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_14" runat="server" Text='<%# Eval("19:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="19:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="19:30" HeaderText="19:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_15" runat="server" Text='<%# Eval("19:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="19:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="20:00" HeaderText="20:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_16" runat="server" Text='<%# Eval("20:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="20:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="20:30" HeaderText="20:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_17" runat="server" Text='<%# Eval("20:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="20:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="21:00" HeaderText="21:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_18" runat="server" Text='<%# Eval("21:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="21:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="21:30" HeaderText="21:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_19" runat="server" Text='<%# Eval("21:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="21:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="22:00" HeaderText="22:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_20" runat="server" Text='<%# Eval("22:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="22:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="22:30" HeaderText="22:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_21" runat="server" Text='<%# Eval("22:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="22:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="23:00" HeaderText="23:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_22" runat="server" Text='<%# Eval("23:00")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="23:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="23:30" HeaderText="23:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_23" runat="server" Text='<%# Eval("23:30")%>'
                                                OnClick="lnkbtnCases_IN_Click" ForeColor="Green" ToolTip="23:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>

                <tr>
                    <td rowspan="2" style="font-weight: bold; border: solid; border-color: #3b84aa; border-width: thin; background-color: red; color: white;" align="center">Total OUT
                       <div id="Div7" runat="server">
                           <asp:LinkButton ID="lnkbtnOUT" runat="server" Style="color: white; font-size: 25px;">0</asp:LinkButton>
                       </div>
                    </td>

                    <td colspan="13">
                        <telerik:RadGrid ID="grdInOutDashboardCases_3" runat="server" SkinID="Pages_Grid_Without_Height_DI"
                            TabIndex="-1" Height="80px" AllowMultiRowEdit="true" GridLines="Both"
                            OnNeedDataSource="grdInOutDashboardCases_3_NeedDataSource"
                            OnPreRender="grdInOutDashboardCases_3_PreRender">
                            <MasterTableView CommandItemDisplay="None">
                                <HeaderStyle CssClass="Myheader_OUT" />
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Time"
                                        DataType="System.String" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center"
                                        ReadOnly="true" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Red" />

                                    <telerik:GridTemplateColumn UniqueName="00:00" HeaderText="00:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_24" runat="server" Text='<%# Eval("00:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="00:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="00:30" HeaderText="00:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_1" runat="server" Text='<%# Eval("00:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="00:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="01:00" HeaderText="01:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_2" runat="server" Text='<%# Eval("01:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="01:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="01:30" HeaderText="01:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_3" runat="server" Text='<%# Eval("01:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="01:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="02:00" HeaderText="02:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_4" runat="server" Text='<%# Eval("02:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="02:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="02:30" HeaderText="02:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_5" runat="server" Text='<%# Eval("02:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="02:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="03:00" HeaderText="03:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_6" runat="server" Text='<%# Eval("03:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="03:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="03:30" HeaderText="03:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_7" runat="server" Text='<%# Eval("03:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="03:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="04:00" HeaderText="04:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_8" runat="server" Text='<%# Eval("04:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="04:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="04:30" HeaderText="04:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_9" runat="server" Text='<%# Eval("04:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="04:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="05:00" HeaderText="05:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_10" runat="server" Text='<%# Eval("05:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="05:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="05:30" HeaderText="05:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_11" runat="server" Text='<%# Eval("05:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="05:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="06:00" HeaderText="06:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_12" runat="server" Text='<%# Eval("06:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="06:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="06:30" HeaderText="06:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_13" runat="server" Text='<%# Eval("06:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="06:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="07:00" HeaderText="07:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_14" runat="server" Text='<%# Eval("07:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="07:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="07:30" HeaderText="07:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_15" runat="server" Text='<%# Eval("07:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="07:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="08:00" HeaderText="08:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_16" runat="server" Text='<%# Eval("08:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="08:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="08:30" HeaderText="08:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_17" runat="server" Text='<%# Eval("08:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="08:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="09:00" HeaderText="09:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_18" runat="server" Text='<%# Eval("09:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="09:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="09:30" HeaderText="09:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_19" runat="server" Text='<%# Eval("09:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="09:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="10:00" HeaderText="10:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_20" runat="server" Text='<%# Eval("10:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="10:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="10:30" HeaderText="10:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_21" runat="server" Text='<%# Eval("10:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="10:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="11:00" HeaderText="11:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_22" runat="server" Text='<%# Eval("11:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="11:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="11:30" HeaderText="11:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_23" runat="server" Text='<%# Eval("11:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="11:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>

                </tr>
                <tr>
                    <td colspan="13">
                        <telerik:RadGrid ID="grdInOutDashboardCases_4" runat="server" SkinID="Pages_Grid_Without_Height_DI"
                            TabIndex="-1" Height="80px" AllowMultiRowEdit="true" GridLines="Both"
                            OnNeedDataSource="grdInOutDashboardCases_4_NeedDataSource"
                            OnPreRender="grdInOutDashboardCases_4_PreRender">
                            <MasterTableView CommandItemDisplay="None">
                                <HeaderStyle CssClass="Myheader_OUT" />
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Time"
                                        DataType="System.String" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center"
                                        ReadOnly="true" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Red" />

                                    <telerik:GridTemplateColumn UniqueName="12:00" HeaderText="12:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_24" runat="server" Text='<%# Eval("12:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="12:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="12:30" HeaderText="12:30" HeaderStyle-VerticalAlign="Top"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-ForeColor="Green">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_1" runat="server" Text='<%# Eval("12:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="12:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="13:00" HeaderText="13:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_2" runat="server" Text='<%# Eval("13:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="13:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="13:30" HeaderText="13:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_3" runat="server" Text='<%# Eval("13:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="13:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="14:00" HeaderText="14:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_4" runat="server" Text='<%# Eval("14:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="14:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="14:30" HeaderText="14:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_5" runat="server" Text='<%# Eval("14:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="14:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="15:00" HeaderText="15:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_6" runat="server" Text='<%# Eval("15:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="15:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="15:30" HeaderText="15:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_7" runat="server" Text='<%# Eval("15:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="15:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="16:00" HeaderText="16:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_8" runat="server" Text='<%# Eval("16:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="16:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="16:30" HeaderText="16:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_9" runat="server" Text='<%# Eval("16:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="16:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="17:00" HeaderText="17:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_10" runat="server" Text='<%# Eval("17:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="17:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="17:30" HeaderText="17:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_11" runat="server" Text='<%# Eval("17:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="17:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="18:00" HeaderText="18:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_12" runat="server" Text='<%# Eval("18:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="18:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="18:30" HeaderText="18:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_13" runat="server" Text='<%# Eval("18:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="18:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="19:00" HeaderText="19:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_14" runat="server" Text='<%# Eval("19:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="19:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="19:30" HeaderText="19:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_15" runat="server" Text='<%# Eval("19:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="19:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="20:00" HeaderText="20:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_16" runat="server" Text='<%# Eval("20:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="20:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="20:30" HeaderText="20:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_17" runat="server" Text='<%# Eval("20:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="20:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="21:00" HeaderText="21:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_18" runat="server" Text='<%# Eval("21:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="21:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="21:30" HeaderText="21:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_19" runat="server" Text='<%# Eval("21:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="21:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="22:00" HeaderText="22:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_20" runat="server" Text='<%# Eval("22:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="22:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="22:30" HeaderText="22:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_21" runat="server" Text='<%# Eval("22:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="22:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="23:00" HeaderText="23:00" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_22" runat="server" Text='<%# Eval("23:00")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="23:00"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="23:30" HeaderText="23:30" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnCases_23" runat="server" Text='<%# Eval("23:30")%>'
                                                OnClick="lnkbtnCases_OUT_Click" ForeColor="Red" ToolTip="23:30"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>

                    <td colspan="14" valign="top">
                        <telerik:RadGrid ID="grdDeptInOutDashboard" runat="server" SkinID="Pages_Grid_Without_Height_DI"
                            TabIndex="-1" Height="300px" AllowMultiRowEdit="true"
                            AllowPaging="true" ExportSettings-ExportOnlyData="false"
                            AllowCustomPaging="false" PageSize="10"
                            OnPageIndexChanged="grdDeptInOutDashboard_PageIndexChanged"
                            OnNeedDataSource="grdDeptInOutDashboard_NeedDataSource"
                            OnPreRender="grdDeptInOutDashboard_PreRender"
                            OnItemCreated="grdDeptInOutDashboard_ItemCreated"
                            ExportSettings-IgnorePaging="true">
                            <ExportSettings FileName="Dashboard1">

                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Bottom">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Imp. No"
                                        HeaderStyle-Font-Bold="false" DataType="System.String" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center"
                                        ReadOnly="true" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black" />
                                    <telerik:GridBoundColumn DataField="Day" UniqueName="Day" HeaderText="Day" ItemStyle-ForeColor="Black"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="false"
                                        DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridDateTimeColumn DataField="Ageing" UniqueName="Ageing" HeaderStyle-Font-Bold="false" HeaderStyle-VerticalAlign="Top"
                                        HeaderText="hh:mm" ReadOnly="true" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                                        PickerType="TimePicker" ItemStyle-ForeColor="Black">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="Attempt" UniqueName="Attempt" HeaderText="Try" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" Visible="true" ItemStyle-ForeColor="Black" />
                                    <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                        HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                        HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                        PickerType="TimePicker" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="JobStage" UniqueName="JobStage" HeaderText="Stage"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                        DataType="System.String" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center"
                                        DataType="System.String" ReadOnly="true" Visible="false" ItemStyle-ForeColor="Black" />
                                    <telerik:GridBoundColumn DataField="AlternateNumber" UniqueName="AlternateNumber" HeaderText="Alt. No."
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Font-Bold="false"
                                        DataType="System.String" HeaderStyle-Width="70px" ReadOnly="true" Visible="false" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Bold="false" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" SortExpression="Product" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Design" UniqueName="Design" HeaderText="Design" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" SortExpression="Product" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="SelectedToothNumber" UniqueName="SelectedToothNumber" HeaderStyle-Font-Bold="false"
                                        HeaderText="Teeth No." ReadOnly="true" DataType="System.String" HeaderStyle-Width="70px" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-VerticalAlign="Top" />
                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="34px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <%--  <telerik:GridBoundColumn DataField="PStatus" UniqueName="PStatus" HeaderText="Process Status" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                        DataType="System.String" ReadOnly="true" />--%>

                                    <telerik:GridTemplateColumn UniqueName="PStatus" HeaderText="Last Progress Detail" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="250px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("PStatus")%>'
                                                OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>

                                            <asp:Label ID="lblProgress" runat="server" Text='<%# Eval("PStatus")%>' Visible="false"></asp:Label>

                                            <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                            <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                            <asp:HiddenField ID="TransactionNumber" runat="server" Value='<%# Eval("TransactionNumber")%>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>


                                    <telerik:GridBoundColumn DataField="RegDateTime" UniqueName="RegDateTime" HeaderText="IN Date Time" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="104px" ItemStyle-ForeColor="Black"
                                        DataType="System.String" ReadOnly="true" />

                                    <telerik:GridBoundColumn DataField="DoneBy" UniqueName="DoneBy" HeaderText="Done By" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="80px" ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="GivenBy" UniqueName="GivenBy" HeaderText="Given By" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="80px" ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="CDay" UniqueName="CDay" HeaderText="CDay" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Monday" UniqueName="Monday" HeaderText="Monday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Tuesday" UniqueName="Tuesday" HeaderText="Tuesday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Wednesday" UniqueName="Wednesday" HeaderText="Wednesday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Thursday" UniqueName="Thursday" HeaderText="Thursday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Friday" UniqueName="Friday" HeaderText="Friday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Saturday" UniqueName="Saturday" HeaderText="Saturday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Sunday" UniqueName="Sunday" HeaderText="Sunday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>



                                </Columns>
                            </MasterTableView>


                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>


        </asp:Panel>


        <telerik:RadToolTip ID="tltpINOUTDetails" Position="Center" Animation="None" runat="server" Modal="false"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1250px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Both">

            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblTime" runat="server" SkinID="lblMessage" Text="" Font-Bold="true"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdINOUTDetails" runat="server" SkinID="Pages_Grid_Without_Height_AutoResizeFalse"
                            TabIndex="-1" Width="250px" OnPageIndexChanged="grdINOUTDetails_PageIndexChanged"
                            OnNeedDataSource="grdINOUTDetails_NeedDataSource"
                            OnPreRender="grdINOUTDetails_PreRender"
                            OnExcelExportCellFormatting="grdINOUTDetails_ExcelExportCellFormatting"
                            ExportSettings-ExportOnlyData="false" OnItemCreated="grdINOUTDetails_ItemCreated">
                            <ExportSettings FileName="Dashboard">
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" GridLines="Both">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server" ExportOnlyData="false"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Imp. No"
                                        HeaderStyle-Font-Bold="false" DataType="System.String" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center"
                                        ReadOnly="true" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black" />
                                    <telerik:GridBoundColumn DataField="Day" UniqueName="Day" HeaderText="Day" ItemStyle-ForeColor="Black"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="false"
                                        DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridDateTimeColumn DataField="Ageing" UniqueName="Ageing" HeaderStyle-Font-Bold="false" HeaderStyle-VerticalAlign="Top"
                                        HeaderText="hh:mm" ReadOnly="true" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                                        PickerType="TimePicker" ItemStyle-ForeColor="Black">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="Attempt" UniqueName="Attempt" HeaderText="Try" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" Visible="true" ItemStyle-ForeColor="Black" />
                                    <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                        HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                        HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                        PickerType="TimePicker" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="JobStage" UniqueName="JobStage" HeaderText="Stage"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                        DataType="System.String" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center"
                                        DataType="System.String" ReadOnly="true" Visible="false" ItemStyle-ForeColor="Black" />
                                    <telerik:GridBoundColumn DataField="AlternateNumber" UniqueName="AlternateNumber" HeaderText="Alt. No."
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Font-Bold="false"
                                        DataType="System.String" HeaderStyle-Width="70px" ReadOnly="true" Visible="false" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Bold="false" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" SortExpression="Product" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Design" UniqueName="Design" HeaderText="Design" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" SortExpression="Product" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="SelectedToothNumber" UniqueName="SelectedToothNumber" HeaderStyle-Font-Bold="false"
                                        HeaderText="Teeth No." ReadOnly="true" DataType="System.String" HeaderStyle-Width="70px" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-VerticalAlign="Top" />
                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="34px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <%--  <telerik:GridBoundColumn DataField="PStatus" UniqueName="PStatus" HeaderText="Process Status" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                        DataType="System.String" ReadOnly="true" />--%>

                                    <telerik:GridTemplateColumn UniqueName="PStatus" HeaderText="Last Progress Detail" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="250px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("PStatus")%>'
                                                OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>

                                            <asp:Label ID="lblProgress" runat="server" Text='<%# Eval("PStatus")%>' Visible="false"></asp:Label>

                                            <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                            <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                            <asp:HiddenField ID="TransactionNumber" runat="server" Value='<%# Eval("TransactionNumber")%>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>


                                    <telerik:GridBoundColumn DataField="RegDateTime" UniqueName="RegDateTime" HeaderText="IN Date Time" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="104px" ItemStyle-ForeColor="Black"
                                        DataType="System.String" ReadOnly="true" />

                                    <telerik:GridBoundColumn DataField="DoneBy" UniqueName="DoneBy" HeaderText="Done By" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="80px" ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="GivenBy" UniqueName="GivenBy" HeaderText="Given By" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="80px" ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="CDay" UniqueName="CDay" HeaderText="CDay" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Monday" UniqueName="Monday" HeaderText="Monday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Tuesday" UniqueName="Tuesday" HeaderText="Tuesday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Wednesday" UniqueName="Wednesday" HeaderText="Wednesday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Thursday" UniqueName="Thursday" HeaderText="Thursday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Friday" UniqueName="Friday" HeaderText="Friday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Saturday" UniqueName="Saturday" HeaderText="Saturday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Sunday" UniqueName="Sunday" HeaderText="Sunday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>



                                </Columns>
                            </MasterTableView>


                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>


        <telerik:RadToolTip ID="tltpALL" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1200px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblHeader" runat="server" SkinID="lblMessage" Text="" Style="color: Red; font-family: Tahoma; font-size: 11px; font-weight: bold;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdall" runat="server" AutoGenerateColumns="true" Skin="Simple" OnItemCreated="grdall_ItemCreated"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="20px" OnColumnCreated="grdall_ColumnCreated"
                            GridLines="Both" ShowFooter="true" FooterStyle-Font-Bold="true" SkinID="Pages_Grid_Without_Height_Export">
                            <ExportSettings FileName="DEPARTMENT POINTS AND UNITS DETAIL">
                                <Excel FileExtension="xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnTotal" Style="display: none;" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnRedoCorrection" OnClick="btnRedoCorrection_Click" Style="display: none;" />
    </form>
</body>
</html>
