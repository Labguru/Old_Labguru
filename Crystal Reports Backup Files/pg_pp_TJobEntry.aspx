<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobEntry.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TJobEntry" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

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

        .rcbHeader ul,
        .rcbFooter ul,
        .rcbItem ul,
        .rcbHovered ul,
        .rcbDisabled ul {
            margin: 0;
            padding: 0;
            width: 100%;
            display: inline-block;
            list-style-type: none;
        }

        .exampleRadComboBox.RadComboBoxDropDown .rcbHeader {
            padding: 5px 27px 4px 7px;
        }

        /*.rcbScroll {
                overflow: scroll !important;
                overflow-x: hidden !important;
            }*/

        .col1,
        .col2 {
            margin: 0;
            padding: 0 5px 0 0;
            width: 30%;
            line-height: 14px;
            float: left;
        }
    </style>
    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">
        <script type="text/javascript">
            function TestSelection() {
                debugger;
                var RadGrid1 = $find("<%= grdProcessDetail.ClientID %>");
                var masterTable = RadGrid1.get_masterTableView();
                alert('dd');
            }

            function onlyDotsAndNumbers(txt, event) {
                var charCode = (event.which) ? event.which : event.keyCode
                if (charCode == 46) {
                    if (txt.value.indexOf(".") < 0)
                        return true;
                    else
                        return false;
                }

                if (txt.value.indexOf(".") > 0) {
                    var txtlen = txt.value.length;
                    var dotpos = txt.value.indexOf(".");
                    if ((txtlen - dotpos) > 2)
                        return false;
                }

                if (charCode > 31 && (charCode < 48 || charCode > 57))
                    return false;

                return true;
            }


            function FillDropDownTextValues(txt) {
                debugger;
                if (txt.id == 'cmbImplantDetail_i0_txtQuantity') {
                    var count = $('#cmbImplantDetail_DropDown input').length;
                    for (i = 1; i < count; i++) {
                        var txtID = 'cmbImplantDetail_i' + i + '_txtQuantity';
                        var txtQuantity = document.getElementById(txtID);
                        if (txtQuantity != null)
                            txtQuantity.value = txt.value;
                        else
                            break;
                    }
                }
            }

            function OnClientLoad(editor, args) {
                var style = editor.get_contentArea().style;
                style.fontFamily = 'Tahoma';
                style.fontSize = 13 + 'px';
                style.forColor = 'Red';
            }

        </script>
    </telerik:RadScriptBlock>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">


        <script type="text/javascript">

            var tabStrip;
            var tab;
            function ActivateTab(value) {
                tabStrip = $find("<%= rdtabJobEntryInformation.ClientID %>");
                rdMultipage = $find("<%= rdmulpageJobEntryInformation.ClientID %>");

                if (event.shiftKey == true) {
                    tab = tabStrip.findTabByValue(1);
                    tab.setSelectedIndex = 0;
                    tab._setHighlight;
                    tab.set_selected(true);
                    rdMultipage.set_selectedIndex(0);
                    // document.getElementById("txtOrganizationUnitCode").focus();

                }
                else {
                    var tab = tabStrip.findTabByValue(parseInt(value));
                }
                if (tab != null) {
                    tab.set_selected(true);
                    return true;
                }
            }

            function OpenFormForMultipleShade(varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varShadeGuideID, varTeethNumber, varProductID, varJobDesignID, varConfirmMsg) {
                if (confirm(varConfirmMsg)) {

                    var oWnd = radopen("pg_pp_TJobEntry_MultipleShades.aspx?SoftwareSubComponentID= " + varSoftwareSubComponentID + "&ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ShadeGuideID=" + varShadeGuideID + "&ToothNumberSequenceID=" + varTeethNumber + "&ProductID=" + varProductID + "&JobDesignID=" + varJobDesignID, "RadWindow1");
                    oWnd.Center();
                }
                else {
                    return false;
                }
            }

            function OpenFormForJobPreference(varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varTeethNumber, varProductID, varProductCode, varProduct, varJobDesignID, varJobDesignCode, varJobDesign, varCustomerID, varConfirmMsg) {

                if (confirm(varConfirmMsg)) {

                    var oWnd = radopen("pg_PP_TJobEntry_ToothPreferenceDetail.aspx?SoftwareSubComponentID= " + varSoftwareSubComponentID + "&ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&TeethNumber=" + varTeethNumber + "&ProductID=" + varProductID + "&ProductCode=" + varProductCode + "&Product=" + varProduct + "&JobDesignID=" + varJobDesignID + "&JobDesignCode=" + varJobDesignCode + "&JobDesign=" + varJobDesign + "&CustomerID=" + varCustomerID, "RadWindow1");
                    oWnd.Center();
                }
                else {
                    return false;
                }

            }


            //            function Open_ScanDocument(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID) {
            //                var oWnd = radopen("../General/pg_General_MScanClassDetailInformation.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID, "RadWindow1");
            //                oWnd.Center();
            //            }

            //function Open_ScanDocument(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varOrganizationUnitID) {
            //    var oWnd = radopen("../General/pg_General_MScanClassDetailInformation.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&OrganizationUnitID=" + varOrganizationUnitID, "RadWindow1");
            //    oWnd.Center();
            //}

            function Open_ScanDocument(varCode, varCallFromJobInquiry) {
                var oWnd = radopen("../LinkForms/pg_pp_TJobEntry_ScanDocuments.aspx?Code=" + varCode + "&CallFromJobInquiry=" + varCallFromJobInquiry, "RadWindow1");
                oWnd.Center();
            }

            function Open_SMSAndAlert() {
                var oWnd = radopen("../Pages/pg_pp_TJobEntry_SMSAndAlert.aspx", "RadWindow1");
                oWnd.Center();
            }

            function Open_ReminderForMaterial(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID) {
                var oWnd = radopen("../General/pg_General_Material_Info.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID, "RadWindow1");
                oWnd.Center();
            }

            function Open_ReasonAndComments(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varOrganizationUnitID) {
                var oWnd = radopen("pg_pp_TComments.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&OrganizationUnitID=" + varOrganizationUnitID, "RadWindow1");
                oWnd.Center();
            }

            function Open_ApplyCoupons(varCustomerID, varModuleID, varModuleReferenceID, varTransactionnumber, varModuleSoftwareSubComponentID, varOrganizationUnitID) {
                var oWnd = radopen("../ProductionPlanning1/pg_pp_TApplyCoupons.aspx?CustomerID=" + varCustomerID + "&JobEntryID=" + varModuleID + "&JobEntryReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&OrganizationUnitID=" + varOrganizationUnitID + "&Transactionnumber=" + varTransactionnumber, "RadWindow1");
                oWnd.Center();
            }

            function Open_SupplierWarrantInformation(varModuleID, varModuleReferenceID, varImpressionNo) {
                //var oWnd = radopen("../LinkForms/pg_pp_TJobEntry_ScanDocuments.aspx?Code=" + varCode + "&CallFromJobInquiry=" + varCallFromJobInquiry, "RadWindow1");
                var oWnd = radopen("../LinkForms/pg_pp_TJobEntry_SupplierWarrantyInformation.aspx?JobEntryID=" + varModuleID + "&JobEntryReferenceID=" + varModuleReferenceID + "&ImpressionNo=" + varImpressionNo, "RadWindow1");
                oWnd.Center();
            }
            function Open_JobCardPrint(varJobEntryID, varReferenceID, varJobEntryNo, varSource, varStepID) {
                //var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID, "RadWindow1");
                var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID + "&Source=" + varSource + "&StepID=" + varStepID, "RadWindow1");
                // oWnd.setSize(1500, 1500); 
                oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                oWnd.set_visibleTitlebar(true);
                oWnd.set_visibleStatusbar(false);
            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            // new code for stagewise case...
            function checkboxClicked(e, idFragment, radgrid) {
                debugger;
                //var grid = $find("<%=grdFreshStageInfo.ClientID %>");
                //grid.MasterTableView._element.cells[0].isDisabled = true
                var currentCheckBox = e.srcElement || e.target;
                var inputs = document.getElementsByTagName("input");
                for (var i = 0; i < inputs.length; i++) {
                    var input = inputs[i];
                    if (input.id == currentCheckBox.id)
                        continue;
                    if (input.id.indexOf(idFragment) < 0)
                        continue;
                    //clear out the rest of the checkboxes 
                    if (input.type && input.type == "checkbox" && input.disabled == true) {
                        input.checked = false;
                        // grid.MasterTableView._element.cells[input].isDisabled = true
                    }
                }
            }

            function OnClientClick() {
                var checking = false;
                debugger;
                var inputs = document.getElementsByTagName("input");
                for (var i = 0; i < inputs.length; i++) {
                    if (inputs[i].checked == true) {
                        checking = true;
                        break;
                    }

                }
                if (!checking) {
                    alert("Atleast one need to be selected");
                }
            }


            //            function OnClientLoad(editor, args) {
            //                
            //                var style = editor.get_contentArea().style;
            //                style.fontFamily = 'Tahoma';
            //                style.fontSize = 13 + 'px';
            //                style.forColor = 'Red';
            //               // alert(style.height);
            //                //style.height = '100px';

            //                var editor = $find("<= txtOtherInstructions.ClientID %>");
            //                // Getting the already set editor width
            //                var width = editor.get_element().style.width;
            //                // Using the setSize() method to resize the editor
            //                editor.setSize(width, "100px");
            //                // Setting the same size to the table element
            //                editor.get_mainTable().style.height = "50px";
            //            }

            function OnClientLoaded() {

            }

            //Keyboard Input allowed or not Checking
            function CheckScanner() {
                debugger;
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
                debugger;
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
                debugger;
                var key_Allow = getCookie("KeyBoard=KeyBoard");
                if (key_Allow != "") {
                    return key_Allow;
                } else {
                    return key_Allow;
                }
            }

            function Checked() {
                debugger;
                var grid = $find("<%= grdProcessDetail.ClientID %>");
                var masterTable = grid.get_masterTableView();

                for (var i = 0; i < masterTable.length; i++) {
                    var gridItemElement = masterTable.get_dataItems()[i].findElement("CheckBox");

                }
            }
            function BlockSpecialCharacter(evt) {
                debugger;
                evt = (evt) ? evt : window.event;
                var charCode = (evt.which) ? evt.which : evt.keyCode;
                if (charCode === 92 || charCode === 63 || charCode === 58 || charCode === 42 || charCode === 47 || charCode === 34 || charCode === 60 || charCode === 62 || charCode === 124) { //If you want allow back space than check it (charcode === 92 || charcode === 8)

                    return false;
                }
                else {
                    return true;
                }
            }



            function oncheckedChaned(sender, grdID) {
                debugger;
                var gridItemElement;
                var varClientID = "";
                var ID = sender;
                var varString = parseInt(sender == "" ? "0" : sender);
                var varJobDesignID = $('#hdfJobDesign').val();
                debugger;
                if (grdID == "grdTeethLeft") {

                    if (varString > 16) {
                        varClientID = (varString - 1).toString();
                    }
                    else {
                        varClientID = sender;
                    }
                    var grid = $find("<%= grdTeethLeft.ClientID %>");
                    var masterTable = grid.get_masterTableView();
                    var columns = masterTable.get_columns();
                    var gridShade = $find("<%= grdShadeLeft.ClientID %>");
                    var ShademasterTable = gridShade.get_masterTableView();
                    var Shadecolumns = ShademasterTable.get_columns();
                    gridItemElement = masterTable.get_dataItems()[0].findElement(ID);
                    var txtgridItemElement = ShademasterTable.get_dataItems()[1].findElement(varClientID);


                    if (gridItemElement.checked) {
                        txtgridItemElement.value = "A";
                    }
                    else if (!gridItemElement.checked) {
                        txtgridItemElement.value = "";
                    }
                }
                else if (grdID == "grdTeethRight") {

                    if (varString > 48) {
                        varClientID = ((varString - 1) - 16).toString();
                    }
                    else {
                        //varClientID = (varString - 16).toString();
                        varClientID = sender;
                    }

                    var grid = $find("<%= grdTeethRight.ClientID %>");
                    var masterTable = grid.get_masterTableView();
                    var columns = masterTable.get_columns();
                    var gridShade = $find("<%= grdShadeRight.ClientID %>");
                    var ShademasterTable = gridShade.get_masterTableView();
                    var Shadecolumns = ShademasterTable.get_columns();
                    gridItemElement = masterTable.get_dataItems()[0].findElement(ID);
                    var txtgridItemElement = ShademasterTable.get_dataItems()[1].findElement(varClientID);
                    if (gridItemElement.checked) {
                        txtgridItemElement.value = "A";
                    }
                    else if (!gridItemElement.checked) {
                        txtgridItemElement.value = "";
                    }
                }
            $.ajax({
                type: "POST",
                url: "pg_pp_TJobEntry.aspx/CheckboxForTeethPreferences",
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({
                    "ClientID": varClientID,
                    "Checked": gridItemElement.checked
                }),
                dataType: "json",
                success: function (data) {
                    debugger;
                },
                error: function (xhr, error, response) {
                    debugger;
                }
            });
        }

        //function SetPreFerenceGrid(id) {
        //    debugger;
        //    var Grid = $find(id);
        //    var Tableview = Grid.get_masterTableView();
        //    var Items = tableView.get_dataItems();

        //    for (var i = 0; i < item.length; i++) {
        //        var rowValues = items[i];
        //        var Textvalue = rowValues.findElement("txtJobDesignCode");
        //        var Hiddentext = rowValues.findElement("hdfJobDesign");
        //        Textvalue.value = "dfsd";
        //        Hiddentext.value = Textvalue.value
        //    }
        //}
        //
        </script>


        <script type="text/javascript" language="javascript">
            var isTimeSelected = false;
            function DateSelected(sender, args) {
                debugger;
                if (args._oldDate != null && (args._oldDate.getDate() != args._newDate.getDate())) {
                    args._newDate.setHours(0);
                    if (args._newDate.getHours() == 0) {
                        var timeNow = new Date();
                        sender.get_timeView().setTime(timeNow.getHours(), timeNow.getMinutes(), 0, 0);
                    }
                    else {
                        var _newDateTime = args._newDate;
                        sender.get_timeView().setTime(_newDateTime.getHours(), _newDateTime.getMinutes(), 0, 0);
                    }
                }
                else {
                    if (args._newDate.getHours() == 0) {
                        var timeNow = new Date();
                        var time = timeNow.getMinutes() - 30;
                        var Hour = 0;
                        if (time < 0) {
                            Hour = timeNow.getHours();
                        }
                        else {
                            Hour = timeNow.getHours() + 1;
                        }
                        if (Hour == 24) {
                            Hour = 23;
                        }
                        sender.get_timeView().setTime(Hour, 0, 0, 0);
                    }
                    else {
                        var _newDateTime = args._newDate;

                        var time = _newDateTime.getMinutes() - 30;
                        var Hour = 0;
                        if (time < 0) {
                            Hour = _newDateTime.getHours();
                        }
                        else {
                            Hour = _newDateTime.getHours() + 1;
                        }
                        if (Hour == 24) {
                            Hour = 23;
                        }
                        sender.get_timeView().setTime(Hour, 0, 0, 0);
                    }
                }

            }
        </script>
    </telerik:RadScriptBlock>
    <style type="text/css">
        #rblistGender td {
            vertical-align: top;
        }

            #rblistGender td label {
                vertical-align: bottom;
            }

        #tblPrepDesign {
            border-collapse: collapse;
        }

            #tblPrepDesign td {
                vertical-align: middle;
            }

        #tblTryIn {
            border-collapse: collapse;
        }

            #tblTryIn td {
                vertical-align: middle;
            }

        #tblEnclWithCase {
            border-collapse: collapse;
        }

            #tblEnclWithCase td {
                vertical-align: middle;
            }

        #tblEnclWithCase1 {
            border-collapse: collapse;
        }

            #tblEnclWithCase1 td {
                vertical-align: middle;
            }

        #tblStaining {
            border-collapse: collapse;
        }

            #tblStaining td {
                vertical-align: middle;
            }

        #tblOcclusalContact {
            border-collapse: collapse;
        }

            #tblOcclusalContact td {
                vertical-align: middle;
            }

        #tblNoOcclusalClr {
            border-collapse: collapse;
        }

            #tblNoOcclusalClr td {
                vertical-align: middle;
            }

        #tblContacts {
            border-collapse: collapse;
        }

            #tblContacts td {
                vertical-align: middle;
            }

        #tblCeramicMargin {
            border-collapse: collapse;
        }

            #tblCeramicMargin td {
                vertical-align: middle;
            }

        #tblPonticDesign {
            border-collapse: collapse;
        }

            #tblPonticDesign td {
                vertical-align: middle;
            }

        #tblCollarMetalDesign {
            border-collapse: collapse;
        }

            #tblCollarMetalDesign td {
                vertical-align: middle;
            }

        #tblSplInstructions {
            border-collapse: collapse;
        }

            #tblSplInstructions td {
                vertical-align: middle;
            }



        #tblImplants {
            border-collapse: collapse;
        }

            #tblImplants td {
                vertical-align: middle;
            }

        #tblRestorationType {
            border-collapse: collapse;
        }

            #tblRestorationType td {
                vertical-align: middle;
            }

        #tblMarginDepthForDI {
            border-collapse: collapse;
        }

            #tblMarginDepthForDI td {
                vertical-align: middle;
            }

        #tblMarginDepthForIndirectImp {
            border-collapse: collapse;
        }

            #tblMarginDepthForIndirectImp td {
                vertical-align: middle;
            }

        .SetLocation {
            background-color: #ddd;
            border: 1px solid black;
            color: black;
            text-align: center;
            transition: 0.3s;
        }

            .SetLocation:hover {
                background-color: #dbeaf0;
                color: black;
                box-shadow: 2px 4px #888888;
            }
    </style>
</head>
<body>
    <form id="frmTJobEntry" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethNumberFreshInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbAttention" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbApprovedBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbThirdPartylab" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbAttention" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAdd">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbAttention" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdTeethNumberFreshInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSharedRequiredID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfToothPreferenceDetailID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDefultProcessPlanID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUserCanChangeAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobDesignCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethNumberFreshInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCouponCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkIsProductChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtJobDesignCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobDesignCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProductCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSharedRequiredID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfToothPreferenceDetailID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDefultProcessPlanID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUserCanChangeAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="chkIsProductPriceChange" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecordTop">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionnumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblImpressionCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionnumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnImpressionCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbApprovedBy">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbApprovedBy" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbThirdPartylab">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbThirdPartylab" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdFreshStageInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTransactionnumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorRedoDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorRedoReasonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfLabRedoReasonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLabRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLabRedoDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnImpressionCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIsGroupCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPreferenceFeedBackID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSharedRequiredID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfToothPreferenceDetailID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnReferenceCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryInfo" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIsGroupCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPreferenceFeedBackID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSharedRequiredID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfToothPreferenceDetailID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnReferenceCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBranchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnBranchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDoctorCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOtherInstructions" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdTeethLeft">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdTeethRight">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdShadeLeft">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdShadeRight">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReferenceImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlShadeGuideInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkchargeRedoCase" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkFullAndFinal">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkFullAndFinal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblExpectedDeliveryDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpExpectedDeliveryDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTeethNumber_Input">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblImpressionCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbThirdPartylab" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtShadeGuideCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtShadeGuideCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShadeGuide" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfShadeGuide" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtParentCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtIncomingCourierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtIncomingCourierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCourierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIncomingCourierName" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBadReasonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBadReasonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBadReasonDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBadReason" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRedoReasonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRedoReason" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCorrectionReasonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCorrectionReasonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCorrectionReasonDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCorrectionReason" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkSelect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rbOther">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOther_1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkOthers">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOther_2" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkOtherOC">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOtherOC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkJig">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtkJig" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkBallTop">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBallTop" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkImpressionPostScrew">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpPostScrew" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkAnalog">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAnalog" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkGingivalMask">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtGingivalMask" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkAbutment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAbutment" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkSmallScrew">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSmallScrew" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnProcess">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnConfirm">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="Updatepanel3" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbJobTypeSoftwareSubComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCouponCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCouponCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkDoctorRedo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorRedo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkLabRedo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLabRedo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnLabRedoReason">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfLabRedoReasonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLabRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLabRedoDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDoctorRedoReason">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorRedoDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorRedoReasonID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtLabRedo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfLabRedoReasonID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLabRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLabRedoDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDoctorRedo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorRedoDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorRedoReasonID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbApprovedBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethNumberFreshInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobDesignCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDigitalDentist" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnsetLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkIsImplantCompany">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdImplantCaseDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdImplantCaseDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdImplantCaseDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkchargeRedoCase">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbchargeRedoCase" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDeliveryBoyEMPCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDeliveryBoyEMPID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMPCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMP" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDeliveryBoyEMP">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDeliveryBoyEMPID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMPCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMP" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRejectAndQuery_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpRejectAndQuery" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRejectAndQuery">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpRejectAndQuery" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSubmit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnApproveAndFPTUpload">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnApproveAndFPTUpload_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnRejectAndQuery_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnApproveAndFPTUpload_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="chkIsProductPriceChange">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTeethNumberFreshInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <asp:Panel ID="pnlMain" runat="server">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td></td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB ENTRY INFORMATION"></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center" valign="middle">
                        <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                        <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                        <img alt="" src="../Image/Pages_Screen_Help.gif" />
                    </td>
                </tr>
            </table>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious_Top" TabIndex="-1" runat="server" Text="<" CssClass="Operation_Button"
                                CommandName="Previous" OnClick="lnkbtnPrevious_Click"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecordTop" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                                DataType="System.Int32" AutoPostBack="true" OnTextChanged="txtRecordTop_TextChanged">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                            <asp:Label ID="Label3" Height="16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                                Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext_Top" runat="server" TabIndex="-1" Text=">" CssClass="Operation_Button"
                                CommandName="Next" OnClick="lnkbtnNext_Click"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo_Top" runat="server" TabIndex="-1" Text="Go" CssClass="Operation_Button"
                                CommandName="GoToRecord" OnClick="lnkbtnGo_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton_Top" runat="server">


                            <asp:Button ID="btnRejectAndQuery_Top" runat="server" Text="Reject and Query" CssClass="Operation_Button" Visible="false"
                                TabIndex="-1" Width="110px" CommandName="Save" OnClick="btnRejectAndQuery_Click" />

                            <asp:Button ID="btnApproveAndFPTUpload_Top" runat="server" Text="Approve and FPT upload" CssClass="Operation_Button" Visible="false"
                                TabIndex="-1" Width="140px" CommandName="Save" OnClick="btnApproveAndFPTUpload_Click" />

                            <asp:Button ID="btnOpen" runat="server" Text="Print" CssClass="Operation_Button"
                                TabIndex="-1" Width="45px" CommandName="Print RPT" OnClick="btnOpen_Click" ValidationGroup="SavingValidation" />
                            <asp:Button ID="Button1" runat="server" Text="Print" CssClass="Operation_Button"
                                Visible="false" TabIndex="-1" Width="45px" CommandName="Print RPT" OnClick="btnPrint1_Click"
                                ValidationGroup="SavingValidation" />

                            <asp:Button ID="btnPrintBarcode_top" runat="server" Text="Print Barcode" CssClass="Operation_Button"
                                Width="76px" CommandName="Print" OnClick="btnPrintBarcode_Click" ValidationGroup="SavingValidation" />

                            <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                                TabIndex="-1" Width="45px" CommandName="Print" OnClick="btnPrint_Click" ValidationGroup="SavingValidation"
                                Visible="false" />
                            <asp:Button ID="btnSave_Top" runat="server" Text="Save" TabIndex="-1" CssClass="Operation_Button"
                                Width="45px" CommandName="Save" OnClick="btnSave_Click" />
                            <asp:Button ID="btnSearch_Top" runat="server" Text="Search" TabIndex="-1" CssClass="Operation_Button"
                                Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClear_Top" runat="server" Text="Clear" TabIndex="-1" CssClass="Operation_Button"
                                Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                            <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" TabIndex="-1" CssClass="Operation_Button"
                                Width="45px" CommandName="Delete" OnClick="btnDelete_Click" />
                            <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                                Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>
                                <telerik:RadTabStrip ID="rdtabJobEntryInformation" runat="server" MultiPageID="rdmulpageJobEntryInformation"
                                    SelectedIndex="0" SkinID="Pages_RadTabStrip">
                                    <Tabs>
                                        <telerik:RadTab Text="Basic Information" PerTabScrolling="true" Target="_parent"
                                            Value="1" PageViewID="pgvBasicInformation" TabIndex="1">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Customer Information" Value="2" PageViewID="pgvCustomerInformation"
                                            TabIndex="15">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Preferences" Value="4" PageViewID="pgvInvoiceInformation"
                                            TabIndex="-1">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Other Instructions" Value="4" PageViewID="pgvOtherInstruction"
                                            TabIndex="-1">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Bad Impression and Reason" Value="5" PageViewID="pgvImpressionandReason"
                                            TabIndex="-1">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Courier Information" Value="3" PageViewID="pgvCourierInformation"
                                            TabIndex="-1">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Implant Information" Value="6" PageViewID="pgvImplantInformation"
                                            TabIndex="-1">
                                        </telerik:RadTab>
                                    </Tabs>
                                </telerik:RadTabStrip>
                                <telerik:RadMultiPage ID="rdmulpageJobEntryInformation" runat="server" SelectedIndex="0"
                                    Height="210px" SkinID="Pages_MultiPage">
                                    <telerik:RadPageView ID="pgvBasicInformation" runat="server" Selected="true">
                                        <div class="Control_Holder_Head">
                                            <div class="Control_Holder">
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
                                                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Organization unit" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                                                TabIndex="2" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode__TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnOrganizationUnitCode_Click" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                                                TabIndex="-1">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                                                        </td>
                                                        <td>

                                                            <asp:Label ID="lblReferenceImpressionNo" runat="server" Text="Old imp no."></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReferenceImpressionNo" runat="server"
                                                                TabIndex="3" ReadOnly="true" AutoPostBack="true" OnTextChanged="txtReferenceImpressionNo_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnReferenceImpressionNo" TabIndex="-1" Enabled="false" runat="server"
                                                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnReferenceImpressionNo_Click" Visible="false" />
                                                            <asp:HiddenField ID="hdfReferenceJobEntryID" runat="server" />
                                                            <asp:HiddenField ID="hdfReferenceJobEntryReferenceID" runat="server" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblJobType" runat="server" Text="Job type" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbJobTypeSoftwareSubComponent" SkinID="Pages_Combo" TabIndex="4"
                                                                runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbJobTypeSoftwareSubComponent_SelectedIndexChanged">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbNumberingType" HighlightTemplatedItems="true" SkinID="Pages_Combo"
                                                                TabIndex="5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged">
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
                                                            <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" TabIndex="-1"
                                                                SkinID="Pages_Text_ReadOnly">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblImpressionCode" runat="server" Text="Impression no." SkinID="RequiredAndUniqueField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTransactionnumber" runat="server" onkeypress="return BlockSpecialCharacter(event)"
                                                                AutoCompleteType="Disabled" TabIndex="6">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnImpressionCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnImpressionCode_Click" />
                                                            <asp:HiddenField ID="hdfImpressionID" runat="server" />
                                                            <asp:HiddenField ID="hdfCaseEntryNo" runat="server" />
                                                            <asp:HiddenField ID="hdfPreRxNo" runat="server" />
                                                            <asp:HiddenField ID="hdfIsCaseReceived" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblImpressionDate" runat="server" Text="Impression date" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpTransactiondate" runat="server"
                                                                TabIndex="7">
                                                            </telerik:RadDatePicker>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEntryDate" runat="server" TabIndex="8">
                                                            </telerik:RadDatePicker>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblReferenceJobNo" runat="server" Text="Alternate job no."></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReferenceEntryNo" runat="server"
                                                                TabIndex="9">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblShadeGuide" runat="server" Text="Shade guide" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtShadeGuideCode" runat="server"
                                                                TabIndex="10" AutoPostBack="true" OnTextChanged="txtShadeGuideCode_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnShadeGuideCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnShadeGuideCode_Click" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtShadeGuide"
                                                                runat="server">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfShadeGuide" runat="server" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblThirdPartylab" runat="server" Text="Third Party Lab"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbThirdPartylab" SkinID="Pages_Combo" TabIndex="10"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblLocation" runat="server" Text="Location" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>

                                                            <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo" TabIndex="16"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnsetLocation" runat="server" Text="Set Location" class="btn_TurGreen"
                                                                CommandName="Refresh" OnClick="btnsetLocation_Click" />
                                                        </td>
                                                        <td style="display: none;">
                                                            <asp:Label ID="lblStartDate" runat="server" Text="From Date"></asp:Label>
                                                        </td>
                                                        <td style="display: none;">
                                                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartDate" runat="server" TabIndex="11">
                                                            </telerik:RadDatePicker>
                                                        </td>
                                                        <td style="display: none;">
                                                            <asp:Label ID="lblEndDate" runat="server" Text="To Date"></asp:Label>
                                                        </td>
                                                        <td style="display: none;">
                                                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndDate" runat="server" TabIndex="12">
                                                            </telerik:RadDatePicker>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="Label11" runat="server" Text="Case Type" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>

                                                            <telerik:RadComboBox ID="cmbCaseType" SkinID="Pages_Combo" TabIndex="14" AutoPostBack="true" OnSelectedIndexChanged="cmbCaseType_SelectedIndexChanged"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td style="display: none;">
                                                            <asp:Label ID="Label10" runat="server" Text="Is Digital Case"></asp:Label>
                                                        </td>
                                                        <td style="display: none;">
                                                            <asp:CheckBox ID="chkIsDigitalCase" runat="server" TabIndex="13" AutoPostBack="true" OnCheckedChanged="chkIsDigitalCase_CheckedChanged" />
                                                        </td>


                                                        <td>
                                                            <asp:Label ID="LabelApprovedBy" runat="server" Text="Approved By (Aligner)"></asp:Label>
                                                        </td>
                                                        <td>

                                                            <telerik:RadComboBox ID="cmbApprovedBy" SkinID="Pages_Combo" TabIndex="14"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label23" runat="server" Text="Digital Dentist"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbDigitalDentist" SkinID="Pages_Combo" TabIndex="15"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblDeliveryBoyEMP" runat="server" Text="Delivery Boy"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDeliveryBoyEMPCode" runat="server"
                                                                OnTextChanged="txtDeliveryBoyEMPCode_TextChanged" AutoPostBack="true" TabIndex="19" Enabled="false"
                                                                AutoCompleteType="Disabled">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnDeliveryBoyEMP" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnDeliveryBoyEMP_Click" TabIndex="-1" Enabled="false" Visible="false" />
                                                            <asp:HiddenField ID="hdfDeliveryBoyEMPID" runat="server" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtDeliveryBoyEMP" runat="server" SkinID="Pages_Text_ReadOnly"
                                                                TabIndex="-1">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox ID="chkchargeRedoCase" runat="server" AutoPostBack="true" TabIndex="16" Text="No Warranty"
                                                                OnCheckedChanged="chkchargeRedoCase_CheckedChanged" Enabled="false" />
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbchargeRedoCase" SkinID="Pages_Combo" TabIndex="10" runat="server" Enabled="false">
                                                                <Items>
                                                                    <telerik:RadComboBoxItem Value="0" Text="" />
                                                                    <telerik:RadComboBoxItem Value="1" Text="50% Charge" />
                                                                    <telerik:RadComboBoxItem Value="2" Text="100% Charge" />
                                                                </Items>
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="pgvCustomerInformation" runat="server">
                                        <div class="Control_Holder_Head">
                                            <div class="Control_Holder">
                                                <table class="PanelTable" border="0">
                                                    <tr>
                                                        <td class="TD1"></td>
                                                        <td class="TD2"></td>
                                                        <td class="TD4"></td>
                                                        <td style="width: 8%" align="left"></td>
                                                        <td style="width: 16%" align="left"></td>
                                                        <td class="TD6"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblParentCustomerCode" runat="server" Text="Parent customer"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtParentCustomerCode" runat="server"
                                                                TabIndex="15" AutoPostBack="true" OnTextChanged="txtParentCustomerCode_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgParentCustomerCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgParentCustomerCode_Click" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtParentDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfParentCustomerID" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblPatient" runat="server" Text="Patient" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <span style="float: left; width: 100px;">
                                                                <telerik:RadTextBox SkinID="Pages_Text_Withoutwidth" Width="100px" ID="txtPatient" runat="server" TabIndex="16"
                                                                    AutoCompleteType="Disabled">
                                                                </telerik:RadTextBox></span>
                                                            <span style="float: right; width: 140px;">
                                                                <asp:RadioButtonList ID="rblistGender" runat="server" RepeatDirection="Horizontal">
                                                                    <asp:ListItem Value="M">M</asp:ListItem>
                                                                    <asp:ListItem Value="F">F</asp:ListItem>
                                                                </asp:RadioButtonList></span>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCustomerCode" runat="server" AutoPostBack="true"
                                                                OnTextChanged="txtCustomerCode_TextChanged" TabIndex="17">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgCustomerCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgCustomerCode_Click" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtCustomerDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblExpectedDeliveryDate" runat="server" Text="Exp. delivery date" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <span style="float: left; width: 120px;">
                                                                <telerik:RadDatePicker SkinID="Pages_DTP_WW" ID="dtpExpectedDeliveryDate" Width="120px"
                                                                    runat="server" TabIndex="18">
                                                                </telerik:RadDatePicker>
                                                            </span>

                                                            <span style="float: none; width:80px;">
                                                                <asp:Label ID="Label93" runat="server" Text="T:" SkinID="RequiredField"></asp:Label>
                                                            </span>
                                                            <span style="float: right; width: 100px;">
                                                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbTimePart" runat="server" TabIndex="18" Width="50px">
                                                                    <Items>
                                                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                                                        <telerik:RadComboBoxItem Value="4" Text="4 PM" />
                                                                        <telerik:RadComboBoxItem Value="8" Text="8 PM" />
                                                                    </Items>
                                                                </telerik:RadComboBox>
                                                            </span>

                                                            <telerik:RadDateTimePicker SkinID="Pages_DTP_DT_Mid" ID="dtpExpectedDeliveryDate1"
                                                                runat="server" TabIndex="18" Visible="false">
                                                                <ClientEvents OnDateSelected="DateSelected" />
                                                            </telerik:RadDateTimePicker>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblReferenceCustomer" runat="server" Text="Ref. customer" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReferenceCustomerCode" runat="server"
                                                                AutoPostBack="true" OnTextChanged="txtReferenceCustomerCode_TextChanged" TabIndex="19">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnReferenceCustomer" TabIndex="-1" Enabled="false" runat="server"
                                                                ImageUrl="../Image/Component_Search.png" OnClick="imgReferenceCustomer_Click" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtReferenceCustomer" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfReferenceCustomerID" runat="server" />
                                                            <asp:HiddenField ID="hdfIsGroupCustomer" runat="server" />
                                                            <asp:HiddenField ID="hdfPreferenceFeedBackID" runat="server" />
                                                        </td>
                                                        <%--<td>
                                                            <asp:Label ID="lblEmergency" Text="Urgent Case" runat="server"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox ID="chkRepeatJob" runat="server" TabIndex="17" />
                                                        </td>--%>
                                                        <td>
                                                            <asp:RadioButton ID="rbUrgentCase" runat="server" Text="Urgent Case" GroupName="Urgent"></asp:RadioButton>
                                                            <asp:RadioButton ID="rbOneDyRus" runat="server" Text="One Day Rush" GroupName="Urgent"></asp:RadioButton>
                                                        </td>
                                                        <td>
                                                            <asp:RadioButton ID="rbTwoDyRus" runat="server" Text="Two Day Rush" GroupName="Urgent"></asp:RadioButton>
                                                            <asp:RadioButton ID="rbOnedayExtra" runat="server" Text="One Day Extra" GroupName="Urgent"></asp:RadioButton>
                                                            <asp:RadioButton ID="rbNone" runat="server" Text="None" GroupName="Urgent"></asp:RadioButton></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblBranch" runat="server" Text="Office" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtBranchCode" runat="server" TabIndex="20"
                                                                AutoPostBack="true" OnTextChanged="txtBranchCode_TextChange">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnBranchCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnBranchCode_click" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtBranch" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfBranchID" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblDoctor" runat="server" Text="Doctor" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDoctorCode" runat="server" AutoPostBack="true"
                                                                OnTextChanged="txtDoctorCode_TextChange" TabIndex="21">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfDoctorID" runat="server" />
                                                            <asp:ImageButton ID="imgbtnDoctor" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnDoctor_click" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="pgvInvoiceInformation" runat="server">
                                        <div class="Control_Holder_Head">
                                            <div class="Control_Holder" style="padding: 2px;">
                                                <asp:Panel ID="pnlOtherInfo" runat="server" ScrollBars="Horizontal">
                                                    <table border="0">
                                                        <tr>
                                                            <td valign="top">
                                                                <table border="0" id="tblPrepDesign" style="width: 140px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblPredesign" runat="server" Text="Prep Design" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkShoulder" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label4" runat="server" Text="Shoulder"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkGumsMargin" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label46" runat="server" Text="Gums Margin"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkDeepMargin" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label52" runat="server" Text="Deep Margin"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkDeepChamfer" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label5" runat="server" Text="Deep Chamfer"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkLightChamfer" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label6" runat="server" Text="Light Chamfer"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkSWBevel" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label7" runat="server" Text="Shoulder with Bevel"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkFeather" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label8" runat="server" Text="Feather Edge"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkChamfer" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label12" runat="server" Text="Chamfer"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                </table>
                                                            </td>
                                                            <td valign="top" style="display: none;">
                                                                <table border="0" style="vertical-align: top; width: 115px;" id="tblTryIn">
                                                                    <tr valign="top">
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label2" runat="server" Text="Try-In" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td>
                                                                            <asp:RadioButton ID="rdTrayIn" runat="server" Text="Metal Try (MT)" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged" GroupName="group"></asp:RadioButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td>
                                                                            <asp:RadioButton ID="rbBisqueBake" runat="server" Text="Bisque Try (BT)" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged" GroupName="group"></asp:RadioButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td>
                                                                            <asp:RadioButton ID="rbCopingTryIn" runat="server" Text="Coping Try-In" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged" GroupName="group"></asp:RadioButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td>
                                                                            <asp:RadioButton ID="rbPMMATryIn" runat="server" Text="PMMA Try-In" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged" GroupName="group"></asp:RadioButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td>
                                                                            <asp:RadioButton ID="rbFinal" runat="server" Text="Final" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged" GroupName="group"></asp:RadioButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td>
                                                                            <asp:RadioButton ID="rbSettingTry" runat="server" Text="Setting Try" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged" GroupName="group"></asp:RadioButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td>
                                                                            <asp:RadioButton ID="rbDesignCPD" runat="server" Text="Design CPD" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged" GroupName="group"></asp:RadioButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="top">
                                                                        <td>
                                                                            <asp:RadioButton ID="rbJIGGtry" runat="server" Text="JIGG try" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged" GroupName="group"></asp:RadioButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:RadioButton ID="rbOther" runat="server" Text="Others" GroupName="group" AutoPostBack="true" OnCheckedChanged="rbFinal_CheckedChanged"></asp:RadioButton>
                                                                            <telerik:RadTextBox SkinID="Pages_Text_WithoutWidth" ID="txtOther_1" Width="30px"
                                                                                Visible="false" runat="server" TabIndex="-1">
                                                                            </telerik:RadTextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblEnclWithCase" style="width: 175px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label13" runat="server" Text="Enclosed With Case(Part I)" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblImpression" runat="server" Text="Imp."></asp:Label>
                                                                            <asp:CheckBox ID="chkImpressionUL" runat="server" Text="U" />
                                                                            <asp:CheckBox ID="chkImpressionLower" runat="server" Text="L" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label16" runat="server" Text="Models"></asp:Label>
                                                                            <asp:CheckBox ID="chkModelsUL" runat="server" Text="U" />
                                                                            <asp:CheckBox ID="chkModelsLower" runat="server" Text="L" />
                                                                        </td>

                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkFullArch" runat="server" AutoPostBack="true" OnCheckedChanged="chkFullArch_CheckedChanged" />

                                                                            <asp:Label ID="Label88" runat="server" Text="Full Arch Imp."></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtFullArch" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>

                                                                        <td>
                                                                            <asp:CheckBox ID="chkHalfArch" runat="server" AutoPostBack="true" OnCheckedChanged="chkHalfArch_CheckedChanged" />

                                                                            <asp:Label ID="Label87" runat="server" Text="Half Arch Imp."></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtHalfArch" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkBite" runat="server" />

                                                                            <asp:Label ID="Label15" runat="server" Text="Bite"></asp:Label>

                                                                            <telerik:RadColorPicker runat="server" ID="cpTT" ShowIcon="true" Preset="Standard" Visible="false"
                                                                                NoColorText="" PaletteModes="HSV" />

                                                                            <asp:CheckBox ID="chkStudyModel" runat="server" />

                                                                            <asp:Label ID="Label59" runat="server" Text="Study Model"></asp:Label>

                                                                            <asp:CheckBox ID="chkPD" runat="server" />

                                                                            <asp:Label ID="Label60" runat="server" Text="PD"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkTTFullArch" runat="server" AutoPostBack="true" OnCheckedChanged="chkTTFullArch_CheckedChanged" />
                                                                            <asp:Label ID="Label90" runat="server" Text="Triple Tray Full Arch Imp."></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtTTFullArch" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkTTHalfArch" runat="server" AutoPostBack="true" OnCheckedChanged="chkTTHalfArch_CheckedChanged" />
                                                                            <asp:Label ID="Label65" runat="server" Text="Triple Tray Half Arch Imp."></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtTTHalfArch" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkArticulator" runat="server" AutoPostBack="true" OnCheckedChanged="chkArticulator_CheckedChanged" />

                                                                            <asp:Label ID="Label9" runat="server" Text="Articulator"></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtArticulator" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>

                                                            <td valign="top">
                                                                <table border="0" id="tblEnclWithCase1" style="width: 170px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label24" runat="server" Text="Enclosed With Case(Part II)" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <em>
                                                                                <asp:Label ID="Label17" runat="server" Text="Photos"></asp:Label></em>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkPhotos" runat="server" Text="In WhatsApp" />
                                                                            <asp:CheckBox ID="chkPhotos_Email" runat="server" Text="In Email" />
                                                                            <asp:CheckBox ID="chkPhotos_Case" runat="server" Text="In Case" />
                                                                            <asp:CheckBox ID="chkPhotos_Rx" runat="server" Text="In Rx Copy" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkOthers" runat="server" AutoPostBack="true" OnCheckedChanged="chkOthers_CheckChanged" />

                                                                            <asp:Label ID="Label18" runat="server" Text="Others"></asp:Label>
                                                                            <telerik:RadTextBox SkinID="Pages_Text_WithoutWidth" ID="txtOther_2" Visible="false"
                                                                                Width="30px" runat="server" TabIndex="-1">
                                                                            </telerik:RadTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkAlginateImpression" runat="server" Text="Alginate Impression" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblStaining" style="width: 100px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label25" runat="server" Text="Staining" SkinID="RequiredField"> </asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkLight" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblLight" runat="server" Text="Light"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkMedium" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label26" runat="server" Text="Medium"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkHeavy" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label27" runat="server" Text="No Staining"></asp:Label>
                                                                            <%--Heavy Rename No Staining--%>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkDark" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label39" runat="server" Text="Dark"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkStainingPan" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label40" runat="server" Text="Staining - Pan"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkTobacco" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label44" runat="server" Text="Tobacco"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkFlorocis" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label45" runat="server" Text="Florocis"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblOcclusalContact" style="width: 100px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label30" runat="server" Text="Occlusal Contact" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkFollRelief" runat="server" />

                                                                            <asp:Label ID="lblFollRelief" runat="server" Text="Low bite"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkPositiveContact" runat="server" />

                                                                            <asp:Label ID="Label31" runat="server" Text="Close bite"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkOtherOC" runat="server" AutoPostBack="true" OnCheckedChanged="chkOtherOC_CheckChanged" />

                                                                            <asp:Label ID="Label14" runat="server" Text="Others"></asp:Label>
                                                                            <telerik:RadTextBox SkinID="Pages_Text_WithoutWidth" ID="txtOtherOC" Visible="false"
                                                                                Width="30px" runat="server" TabIndex="-1">
                                                                            </telerik:RadTextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblNoOcclusalClr" style="width: 140px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label19" runat="server" Text="If No Occlusal clearance" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkMetalOcculusal" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label20" runat="server" Text="Metal Occlusal"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkReductionCoping" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label21" runat="server" Text="Reduction Coping"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkAdjustOpposing" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label22" runat="server" Text="Adjust Opposing"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkMetalIsland" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label58" runat="server" Text="Metal Island"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblContacts" style="width: 150px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label35" runat="server" Text="Contacts and Embrasures" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left">
                                                                            <asp:CheckBox ID="chkBroad" runat="server" />
                                                                        </td>
                                                                        <td align="left">
                                                                            <asp:Label ID="Label36" runat="server" Text="Broad"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left">
                                                                            <asp:CheckBox ID="chkLight_CE" runat="server" />
                                                                        </td>
                                                                        <td align="left">
                                                                            <asp:Label ID="Label37" runat="server" Text="Light"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left">
                                                                            <asp:CheckBox ID="chkTight" runat="server" />
                                                                        </td>
                                                                        <td align="left">
                                                                            <asp:Label ID="Label38" runat="server" Text="Tight"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkCloseEmbrasure" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblCloseEmbrasure" Text="Close Embrasures" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkDiastema" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label28" Text="Diastema - Close Mesial" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkCloseDistal" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label29" Text="Close Distal" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkNoHighPoint" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label85" Text="No High Point" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblCeramicMargin" style="width: 115px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label41" runat="server" Text="Ceramic Margin" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkFacial" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label42" runat="server" Text="Facial 180"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkAllAround" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label43" runat="server" Text="All Around 360"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblPonticDesign" style="width: 115px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label47" runat="server" Text="Pontic Design" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkModifiedRidge" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label48" runat="server" Text="Modified Ridge"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkFullRidge" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label49" runat="server" Text="Full Ridge"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkSanitary" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label50" runat="server" Text="Sanitary (Hygienic)"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkOvate" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label51" runat="server" Text="Ovate"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkBullet" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label32" runat="server" Text="Bullet"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblCollarMetalDesign" style="width: 140px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label53" runat="server" Text="Collar and Metal Design" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkNoMetalCollar" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label54" runat="server" Text="No Metal Collar"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkMetalLingualCollar" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label55" runat="server" Text="Metal Lingual Collar"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkMetalCollar" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label56" runat="server" Text="360 Metal Collar"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkMetalocclusalLingual" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label57" runat="server" Text="Metal occlusal/Lingual"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chk180MetalCollar" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label33" runat="server" Text="180 Metal Collar"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkPointMetalCollar" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label34" runat="server" Text="Point Metal Collar"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblSplInstructions" style="width: 155px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label61" runat="server" Text="Special Instructions" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkShoulderPorcelain" runat="server" />

                                                                            <asp:Label ID="Label62" runat="server" Text="Shoulder Porcelain"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkPinkPorcelain" runat="server" />

                                                                            <asp:Label ID="Label63" runat="server" Text="Pink Porcelain"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <em>
                                                                                <asp:Label ID="Label64" runat="server" Text="Bite Raise"></asp:Label></em>
                                                                        </td>

                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkBiteRase5MM" runat="server" Text="5 MM" />
                                                                            <asp:CheckBox ID="chkBiteRase6MM" runat="server" Text="6 MM" />
                                                                            <asp:CheckBox ID="chkBiteRase7MM" runat="server" Text="7 MM" />
                                                                        </td>

                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblImplants" style="width: 125px;">
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <asp:Label ID="Label66" runat="server" Text="Implant" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <asp:CheckBox ID="chkJig" runat="server" AutoPostBack="true" OnCheckedChanged="chkJig_CheckedChanged" />

                                                                            <asp:Label ID="Label67" runat="server" Text="Jig"></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtJig" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <asp:CheckBox ID="chkBallTop" runat="server" AutoPostBack="true" OnCheckedChanged="chkBallTop_CheckedChanged" />

                                                                            <asp:Label ID="Label68" runat="server" Text="Ball Top"></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtBallTop" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <asp:CheckBox ID="chkImpressionPostScrew" runat="server" AutoPostBack="true" OnCheckedChanged="chkImpressionPostScrew_CheckedChanged" />

                                                                            <asp:Label ID="Label70" runat="server" Text="Imp. Post & Screw"></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtImpPostScrew" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <asp:CheckBox ID="chkAnalog" runat="server" AutoPostBack="true" OnCheckedChanged="chkAnalog_CheckedChanged" />

                                                                            <asp:Label ID="Label69" runat="server" Text="Analog"></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtAnalog" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <asp:CheckBox ID="chkGingivalMask" runat="server" AutoPostBack="true" OnCheckedChanged="chkGingivalMask_CheckedChanged" />

                                                                            <asp:Label ID="Label71" runat="server" Text="Gingival Mask"></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtGingivalMask" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <asp:CheckBox ID="chkAbutment" runat="server" AutoPostBack="true" OnCheckedChanged="chkAbutment_CheckedChanged" />

                                                                            <asp:Label ID="Label72" runat="server" Text="Abutment"></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtAbutment" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="3">
                                                                            <asp:CheckBox ID="chkSmallScrew" runat="server" AutoPostBack="true" OnCheckedChanged="chkSmallScrew_CheckedChanged" />

                                                                            <asp:Label ID="Label86" runat="server" Text="Small Screw"></asp:Label>
                                                                            <telerik:RadNumericTextBox ID="txtSmallScrew" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblRestorationType" style="width: 150px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label73" runat="server" Text="Restoration Type" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkCementRetained" runat="server" />

                                                                            <asp:Label ID="Label74" runat="server" Text="Cement-Retained"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkScrewRetained" runat="server" />

                                                                            <asp:Label ID="Label75" runat="server" Text="Screw-Retained"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkCRWithScrewAccessHole" runat="server" />

                                                                            <asp:Label ID="Label76" runat="server" Text="Cement-Retained With Screw Access hole"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblMarginDepthForDI" style="width: 150px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label77" runat="server" Text="Margin Depth For Direct Imp." SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkAbutmentFinishLine" runat="server" />

                                                                            <asp:Label ID="Label78" runat="server" Text="Abutment Finish Line"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:CheckBox ID="chkGingivalFinishLine" runat="server" />

                                                                            <asp:Label ID="Label79" runat="server" Text="Gingival Finish Line"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblMarginDepthForIndirectImp" style="width: 150px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label80" runat="server" Text="Margin Depth For Indirect Imp." SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkSupragingival" runat="server" />

                                                                            <asp:Label ID="Label81" runat="server" Text="Supragingival"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>

                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkdot5mmSubgingival" runat="server" />

                                                                            <asp:Label ID="Label82" runat="server" Text="0.5mm subgingival"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkEquigingival" runat="server" />

                                                                            <asp:Label ID="Label83" runat="server" Text="Equigingival"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>

                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chk1mmSubgingival" runat="server" />

                                                                            <asp:Label ID="Label84" runat="server" Text="1mm subgingival"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="pgvOtherInstruction" runat="server">
                                        <div class="Control_Holder_Head">
                                            <div class="Control_Holder">
                                                <table class="PanelTable" border="0">
                                                    <tr>
                                                        <td class="TD1"></td>
                                                        <td class="TD2"></td>
                                                        <td class="TD3"></td>
                                                        <td class="TD4"></td>
                                                        <td class="TD5"></td>
                                                        <td class="TD6"></td>
                                                    </tr>
                                                    <div>
                                                        <br />
                                                        &nbsp;&nbsp;&nbsp;
                                                             <telerik:RadTextBox SkinID="Pages_Text" ID="txtOtherInstructions" runat="server" TabIndex="-1" TextMode="MultiLine" Rows="9">
                                                             </telerik:RadTextBox>

                                                    </div>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblAttention" runat="server" Text="Attention"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbAttention" runat="server" TabIndex="10">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                </table>

                                            </div>
                                        </div>
                                        <%-- <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="txtOtherInstructions"
                                        AutoResizeHeight="true" TabIndex="2" BorderColor="Blue" Width="1230px" BackColor="#dbeaf0"
                                        ForeColor="Red" EditModes="Design">
                                    </telerik:RadEditor>--%>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="pgvImpressionandReason" runat="server">
                                        <div class="Control_Holder_Head">
                                            <div class="Control_Holder">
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
                                                            <asp:Label ID="lblBadImpression" runat="server" Text="Bad impression"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox ID="chkBadImpression" runat="server" AutoPostBack="true" TabIndex="26"
                                                                OnCheckedChanged="chkBadImpression_CheckChanged" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblBadReasonCode" runat="server" Text="Bad imp. reason "></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtBadReasonCode" runat="server"
                                                                ReadOnly="true" TabIndex="27" AutoPostBack="true" OnTextChanged="txtBadReasonCode_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnBadReasonCode" TabIndex="-1" Enabled="false" runat="server"
                                                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnBadReasonCode_Click" />
                                                            <asp:HiddenField ID="hdfBadReason" runat="server" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtBadReasonDescription"
                                                                runat="server">
                                                            </telerik:RadTextBox>
                                                        </td>

                                                        <td>
                                                            <asp:Label ID="Label89" runat="server" Text="Type of Impression."></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox ID="chkRubberBase" runat="server" Enabled="false" />
                                                            <asp:Label ID="Label91" runat="server" Text="Rubber Base" Enabled="false"></asp:Label>
                                                            <%--</td>
                                                        <td>--%>
                                                            <asp:CheckBox ID="chkAlginate" runat="server" Enabled="false" />
                                                            <asp:Label ID="lblAlginate" runat="server" Text="Alginate" Enabled="false"></asp:Label>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblRedoReasonCode" runat="server" Text="Redo reason"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtRedoReasonCode" runat="server"
                                                                ReadOnly="true" TabIndex="28" AutoPostBack="true" OnTextChanged="txtRedoReasonCode_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnRedoReasonCode" TabIndex="-1" runat="server" Enabled="false"
                                                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnRedoReasonCode_Click" />
                                                            <asp:HiddenField ID="hdfRedoReason" runat="server" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtRedoReasonDescription"
                                                                runat="server">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblRedoAttempt" runat="server" Text="Redo Attempt "></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbRedoAttempt" SkinID="Pages_Combo" TabIndex="28" Enabled="false"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblCorrectionReason" runat="server" Text="Correction reason"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCorrectionReasonCode" runat="server"
                                                                ReadOnly="true" TabIndex="29" AutoPostBack="true" OnTextChanged="txtCorrectionReasonCode_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnCorrectionReasonCode" TabIndex="-1" Enabled="false" runat="server"
                                                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnCorrectionReasonCode_Click" />
                                                            <asp:HiddenField ID="hdfCorrectionReason" runat="server" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtCorrectionReasonDescription"
                                                                runat="server">
                                                            </telerik:RadTextBox>
                                                        </td>



                                                        <td>
                                                            <asp:Label ID="lblCorrectionType" runat="server" Text="Correction Type"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbCorrectionType" SkinID="Pages_Combo" TabIndex="28" Enabled="false"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblLabRedo" runat="server" Text="Lab Redo"></asp:Label>
                                                            <%--</td>
                                                        <td>--%>
                                                            <asp:CheckBox ID="chkLabRedo" runat="server" AutoPostBack="true" TabIndex="26" Enabled="false"
                                                                OnCheckedChanged="chkLabRedo_CheckChanged" />
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtLabRedo" runat="server"
                                                                ReadOnly="true" TabIndex="28" AutoPostBack="true" OnTextChanged="txtLabRedo_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnLabRedoReason" TabIndex="-1" runat="server" Enabled="false"
                                                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnLabRedoReason_Click" />
                                                            <asp:HiddenField ID="hdfLabRedoReasonID" runat="server" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtLabRedoDescription"
                                                                runat="server">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblDoctorRedo" runat="server" Text="Doctor Redo"></asp:Label>
                                                            <%--</td>
                                                        <td>--%>
                                                            <asp:CheckBox ID="chkDoctorRedo" runat="server" AutoPostBack="true" TabIndex="26"
                                                                OnCheckedChanged="chkDoctorRedo_CheckChanged" Enabled="false" />
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDoctorRedo" runat="server"
                                                                ReadOnly="true" TabIndex="28" AutoPostBack="true" OnTextChanged="txtDoctorRedo_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnDoctorRedoReason" TabIndex="-1" runat="server" Enabled="false"
                                                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnDoctorRedoReason_Click" />
                                                            <asp:HiddenField ID="hdfDoctorRedoReasonID" runat="server" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtDoctorRedoDescription"
                                                                runat="server">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="pgvCourierInformation" runat="server">
                                        <div class="Control_Holder_Head">
                                            <div class="Control_Holder">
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
                                                            <asp:Label ID="lblIncomingCourierCode" runat="server" Text="Incoming courier"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtIncomingCourierCode" runat="server"
                                                                AutoPostBack="true" OnTextChanged="txtIncomingCourierCode_TextChanged" TabIndex="21">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnIncomingCourierCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnIncomingCourierCode_Click" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtIncomingCourierName" runat="server" SkinID="Pages_Text_ReadOnly"
                                                                TabIndex="-1">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfCourierID" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblIncomingCourierAWBNo" runat="server" Text="Incoming AWB no."></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtIncomingCourierAWBNo" runat="server"
                                                                TabIndex="22">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblOutgoingCourierCode" runat="server" Text="Outgoing courier"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_Mid" ID="txtOutgoingCourierCode"
                                                                runat="server">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnOutgoingCourierCode" TabIndex="-1" Visible="false" runat="server"
                                                                ImageUrl="../Image/Component_Search.png" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtOutgoingCourierName" SkinID="Pages_Text_ReadOnly" runat="server"
                                                                TabIndex="-1">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfOutgoingCourierID" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblOutgoingCourierAWBNo" runat="server" Text="Outgoing AWB no."></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_Mid" ID="txtOutgoingCourierAWBNo"
                                                                runat="server">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblOutgoingDate" runat="server" Text="Outgoing date"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_Mid" ID="txtOutgoingDate" runat="server">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                        <td valign="top">
                                                            <asp:Label ID="lblRemarks" runat="server" Text="Remarks"></asp:Label>
                                                        </td>
                                                        <td colspan="3">
                                                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtRemarks" runat="server" TabIndex="23">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="pgvImplantInformation" runat="server">
                                        <div class="Control_Holder_Head">
                                            <div class="Control_Holder">
                                                <table class="PanelTable" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkIsImplantCompany" runat="server" AutoPostBack="true"
                                                                OnCheckedChanged="chkIsImplantCase_CheckedChanged" Text="Is Implant Case" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblImpressionPost" runat="server" Text="Impression Post"></asp:Label></td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtImpressionPost" runat="server" TabIndex="30">
                                                            </telerik:RadTextBox></td>
                                                        <td>
                                                            <asp:Label ID="lblLabAnalog" runat="server" Text="Lab Analog"></asp:Label></td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtLabAnalog" runat="server" TabIndex="30">
                                                            </telerik:RadTextBox></td>


                                                        <td>
                                                            <asp:Label ID="lblImplant" runat="server" Text="Implant"></asp:Label></td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtImplant" runat="server" Enabled="false" TabIndex="30">
                                                            </telerik:RadTextBox></td>


                                                    </tr>
                                                    <tr>
                                                        <td colspan="8">
                                                            <telerik:RadGrid ID="grdImplantCaseDetails" runat="server"
                                                                AllowMultiRowEdit="True" SkinID="Pages_Grid_Without_Height_NoAddRow"
                                                                OnPreRender="grdImplantCaseDetails_PreRender"
                                                                OnItemDataBound="grdImplantCaseDetails_ItemDataBound"
                                                                OnNeedDataSource="grdImplantCaseDetails_NeedDataSource"
                                                                Height="171px" AutoGenerateColumns="false"
                                                                GridLines="Both" ShowFooter="false" Width="200px"
                                                                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid">
                                                                <MasterTableView CommandItemDisplay="None" Width="100%" NoMasterRecordsText="No Data Found." ShowGroupFooter="true" GroupLoadMode="Client" GroupsDefaultExpanded="true">
                                                                    <Columns>
                                                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="40px"
                                                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="chkSelectAll" Checked='<%# Eval("Select")%>' AutoPostBack="True" OnCheckedChanged="chkSelectAll_CheckedChanged" runat="server" />
                                                                            </ItemTemplate>
                                                                            <HeaderTemplate>
                                                                                <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdImplantCaseDetails_ToggleSelectedState" />
                                                                            </HeaderTemplate>
                                                                        </telerik:GridTemplateColumn>
                                                                        <telerik:GridNumericColumn DataField="ImplantEntryID" HeaderText="ImplantEntryID"
                                                                            UniqueName="ImplantEntryID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                                        <telerik:GridNumericColumn DataField="ImplantCompanyID" HeaderText="ImplantCompanyID"
                                                                            UniqueName="ImplantCompanyID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" ReadOnly="true" HeaderText="Code" HeaderStyle-Width="120px">
                                                                        </telerik:GridBoundColumn>
                                                                        <telerik:GridBoundColumn DataField="ImplantCompany" UniqueName="ImplantCompany" HeaderText="Implant Company" ReadOnly="true" HeaderStyle-Width="120px"
                                                                            DataType="System.String">
                                                                        </telerik:GridBoundColumn>
                                                                        <telerik:GridTemplateColumn HeaderStyle-Width="320px" HeaderText="Implant Details" DataField="ImplantDetails" ItemStyle-VerticalAlign="Top"
                                                                            UniqueName="ImplantDetails" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                                                            <ItemTemplate>
                                                                                <telerik:RadComboBox ID="cmbImplantDetail" runat="server" Height="190px" Width="550px"
                                                                                    TabIndex="2" DropDownCssClass="exampleRadComboBox" HighlightTemplatedItems="true" MarkFirstMatch="true">
                                                                                    <HeaderTemplate>
                                                                                        <ul>
                                                                                            <li class="col1">Size</li>
                                                                                            <li class="col2">Platform</li>
                                                                                            <li>Quantity</li>
                                                                                        </ul>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <ul>
                                                                                            <li class="col1">
                                                                                                <asp:Label ID="lblImplantCompanyDetailID" runat="server" Text='<%# Eval("ImplantCompanyDetailID")%>' Visible="false"></asp:Label>
                                                                                                <asp:CheckBox ID="chkSize" runat="server" Checked='<%# Eval("ChkSize")%>' Text='<%# Eval("Size")%>' />
                                                                                            </li>
                                                                                            <li class="col2">
                                                                                                <asp:Label ID="lblPlatform" runat="server" Text='<%# Eval("Platform")%>'></asp:Label>
                                                                                            </li>
                                                                                            <li class="col3">
                                                                                                <asp:TextBox ID="txtQuantity" runat="server" MaxLength="8" onkeypress="return onlyDotsAndNumbers(this,event)" Text='<%# Eval("Quantity")%>' onblur="FillDropDownTextValues(this)"></asp:TextBox>
                                                                                            </li>
                                                                                        </ul>
                                                                                    </ItemTemplate>
                                                                                </telerik:RadComboBox>
                                                                            </ItemTemplate>
                                                                        </telerik:GridTemplateColumn>
                                                                    </Columns>
                                                                </MasterTableView>
                                                            </telerik:RadGrid>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </telerik:RadPageView>
                                </telerik:RadMultiPage>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <%------------------------------------above tab stip over----rdtabJobEntryInformation end here--------------------------%>
            <br>
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader5" runat="server" Text="Product And Teeth Information"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlShadeGuideInformation" runat="server">
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1_1"></td>
                                <td class="TD1_2"></td>
                                <td class="TD1_3"></td>
                                <td class="TD1_4"></td>
                                <td></td>
                                <td class="TD1_2"></td>
                                <td class="TD1_2"></td>
                                <td class="TD1_8"></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblProduct" runat="server" Text="Product" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtProductCode" runat="server" AutoPostBack="true"
                                        TabIndex="30" OnTextChanged="txtProductCode_TextChanged">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnProductCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnProductCode_Click" />
                                    <asp:HiddenField ID="hdfProductID" runat="server" />
                                    <asp:HiddenField ID="hdfSharedRequiredID" runat="server" />
                                    <asp:HiddenField ID="hdfToothPreferenceDetailID" runat="server" />
                                    <asp:HiddenField ID="hdfAlloyID" runat="server" />
                                    <asp:HiddenField ID="hdfAlloyCode" runat="server" />
                                    <asp:HiddenField ID="hdfAlloy" runat="server" />
                                    <asp:HiddenField ID="hdfUserCanChangeAlloy" runat="server" />
                                    <asp:HiddenField ID="hdfDefultProcessPlanID" runat="server" />
                                </td>

                                <td colspan="2">
                                    <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtProduct" runat="server">
                                    </telerik:RadTextBox>
                                </td>
                                <td></td>
                                <td>
                                    <asp:CheckBox ID="chkIsProductChange" Text="Product Change" runat="server" />
                                </td>
                                 <td>
                                    <asp:CheckBox ID="chkIsProductPriceChange" Text="Temporary Charge" runat="server" OnCheckedChanged="chkIsProductPriceChange_CheckedChanged" AutoPostBack="true" />
                                </td>
                                <td>
                                    <asp:LinkButton ID="lnkbtnProcess" Visible="false" runat="server" Text="Select Correction Process"
                                        OnClick="lnkbtnProcess_Click"></asp:LinkButton>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkDesignWiseStage" TextAlign="Right" runat="server" Text=" Process design wise?"
                                        TabIndex="31" Visible="false" />
                                </td>
                                <td>
                                    <asp:Label ID="lblCouponCode" runat="server" Text="Coupon Code" Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCouponCode" runat="server" AutoPostBack="false" AutoCompleteType="Disabled"
                                        CssClass="barcodeinput" buttonnear="#btntxtCouponCode" TabIndex="30" Visible="false">
                                    </telerik:RadTextBox>
                                    <asp:Button OnClick="txtCouponCode_TextChanged" Style="display: none;" runat="server" ID="btntxtCouponCode"
                                        Visible="false" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblJobDesign" runat="server" Text="Job design" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtJobDesignCode" runat="server"
                                        TabIndex="33" AutoPostBack="true" OnTextChanged="txtJobDesignCode_TextChanged">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnJobDesignCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnJobDesignCode_Click" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtJobDesign"
                                        runat="server">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfJobDesign" runat="server" />
                                </td>
                                <td></td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTeethNumber_Input" runat="server"
                                        TabIndex="-1" AutoPostBack="true" OnTextChanged="txtTeethNumber_Input_TextChanged">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkFullAndFinal" Checked="true" Text="Full and final?" runat="server"
                                        AutoPostBack="true" OnCheckedChanged="chkFullAndFinal_CheckChanged" TabIndex="32" />
                                </td>
                                <td>
                                    <asp:Button ID="btnGetDetail" runat="server" Text="Get Stages" CssClass="btn_TurGreen"
                                        OnClick="btnGetDetail_Click" ValidationGroup="JobEntryDetail" CommandName="GetDetail"
                                        TabIndex="33" />
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" colspan="4">
                                    <telerik:RadGrid ID="grdTeethLeft" GridLines="None" AllowMultiRowEdit="true" runat="server"
                                        AutoGenerateColumns="false" Height="60px" DataSourceID="dsTeeth" OnPreRender="grdTeethLeft_PreRender"
                                        OnItemCreated="grdTeethLeft_ItemCreated" OnItemDataBound="grdTeethLeft_ItemDataBound"
                                        SkinID="Pages_Grid_Without_Height_AutoResizeFalse">
                                        <MasterTableView ShowHeader="true" EditMode="InPlace" CommandItemDisplay="None" HeaderStyle-Font-Bold="true"
                                            TabIndex="34" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                            <Columns>
                                                <telerik:GridBoundColumn ReadOnly="True" HeaderText="N" DataField="Header" HeaderStyle-Font-Bold="true"
                                                    ItemStyle-Font-Bold="true" HeaderStyle-Width="4%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridCheckBoxColumn DataField="a" UniqueName="1" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="b" UniqueName="2" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="c" UniqueName="3" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="d" UniqueName="4" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="e" UniqueName="5" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="f" UniqueName="6" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="g" UniqueName="7" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="h" UniqueName="8" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridBoundColumn ReadOnly="True" HeaderStyle-Font-Bold="true" HeaderText=""
                                                    DataField="Blank" HeaderStyle-Width="1%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridCheckBoxColumn DataField="a" UniqueName="9" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="b" UniqueName="10" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="c" UniqueName="11" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="d" UniqueName="12" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="e" UniqueName="13" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="f" UniqueName="14" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="g" UniqueName="15" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="h" UniqueName="16" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                            </Columns>
                                        </MasterTableView>
                                        <%-- <ClientSettings>
                                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                    <PagerStyle AlwaysVisible="true" />--%>
                                    </telerik:RadGrid>
                                    <telerik:RadGrid ID="grdShadeLeft" GridLines="None" TabIndex="-1" AllowMultiRowEdit="true"
                                        runat="server" AutoGenerateColumns="false" OnPreRender="grdShadeLeft_PreRender"
                                        Height="60px" DataSourceID="dsShade" SkinID="Pages_Grid_Without_Height_AutoResizeFalse"
                                        OnItemDataBound="grdShadeLeft_ItemDataBound" OnItemCreated="grdShadeLeft_ItemCreated"
                                        OnNeedDataSource="grdShadeLeft_NeedDataSource">
                                        <MasterTableView ShowHeader="false" EditMode="InPlace" CommandItemDisplay="None"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                            HeaderStyle-VerticalAlign="Middle">
                                            <Columns>
                                                <telerik:GridBoundColumn ReadOnly="True" ItemStyle-Font-Bold="true" HeaderText="N"
                                                    DataField="Header" HeaderStyle-Width="4%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="a" UniqueName="1" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="b" UniqueName="2" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="c" UniqueName="3" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="d" UniqueName="4" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="e" UniqueName="5" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="f" UniqueName="6" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="g" UniqueName="7" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="h" UniqueName="8" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <%--  <telerik:GridBoundColumn ReadOnly="True" HeaderStyle-Font-Bold="true" HeaderText="" UniqueName="x"
                                                    DataField="Blank" HeaderStyle-Width="1%">
                                                </telerik:GridBoundColumn>--%>
                                                <telerik:GridBoundColumn DataField="i" UniqueName="9" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="j" UniqueName="10" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="k" UniqueName="11" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="l" UniqueName="12" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="m" UniqueName="13" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="n" UniqueName="14" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="o" UniqueName="15" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="p" UniqueName="16" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                        </MasterTableView>
                                        <%--  <ClientSettings>
                                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                    <PagerStyle AlwaysVisible="true" />--%>
                                    </telerik:RadGrid>
                                </td>
                                <td style="width: 10px" valign="bottom">
                                    <asp:ImageButton ID="imgbtnAdd" OnClick="imgbtnAdd_Click" ValidationGroup="JobEntryDetail"
                                        TabIndex="36" runat="server" ImageUrl="../Image/Right.gif" Height="18px" Width="25px"
                                        ToolTip="Click To Add Product Detail" />
                                </td>
                                <td valign="top" colspan="4">
                                    <telerik:RadGrid ID="grdFreshStageInfo" Width="51%" runat="server" AllowMultiRowEdit="true"
                                        OnItemCommand="grdFreshStageInfo_ItemCommand" OnPreRender="grdFreshStageInfo_PreRender"
                                        OnItemDataBound="grdFreshStageInfo_ItemDataBound" OnNeedDataSource="grdFreshStageInfo_NeedDataSource"
                                        Height="141px" SkinID="Pages_Grid_Without_Height_NoAddRow">
                                        <MasterTableView EditMode="InPlace" TableLayout="Auto" TabIndex="37">
                                            <Columns>
                                                <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" DataType="System.Boolean"
                                                    HeaderText="Select" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelect_CheckedChanged"
                                                            Checked='<%# Eval("Select")%>' />
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <%--<telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" UniqueName="Select" />       <%--onclick="checkboxClicked(event, 'chkSelect' ,grdFreshStageInfo)"--%>
                                                <telerik:GridBoundColumn DataField="ProcessCode" ReadOnly="true" UniqueName="ProcessCode@"
                                                    HeaderText="Process Code" DataType="System.String" HeaderStyle-Width="150px"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Process" ReadOnly="true" UniqueName="Process"
                                                    HeaderText="Process" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="ProcessID" UniqueName="ProcessID" HeaderText="ProcessID"
                                                    Visible="false" DataType="System.Int32" HeaderStyle-Width="150px" />
                                                <telerik:GridBoundColumn DataField="JobStageCode" ReadOnly="true" UniqueName="JobStageCode"
                                                    HeaderText="Stage" DataType="System.String" HeaderStyle-Width="40px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />

                                                <telerik:GridDateTimeColumn DataField="DueDate" UniqueName="DueDate" HeaderText="Due Date"
                                                    DataType="System.DateTime" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" PickerType="DatePicker" DataFormatString="{0:dd-MM-yyyy}" />


                                                <telerik:GridDropDownColumn DataField="DueTime" UniqueName="DueTime" HeaderText="Due Time"
                                                    HeaderStyle-Width="70px" DataType="System.Int32" DataSourceID="dtsDueTime" ListValueField="DueTimeID"
                                                    ListTextField="Description" HeaderStyle-Font-Bold="true">
                                                </telerik:GridDropDownColumn>

                                                <telerik:GridDateTimeColumn DataField="SendDate" UniqueName="SendDate" HeaderText="Send Date"
                                                    DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" PickerType="DateTimePicker" DataType="System.DateTime" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridDateTimeColumn DataField="ReceiveDate" UniqueName="ReceiveDate" HeaderText="Receive Date"
                                                    DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" PickerType="DateTimePicker" />
                                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                    DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" Visible="false" />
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
                                                <telerik:GridBoundColumn DataField="ProcessPlanID" UniqueName="ProcessPlanID" HeaderText="ProcessPlanID"
                                                    DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />
                                                <telerik:GridBoundColumn DataField="ProductID" UniqueName="ProductID" HeaderText="ProductID"
                                                    DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />
                                                <telerik:GridBoundColumn DataField="JobDesignID" UniqueName="JobDesignID" HeaderText="JobDesignID"
                                                    DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />
                                                <telerik:GridBoundColumn DataField="JobStageID" UniqueName="JobStageID" HeaderText="JobStageID"
                                                    Visible="false" DataType="System.Int32" HeaderStyle-Width="150px" />
                                            </Columns>
                                        </MasterTableView>
                                        <ClientSettings AllowExpandCollapse="true" EnablePostBackOnRowClick="false">
                                            <Selecting AllowRowSelect="true" />
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                            <ClientEvents />
                                        </ClientSettings>
                                    </telerik:RadGrid>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" colspan="4">
                                    <telerik:RadGrid ID="grdTeethRight" GridLines="Both" AllowMultiRowEdit="true" runat="server"
                                        Visible="true" AutoGenerateColumns="false" Height="60px" DataSourceID="dsTeeth"
                                        OnItemCreated="grdTeethRight_ItemCreated" OnPreRender="grdTeethRight_PreRender"
                                        OnItemDataBound="grdTeethRight_ItemDataBound" SkinID="Pages_Grid_Without_Height_AutoResizeFalse">
                                        <MasterTableView ShowHeader="true" EditMode="InPlace" CommandItemDisplay="None" HeaderStyle-Font-Bold="true"
                                            TabIndex="35" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-HorizontalAlign="Center">
                                            <Columns>
                                                <telerik:GridBoundColumn ReadOnly="True" HeaderText="N" DataField="Header" HeaderStyle-Font-Bold="true"
                                                    ItemStyle-Font-Bold="true" HeaderStyle-Width="4%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridCheckBoxColumn DataField="a" UniqueName="17" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="b" UniqueName="18" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="c" UniqueName="19" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="d" UniqueName="20" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="e" UniqueName="21" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="f" UniqueName="22" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="g" UniqueName="23" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="h" UniqueName="24" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridBoundColumn ReadOnly="True" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="" DataField="Blank" HeaderStyle-Width="1%"
                                                    ItemStyle-Width="1%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridCheckBoxColumn DataField="a" UniqueName="25" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="b" UniqueName="26" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="c" UniqueName="27" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="d" UniqueName="28" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="e" UniqueName="29" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="f" UniqueName="30" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="g" UniqueName="31" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="h" UniqueName="32" DataType="System.Boolean"
                                                    HeaderStyle-Width="6%">
                                                </telerik:GridCheckBoxColumn>
                                            </Columns>
                                        </MasterTableView>
                                        <%--<ClientSettings>
                                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                    <PagerStyle AlwaysVisible="true" />--%>
                                    </telerik:RadGrid>
                                    <telerik:RadGrid ID="grdShadeRight" Visible="true" AllowMultiRowEdit="true" TabIndex="-1"
                                        runat="server" AutoGenerateColumns="false" OnPreRender="grdShadeRight_PreRender"
                                        Height="86px" DataSourceID="dsShade" OnItemDataBound="grdShadeRight_ItemDataBound"
                                        OnItemCreated="grdShadeRight_ItemCreated" OnNeedDataSource="grdShadeRight_NeedDataSource"
                                        SkinID="Pages_Grid_Without_Height_AutoResizeFalse">
                                        <MasterTableView ShowHeader="false" EditMode="InPlace" CommandItemDisplay="None"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                            HeaderStyle-VerticalAlign="Middle">
                                            <Columns>
                                                <telerik:GridBoundColumn ReadOnly="True" ItemStyle-Font-Bold="true" HeaderText="N"
                                                    DataField="Header" HeaderStyle-Width="4%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="1" UniqueName="17" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="2" UniqueName="18" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="3" UniqueName="19" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="4" UniqueName="20" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="5" UniqueName="21" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="6" UniqueName="22" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="7" UniqueName="23" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="8" UniqueName="24" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn ReadOnly="True" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="" DataField="Blank" HeaderStyle-Width="1%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="9" UniqueName="25" DataType="System.String" HeaderStyle-Width="6%"
                                                    ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="10" UniqueName="26" DataType="System.String"
                                                    HeaderStyle-Width="6%" ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="11" UniqueName="27" DataType="System.String"
                                                    HeaderStyle-Width="6%" ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="12" UniqueName="28" DataType="System.String"
                                                    HeaderStyle-Width="6%" ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="13" UniqueName="29" DataType="System.String"
                                                    HeaderStyle-Width="6%" ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="14" UniqueName="30" DataType="System.String"
                                                    HeaderStyle-Width="6%" ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="15" UniqueName="31" DataType="System.String"
                                                    HeaderStyle-Width="6%" ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="16" UniqueName="32" DataType="System.String"
                                                    HeaderStyle-Width="6%" ItemStyle-Width="6%">
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                        </MasterTableView>
                                        <%--  <ClientSettings>
                                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                    <PagerStyle AlwaysVisible="true" />--%>
                                    </telerik:RadGrid>
                                </td>
                                <td>&nbsp;
                                </td>
                                <td colspan="4">
                                    <%-------------------------------------------------below grid of fresh info start here---------------------------------------%>
                                    <telerik:RadGrid ID="grdTeethNumberFreshInformation" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow_WithShortCut"
                                        OnPreRender="grdTeethNumberFreshInformation_PreRender" OnNeedDataSource="grdTeethNumberFreshInformation_NeedDataSource"
                                        OnItemDataBound="grdTeethNumberFreshInformation_ItemDataBound" OnItemCreated="grdTeethNumberFreshInformation_ItemCreated"
                                        OnItemCommand="grdTeethNumberFreshInformation_ItemCommand" Height="150px">
                                        <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" TabIndex="38">
                                            <CommandItemTemplate>
                                                <asp:Label ID="lblFixedColumnText" Text="Selected Product : " runat="server" SkinID="No_Skin"></asp:Label>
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
                                                <telerik:GridNumericColumn DataField="JobEntryDetailID" HeaderStyle-Width="50px"
                                                    UniqueName="JobEntryDetailID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                                    HeaderStyle-Width="50px" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                                    HeaderStyle-Width="50px" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                                    HeaderStyle-Width="50px" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="ProductCode" ReadOnly="true" UniqueName="ProductCode"
                                                    HeaderStyle-Font-Italic="true" HeaderText="Product code" DataType="System.String"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="Product" ReadOnly="true" UniqueName="Product"
                                                    HeaderStyle-Font-Italic="true" HeaderText="Product" DataType="System.String"
                                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                                    HeaderStyle-Width="50px" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="SelectedToothNumber" UniqueName="SelectedToothNumber"
                                                    HeaderText="Selected Teeth" ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="ToothNumberSequenceID" UniqueName="ToothNumberSequenceID"
                                                    HeaderText="ToothNumberSequenceID" Visible="false" DataType="System.String" HeaderStyle-Width="150px" />
                                                <telerik:GridNumericColumn NumericType="Number" DataField="NoOfUnit" UniqueName="NoOfUnit"
                                                    HeaderText="No. Of Teeth" ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" />
                                                <telerik:GridNumericColumn NumericType="Number" DataField="Weight" UniqueName="Weight"
                                                    HeaderText="Weight" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-VerticalAlign="Top" />
                                                <telerik:GridNumericColumn NumericType="Number" DataField="Price" UniqueName="Price"
                                                    HeaderText="Price" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-VerticalAlign="Top" />

                                                <telerik:GridNumericColumn NumericType="Number" DataField="RefPrice" UniqueName="RefPrice" Visible="false"
                                                    HeaderText="Ref. Price" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-VerticalAlign="Top" />
                                                <telerik:GridBoundColumn DataField="PriceAfterDiscount" UniqueName="PriceAfterDiscount" HeaderText="Discount Amt"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" Visible="false" />
                                                <telerik:GridNumericColumn DataField="AlloyID" UniqueName="AlloyID" Visible="false"
                                                    NumericType="Number" DataType="System.Int32" HeaderStyle-Width="50px" />
                                                <telerik:GridBoundColumn DataField="AlloyCode" UniqueName="AlloyCode@" HeaderText="Alloy Code"
                                                    DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="Alloy" UniqueName="Alloy$" HeaderText="Alloy"
                                                    DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridCheckBoxColumn DataField="RequiredDesignWise" UniqueName="RequiredDesignWise"
                                                    HeaderText="Stage Design Wise" DataType="System.Boolean" HeaderStyle-Width="100px"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ReadOnly="true">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                    HeaderStyle-Width="500px" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="Remark1" Visible="false" UniqueName="Remark1"
                                                    HeaderText="Remark (Org. Lang.)" HeaderStyle-Width="500px" DataType="System.String"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridNumericColumn NumericType="Number" DataField="PriceListPrice" UniqueName="PriceListPrice"
                                                    HeaderText="PriceListPrice" DataType="System.Decimal" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" Visible="false" />
                                                <telerik:GridNumericColumn NumericType="Number" DataField="RefPriceListPrice" UniqueName="RefPriceListPrice"
                                                    HeaderText="Ref. PriceListPrice" DataType="System.Decimal" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="IsProductChange" UniqueName="IsProductChange" HeaderText="Product Change"
                                                    DataType="System.Boolean" HeaderStyle-Width="80px" ReadOnly="true">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modified By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                                <telerik:GridCheckBoxColumn DataField="UserCanChangeAlloy" UniqueName="UserCanChangeAlloy"
                                                    Visible="false" HeaderStyle-Width="50px" DataType="System.Boolean">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridNumericColumn NumericType="Number" DataField="ProcessPlanID" UniqueName="ProcessPlanID"
                                                    Visible="false" DataType="System.String" HeaderStyle-Width="75px" />
                                                <telerik:GridCheckBoxColumn DataField="Latest" UniqueName="Latest" Visible="false"
                                                    DataType="System.Boolean" HeaderStyle-Width="50px">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridNumericColumn DataField="JobEntryDesignDetailID" UniqueName="JobEntryDesignDetailID"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" HeaderStyle-Width="50px" />
                                                <telerik:GridBoundColumn DataField="CouponCode" UniqueName="CouponCode" HeaderText="Coupon Code"
                                                    DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="RequiredShade" UniqueName="RequiredShade" Visible="false"
                                                    DataType="System.Boolean" HeaderStyle-Width="50px">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridBoundColumn DataField="IsSystemAdded" UniqueName="IsSystemAdded" Visible="false"
                                                    DataType="System.Boolean" HeaderStyle-Width="50px">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="IsDigitalModelProduct" UniqueName="IsDigitalModelProduct" Visible="false"
                                                    DataType="System.Boolean" HeaderStyle-Width="50px">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridNumericColumn NumericType="Number" DataField="UpperAligner" UniqueName="UpperAligner"
                                                    HeaderText="Upper Aligner" Visible="false" DataType="System.String" HeaderStyle-Width="82px" DataFormatString="{0:N}" />
                                                <telerik:GridNumericColumn NumericType="Number" DataField="LowerAligner" UniqueName="LowerAligner"
                                                    HeaderText="Lower Aligner" Visible="false" DataType="System.String" HeaderStyle-Width="82px" DataFormatString="{0:N}" />
                                            </Columns>
                                        </MasterTableView>
                                        <ClientSettings AllowExpandCollapse="true" EnablePostBackOnRowClick="true">
                                            <Selecting AllowRowSelect="true" />
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                            <ClientEvents />
                                        </ClientSettings>
                                    </telerik:RadGrid>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <%-----------------------------------pnlAdditionalInformation---------------------------------%>
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader2" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlAdditionalInformation" runat="server">
                        <table class="PanelTable">
                            <tr>
                                <td style="width: 20%"></td>
                                <td style="width: 20%">
                                    <asp:LinkButton ID="lnkbtnApplyCoupons" Enabled="false" runat="server" Text="Apply Coupons"
                                        CssClass="Operation_Button"></asp:LinkButton>
                                </td>

                                <td style="width: 30%">
                                    <asp:LinkButton ID="lnkbtnSupplierWarrantyInformation" runat="server" Enabled="false" Text="Supplier Warranty Information"
                                        CssClass="Operation_Button"></asp:LinkButton>
                                </td>

                                <td style="width: 20%">
                                    <asp:LinkButton ID="lnkbtnScanDocument" Enabled="false" runat="server" Text="Impression Documents"
                                        CssClass="Operation_Button"></asp:LinkButton>
                                </td>

                                <td style="width: 20%">
                                    <asp:LinkButton ID="lnkbtnReminderForMaterial" Enabled="false" runat="server" Text="Material Information"
                                        CssClass="Operation_Button"></asp:LinkButton>
                                </td>

                                <td style="width: 20%">
                                    <asp:LinkButton ID="lnkbtnReasonAndComments" runat="server" Enabled="false" Text="Comments"
                                        CssClass="Operation_Button"></asp:LinkButton>
                                </td>

                                <td style="width: 20%"></td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <%-----------------------------------------------operation buttons----------------------------------%>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                                CommandName="Previous" OnClick="lnkbtnPrevious_Click"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                                DataType="System.Int32" AutoPostBack="true" OnTextChanged="txtRecord_TextChanged">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                            <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                                CommandName="Next" OnClick="lnkbtnNext_Click"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                                CommandName="GoToRecord" OnClick="lnkbtnGo_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">

                            <asp:Button ID="btnRejectAndQuery" runat="server" Text="Reject and Query" CssClass="Operation_Button" Visible="false"
                                TabIndex="-1" Width="110px" CommandName="Save" OnClick="btnRejectAndQuery_Click" />
                            <asp:Button ID="btnApproveAndFPTUpload" runat="server" Text="Approve and FPT upload" CssClass="Operation_Button" Visible="false"
                                TabIndex="-1" Width="140px" CommandName="Save" OnClick="btnApproveAndFPTUpload_Click" />

                            <asp:Button ID="btnPrintBarcode" runat="server" Text="Print Barcode" CssClass="Operation_Button"
                                Width="76px" CommandName="Print" OnClick="btnPrintBarcode_Click" ValidationGroup="SavingValidation" />


                            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                                Width="45px" CommandName="Print" OnClick="btnOpen_Click" ValidationGroup="SavingValidation" />
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                CommandName="Save" OnClick="btnSave_Click" />
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                                Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                                Width="45px" CommandName="Delete" OnClick="btnDelete_Click" />
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                                Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <%-------------------------------------------------pnlmessage-----------------------------------------%>
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <asp:Panel ID="pnlMessage" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblMessage" runat="server" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                                <asp:ValidationSummary ID="vSummary1" runat="server" ValidationGroup="JobEntryDetail"
                                    SkinID="DentaSoft_vSummary" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
            <%--------------------------------------tool tip-------------------------------------%>
            <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
                runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
                Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
                <table class="PanelTable">
                    <tr>
                        <td align="right" style="width: 20%">
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                        </td>
                        <td align="right" style="width: 35%">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </telerik:RadToolTip>
        </asp:Panel>

        <%--------------------------------------rupesh start-------------------------------------%>
        <telerik:RadToolTip ID="tltpQueryInfo" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="420px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label94" runat="server" Text="Query Information:Close & Hold Case" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>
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
                        <telerik:RadGrid ID="grdQueryInfo" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Without_Height_Max_Width"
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
                                    <telerik:GridBoundColumn DataField="JobEntry" UniqueName="JobEntry" HeaderText="Imp. No."
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                     <telerik:GridBoundColumn DataField="JobEntryDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="JobEntryDate" HeaderText="Imp. Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                     <telerik:GridBoundColumn DataField="QueryDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="QueryDate" HeaderText="Query Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                     <telerik:GridBoundColumn DataField="Reason" UniqueName="Reason" HeaderText="Reason"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <%--<telerik:GridBoundColumn DataField="JobEntry" UniqueName="JobEntry" HeaderText="JobEntry "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />--%>
                    

                                  <%--  <telerik:GridBoundColumn DataField="Type" UniqueName="Type" HeaderText="Type" ReadOnly="true"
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
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />--%>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
               
               
                
               
            </table>
        </telerik:RadToolTip>
        <%--------------------------------------rupesh End-------------------------------------%>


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
                                       
                                           Your user credentials remain the same.
                                              <br />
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

        <telerik:RadToolTip ID="tltpProcessDetail" Position="Center" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="500px" Height="500px"
            BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto">
            <table>
                <tr>
                    <td align="center">
                        <div style="border: 2px solid #a1a1a1; padding: 10px 40px; width: 300px; font-weight: bold; border-radius: 25px;">
                            SELECT PROCESS FOR CORRECTION
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdProcessDetail" runat="server" AutoGenerateColumns="false"
                            TabIndex="-1" AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdProcessDetail_PreRender"
                            OnNeedDataSource="grdProcessDetail_NeedDataSource"
                            OnItemDataBound="grdProcessDetail_ItemDataBound"
                            MasterTableView-NoMasterRecordsText="No data found">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView ShowHeader="true" CommandItemDisplay="None" GroupsDefaultExpanded="false">

                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" DataType="System.Boolean"
                                        HeaderText="Select" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server"
                                                Checked='<%# Eval("Select")%>' OnCheckedChanged="chkSelect_CheckedChanged1" AutoPostBack="true" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="JobEntryID" UniqueName="JobEntryID" HeaderText="JobEntryID"
                                        DataType="System.Int32" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID" HeaderText="JobEntryReferenceID"
                                        DataType="System.Int32" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="ProductID" UniqueName="ProductID" HeaderText="ProductID"
                                        DataType="System.Int32" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="DesignID" UniqueName="DesignID" HeaderText="DesignID"
                                        DataType="System.Int32" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="ProcessPlanID" UniqueName="ProcessPlanID" HeaderText="ProcessPlanID"
                                        DataType="System.Int32" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="ProcessID" UniqueName="ProcessID" HeaderText="ProcessID"
                                        DataType="System.Int32" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="100px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true" HeaderStyle-Font-Italic="true">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="CorrectionID" UniqueName="CorrectionID" HeaderText="CorrectionID"
                                        DataType="System.Int32" Visible="false">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                        Visible="false" HeaderStyle-Font-Italic="true" />

                                    <telerik:GridBoundColumn DataField="IssuedReceivedTypeID" UniqueName="IssuedReceivedTypeID" HeaderText="IssuedReceivedTypeID"
                                        DataType="System.Int32" Visible="false">
                                    </telerik:GridBoundColumn>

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

                        <asp:Button ID="btnConfirm" runat="server" Text="Save" OnClick="btnConfirm_Click" CssClass="button-success pure-button" />

                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="msg" runat="server" Text="" Style="color: red; font: bold; font-size: x-large;"> </asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>


        <telerik:RadToolTip ID="tltpRejectAndQuery" Position="Center" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="300px" Height="200px"
            BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto" TargetControlID="img1">
            <table>
                <tr>
                    <td align="center">
                        <asp:Label ID="Label92" Height="16px" runat="server" Text="Provide Reason for Rejection and Query then Proceed" SkinID="RequiredAndUniqueField"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center"></td>
                </tr>
                <tr>
                    <td align="center"></td>
                </tr>
                <tr>
                    <td align="center"></td>
                </tr>
                <tr>
                    <td>
                        <%-- <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="txtChecklistRemarks"
                            TabIndex="2" BorderColor="Blue" Width="525px" Height="310" BackColor="#dbeaf0"
                            OnClientLoad="OnClientLoad" ForeColor="Red" EditModes="Preview">
                            <ImageManager ViewPaths="~/Image" SearchPatterns="*.gif,*.jpg,*.jpeg,*.png,*.bmp" />
                        </telerik:RadEditor>--%>
                        <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtChecklistRemarks" runat="server"
                            TabIndex="3" Height="80px">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSubmit" runat="server" Text="Proceed" OnClick="btnSubmit_Click" CssClass="btn_TurGreen" />
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" DestroyOnClose="true"
            Modal="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfShadeIndex" runat="server" />
        <asp:HiddenField ID="hdftxtShadeID" runat="server" />
        <asp:HiddenField ID="hdfShadeID" runat="server" />
        <asp:HiddenField ID="hdftest" runat="server" />
        <asp:HiddenField ID="hdfTeethstructureID" runat="server" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:SqlDataSource ID="dsTeeth" runat="server" ConnectionString="<%$ ConnectionStrings:DentaSoftConnectionString %>"
            SelectCommand="select  TOP 1 *  from Auto_PP_JobEntry_Teeth"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsShade" runat="server" ConnectionString="<%$ ConnectionStrings:DentaSoftConnectionString %>"
            SelectCommand="select * from Auto_PP_JobEntry_Shade"></asp:SqlDataSource>

        <asp:SqlDataSource ID="dtsDueTime" runat="server" OnInit="dtsDueTime_Init"></asp:SqlDataSource>
    </form>
</body>
</html>
