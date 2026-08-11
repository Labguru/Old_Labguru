var needToConfirm = true;
window.onbeforeunload = function beforeunload() {
    if (event.keyCode == 27) {
        needToConfirm = false;
        confirmExit();
    }
}
function confirmExit() { if (needToConfirm == true) { needToConfirm = false; if (document.getElementById("btnrdwinClose") != null) { if (confirm(document.getElementById("btnrdwinClose").value) == true) { document.getElementById("hdfSoftwareSubComponentID").value = "2"; document.getElementById("btnrdwinClose").click(); return true; } else { return false; } } } else { if (document.getElementById("btnrdwinClose") != null) { document.getElementById("hdfSoftwareSubComponentID").value = "2"; document.getElementById("btnrdwinClose").click(); } return true; } }
document.onkeydown = function () {
    var keycode = (window.event) ? event.keyCode : e.keyCode; if (event.altKey == true) {
        return false;
    }
    if (keycode == 93) {
        event.returnValue = false;
    }

    if (document.activeElement.id == "" && document.activeElement.name == undefined == true) { if (event.keyCode == 9 || event.shiftKey == true) { var varControl; abc = document.activeElement; abc.focus = false; for (i = 0; i < document.forms[0].length; i++) { if (document.forms[0][i].id.indexOf("txt") == 0) { varControl = $find(document.forms[0][i].id); if (varControl != null && varControl._textBoxElement.tabIndex != -1) { varControl.focus(); return; } } else if (document.forms[0][i].id.indexOf("cmb") == 0) { varControl = $find(document.forms[0][i].id.substring(0, document.forms[0][i].id.indexOf("_"))); if (varControl != null && varControl._enabled == true) { varControl.get_inputDomElement().focus(); return; } } } } } if ((document.getElementById("hdfSoftwareSubComponentID") != null) && (document.getElementById("btnrdwinClose") != null)) { if (event.shiftKey == true && event.ctrlKey == true && event.keyCode == 74) { document.getElementById("hdfSoftwareSubComponentID").value = "4,5032"; document.getElementById("btnrdwinClose").click(); event.returnValue = false; } if (event.shiftKey == true && event.ctrlKey == true && event.keyCode == 83) { document.getElementById("hdfSoftwareSubComponentID").value = "4,5016"; document.getElementById("btnrdwinClose").click(); event.returnValue = false; } if (event.shiftKey == true && event.ctrlKey == true && event.keyCode == 69) { document.getElementById("hdfSoftwareSubComponentID").value = "4,5135"; document.getElementById("btnrdwinClose").click(); event.returnValue = false; } } if (document.activeElement.id.indexOf("grd") == -1) { if ((keycode == 84 || keycode == 78) && event.ctrlKey == true) { event.returnValue = false; } if ((keycode == 8) && ((document.activeElement.id == "" && document.activeElement.name == undefined) || document.activeElement.readOnly == true)) { event.returnValue = false; return; } if (keycode == 13) { if (document.getElementById("hdfSearchComponent") != null) { document.getElementById("hdfSearchComponent").value = ""; } } if ((keycode == 48 || keycode == 96) && event.ctrlKey == true) { if (document.getElementById("btnSaveAndAuthorize") != null) { document.getElementById("btnSaveAndAuthorize").click(); } event.returnValue = false; } if ((keycode == 49 || keycode == 97) && event.ctrlKey == true) { if (document.getElementById("btnSave") != null) { document.getElementById("btnSave").click(); } event.returnValue = false; } if ((keycode == 50 || keycode == 98) && event.ctrlKey == true) { if (document.getElementById("btnSearch") != null) { document.getElementById("btnSearch").click(); } event.returnValue = false; } if ((keycode == 51 || keycode == 99) && event.ctrlKey == true) { if (document.getElementById("btnClear") != null) { document.getElementById("btnClear").click(); } event.returnValue = false; } if ((keycode == 52 || keycode == 100) && event.ctrlKey == true) { if (document.getElementById("btnDelete") != null) { document.getElementById("btnDelete").click(); } event.returnValue = false; } if ((keycode == 53 || keycode == 101) && event.ctrlKey == true) { if (document.getElementById("btnRefresh") != null) { document.getElementById("btnRefresh").click(); } event.returnValue = false; } if ((keycode == 54 || keycode == 102) && event.ctrlKey == true) { if (document.activeElement.id.indexOf("grd") != -1) { Call_Grid_KeyDown() } else { if (document.getElementById("btnSaveAndAuthorize") != null) { document.getElementById("btnSaveAndAuthorize").click(); } if (document.getElementById("btnSaveAndActivate") != null) { document.getElementById("btnSaveAndActivate").click(); } } event.returnValue = false; } if ((keycode == 55 || keycode == 103) && event.ctrlKey == true) { if (document.getElementById("btnLanguage") != null) { document.getElementById("btnLanguage").click(); } event.returnValue = false; } if (keycode == 37 && event.ctrlKey == true && event.shiftKey == false) { if (document.getElementById("lnkbtnPrevious") != null) { document.getElementById("lnkbtnPrevious").click(); } } if (keycode == 38 && event.ctrlKey == true) { if (document.getElementById("txtRecord") != null) { document.getElementById("txtRecord").outerText = 1; document.getElementById("txtRecord").value = 1; } if (document.getElementById("txtRecord_Top") != null) { if (document.getElementById("txtRecord_Top") != null) { document.getElementById("txtRecord_Top").outerText = 1; document.getElementById("txtRecord_Top").value = 1; } } if (document.getElementById("lnkbtnGo") != null) { document.getElementById("lnkbtnGo").click(); } event.returnValue = false; } if (keycode == 39 && event.ctrlKey == true && event.shiftKey == false) { if (document.getElementById("lnkbtnNext") != null) { document.getElementById("lnkbtnNext").click(); } event.returnValue = false; } if (keycode == 40 && event.ctrlKey == true) { if (document.getElementById("txtRecord") != null) { document.getElementById("txtRecord").outerText = document.getElementById("lblRecord").innerHTML; document.getElementById("txtRecord").value = document.getElementById("lblRecord").innerHTML; } if (document.getElementById("txtRecord_Top") != null) { if (document.getElementById("txtRecord_Top") != null) { document.getElementById("txtRecord_Top").outerText = document.getElementById("lblRecord").innerHTML; document.getElementById("txtRecord_Top").value = document.getElementById("lblRecord").innerHTML; } } if (document.getElementById("lnkbtnGo") != null) { document.getElementById("lnkbtnGo").click(); } event.returnValue = false; } if (keycode == 72 && event.ctrlKey == true) { event.keyCode = 0; event.returnValue = false; return false; } if (keycode == 27) { var wnd = null; wnd = GetRadWindow(); if (wnd != null) { needToConfirm = true; if (wnd.get_navigateUrl() != null) { needToConfirm = true; if (confirmExit() == true) { if (wnd.get_name() == "NavigationWindow") { wnd.setUrl("WebForm2.aspx", 'NavigationWindow'); } else { wnd.close(); var abc = wnd.get_windowManager().getActiveWindow(); } needToConfirm = false; } } } } }
    else { var varGridID; if (document.activeElement.id.indexOf("_") == -1) { varGridID = document.activeElement.id; } else { varGridID = document.activeElement.id.substring(0, document.activeElement.id.indexOf("_")); } var varGrid = $find(varGridID); if (varGrid != null) { masterTable = varGrid.get_masterTableView(); if (keycode == 27 && masterTable.get_isItemInserted() == false) { var wnd = null; wnd = GetRadWindow(); if (wnd != null) { needToConfirm = true; if (wnd.get_navigateUrl() != null) { needToConfirm = true; if (confirmExit() == true) { if (wnd.get_name() == "NavigationWindow") { wnd.setUrl("WebForm2.aspx", 'NavigationWindow'); } else { wnd.close(); var abc = wnd.get_windowManager().getActiveWindow(); } needToConfirm = false; } } } } } if (keycode == 8 && document.activeElement.name == undefined) { event.returnValue = false; return; } else { if (varGrid != null) { masterTable = varGrid.get_masterTableView(); Mastergrid = varGrid; GridEditUpdateDelete(keycode, masterTable, Mastergrid); document.getElementById(varGridID).focus; } } }
}
function HandleKeyDown_Record_Count_Changed(sender, eventArgs) { var keycode = (window.event) ? event.keyCode : e.keyCode; if (keycode == 109 || keycode == 189) { event.returnValue = false; } if (keycode == 13) { if (document.getElementById("lnkbtnGo") != null) { document.getElementById("lnkbtnGo").click(); } event.returnValue = false; } }
function SetDTPFocus(sender, eventArgs) {
    var varDTPSender; var varDTP; varDTPSender = sender._calendarDomObject.id.substring(0, sender._calendarDomObject.id.indexOf('_')); if (varDTPSender != null) { varDTP = $find(varDTPSender); if (varDTP.get_textBox != undefined) { varDTP.get_textBox().focus(); } }
}
function SetDTPFocus_RadGrid(sender, eventArgs) { var varDTPSender; var varDTP; varDTPSender = $find(sender._clientStateFieldID.substring(0, sender._clientStateFieldID.lastIndexOf('_'))); if (varDTPSender != null) { varDTPSender.get_dateInput().focus(); } }
function NoEvent() { if (event.keyCode == 27) { event.returnValue = false; } }
function SetFocusOnError_Combo(sender) { var varCompField = $find(sender.id); if (varCompField != null && varCompField._enabled == true) { varCompField.get_inputDomElement().focus(); } }
function HandleKeyDown_For_ReadOnlyText(sender, eventArgs) { var keycode = (window.event) ? event.keyCode : e.keyCode; if (keycode == 8 && keycode == 46) { event.returnValue = false; } else if (keycode == 37 || keycode == 39) { event.returnValue = true; } else { event.returnValue = false; } }
function HandleKeyDown_For_NegativeSign(sender, eventArgs) { var keycode = (window.event) ? event.keyCode : e.keyCode; if (keycode == 109 || keycode == 189) { event.returnValue = false; } }
function GetRadWindow() { var oWindow = null; if (window.radWindow) oWindow = window.radWindow; else if (window.frameElement != null && window.frameElement.radWindow) oWindow = window.frameElement.radWindow; return oWindow; }
function Open_Help_Window(varSoftwareSubComponentID) { var oWnd = GetRadWindow().get_windowManager().open("pg_mc_Help.aspx?SoftwareSubComponentID=" + varSoftwareSubComponentID, "rdWinHelp"); ClientShow(oWnd); }
var ForSearchComponent = false;
var ForLinkPage = false;
function Open_Search_Component_OR_Link_Window_New(varSoftwareComponentID, varSoftwareSubComponentID, varSituationID, varFilterationBasedON, varCallingFromControlID, varSearchComponentButtonID, varUrl, varIsReversal) {
    if (varSearchComponentButtonID == '') {
        ForSearchComponent = true;
        oWnd = radopen("../pg_mc_Search1.aspx?SoftwareComponentID=" + varSoftwareComponentID + "&SoftwareSubComponentID=" + varSoftwareSubComponentID + "&SituationID=" + varSituationID + "&CallingFrom=" + varCallingFromControlID + "&FilterationBasedON=" + varFilterationBasedON, "rdWinSearchComponent");
        oWnd.moveTo(0, 0);
        if (event != null) {
            event.returnValue = false;
        }
    } else {
        if (event != null && event.ctrlKey == false && event.keyCode == 13) {
            if (document.getElementById(varCallingFromControlID) != null) {
                if (document.getElementById(varCallingFromControlID).value == "") {
                    document.getElementById(varSearchComponentButtonID).click();
                    event.returnValue = false;
                } else if ((document.getElementById(varCallingFromControlID).value != "") && (varUrl == '')) {
                    document.getElementById(varSearchComponentButtonID).click();
                    event.returnValue = false;
                } else if ((document.getElementById(varCallingFromControlID).value != "") && (varUrl != '') && (varIsReversal == 'True')) {
                    document.getElementById(varSearchComponentButtonID).click();
                    event.returnValue = false;
                }
            } else {
                document.getElementById(varSearchComponentButtonID).click();
                event.returnValue = false;
            }
        } if (event != null && varUrl != "" && varUrl != null && varUrl == "NOT FOUND") {
            if ((varSoftwareSubComponentID == 13004) && (varIsReversal == 'False')) {
                if (event.keyCode == 8 && event.keyCode == 46) {
                    event.returnValue = false;
                } else if (event.keyCode == 37 || event.keyCode == 39) {
                    event.returnValue = true;
                } else {
                    event.returnValue = false;
                }
            } if (event.keyCode == 45) {
                alert("No rights");
            }
        } if (event != null && varUrl != "" && varUrl != null && varUrl != "NOT FOUND") {
            if (event.keyCode == 45) {

                if ((varUrl.indexOf('pg_re_TContract.aspx?TransactionNumber=') != -1)) {
                    varUrl = varUrl + (document.getElementById(varCallingFromControlID).value);
                }
                Show_Pages(varUrl);
            }
            if ((varUrl.indexOf('pg_Admin_NumberingSystem.aspx') != -1) && (varIsReversal == 'False')) {
                if (event.keyCode == 8 && event.keyCode == 46) {
                    event.returnValue = false;
                } else if (event.keyCode == 37 || event.keyCode == 39) {
                    event.returnValue = true;
                } else {
                    event.returnValue = false;
                }
            }
        }
    }
}
function Close_NumberingSystem_Page(sender, args) {
    if (document.getElementById("hdfSoftwareSubComponentID") != null) {
        document.getElementById("hdfSoftwareSubComponentID").value = "6" + "," + (args.get_argument() == null ? 0 : args.get_argument()[0]);
        document.getElementById("btnrdwinClose").click();
    }
}
function Show_Pages(varUrl) {
    if (GetRadWindow() == null) {
        var oManager = GetRadWindowManager();
        var windows = oManager.get_windows();
        if (windows.length == 1) {
            if (windows[0].get_navigateUrl() != "WebForm2.aspx") { } windows[0].setUrl(varUrl, 'NavigationWindow');

        } return;
    } if ((GetRadWindow().get_windowManager().getActiveWindow().get_navigateUrl() != varUrl) && (GetRadWindow().get_windowManager().getActiveWindow().get_navigateUrl() != '/' + varUrl)) {
        var oManager = GetRadWindow().get_windowManager();
        if (oManager.get_windows().length == 1) {
            oWnd = oManager.open(varUrl, "wndPage" + varUrl);
            if (varUrl.indexOf('pg_Admin_NumberingSystem.aspx') != -1) {
                oWnd.add_close(Close_NumberingSystem_Page);
            } ClientShow(oWnd);
        } else {
            var windows = oManager.get_windows();
            for (var i = 0; i < windows.length; i++) {
                if ((windows[i].get_navigateUrl() == varUrl) || (windows[i].get_navigateUrl() == '/' + varUrl)) {
                    alert('Already open!!');
                    return;
                }
            } oWnd = oManager.open(varUrl, "wndPage" + varUrl);
            if (varUrl.indexOf('pg_Admin_NumberingSystem.aspx') != -1) {
                oWnd.add_close(Close_NumberingSystem_Page);
            } ClientShow(oWnd);
            return;
        }
    }
}

// next three function for setting item commond items

function Set_Value(varHiddenFieldID, varItemIndex, varSoftwareSubComponentID, varGridID, varCallingFromControlID, varGrdCodeControlClientID, varGrdDescriptionControlClientID, varShowColumnValueInHeader) {
    if (document.getElementById(varHiddenFieldID) != null) {
        document.getElementById(varHiddenFieldID).value = varItemIndex + "," + varSoftwareSubComponentID + "," + varGridID + "," + varCallingFromControlID;
    } if (document.getElementById("hdfFixedColumnText1") != null && varShowColumnValueInHeader == "True") {
        var grid = $find(varGridID);
        var MasterTable = grid.get_masterTableView();
        arr = document.getElementById("hdfFixedColumnText1").value.split(",");
        MasterTable.getColumnByUniqueName(arr[0])
        if (MasterTable.getColumnByUniqueName(arr[0]) == null) {
            if (document.getElementById(varGrdCodeControlClientID).value != "") {
                document.getElementById(arr[2]).innerText = document.getElementById(varGrdDescriptionControlClientID).value;
            }
        }
        else if (MasterTable.getColumnByUniqueName(arr[0]) != null && document.getElementById(varGrdDescriptionControlClientID).value != "") {
            document.getElementById(arr[2]).innerText = "[" + document.getElementById(varGrdCodeControlClientID).value + "] " + ' -  ' + (document.getElementById(varGrdDescriptionControlClientID).value == "&nbsp;" ? "" : document.getElementById(varGrdDescriptionControlClientID).value);
        }
    }
    else if (document.getElementById("hdfFixedColumnText2") != null && varShowColumnValueInHeader == "True") {
        arr = document.getElementById("hdfFixedColumnText2").value.split(",");
        if (document.getElementById(varGrdCodeControlClientID).value != "") {
            document.getElementById(arr[2]).innerText = "[" + document.getElementById(varGrdCodeControlClientID).value + "] " + ' -  ' + (document.getElementById(varGrdDescriptionControlClientID).value == "&nbsp;" ? "" : document.getElementById(varGrdDescriptionControlClientID).value);
        }
    } else if (document.getElementById("hdfFixedColumnText3") != null && varShowColumnValueInHeader == "True") {
        arr = document.getElementById("hdfFixedColumnText3").value.split(",");
        if (document.getElementById(varGrdCodeControlClientID).value != "") {
            document.getElementById(arr[2]).innerText = "[" + document.getElementById(varGrdCodeControlClientID).value + "] " + ' -  ' + (document.getElementById(varGrdDescriptionControlClientID).value == "&nbsp;" ? "" : document.getElementById(varGrdDescriptionControlClientID).value);
        }
    } else if (document.getElementById("hdfFixedColumnText4") != null && varShowColumnValueInHeader == "True") { arr = document.getElementById("hdfFixedColumnText4").value.split(","); if (document.getElementById(varGrdCodeControlClientID).value != "") { document.getElementById(arr[2]).innerText = "[" + document.getElementById(varGrdCodeControlClientID).value + "] " + ' -  ' + document.getElementById(varGrdDescriptionControlClientID).value; } } else if (document.getElementById("hdfFixedColumnText5") != null && varShowColumnValueInHeader == "True") { arr = document.getElementById("hdfFixedColumnText5").value.split(","); if (document.getElementById(varGrdCodeControlClientID).value != "") { document.getElementById(arr[2]).innerText = "[" + document.getElementById(varGrdCodeControlClientID).value + "] " + ' -  ' + document.getElementById(varGrdDescriptionControlClientID).value; } }
}

function SetItemCode(sender, eventArgs) {
    var grid = sender;
    var MasterTable = grid.get_masterTableView();
    var row = MasterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()];
    editedRow = eventArgs.get_itemIndexHierarchical();
    if (masterTable.get_isItemInserted() == false && sender.isInEditModeByHierarchicalIndex(editedRow) == false) {
        var row = MasterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()];
        if (document.getElementById("hdfFixedColumnText1") != null) {
            arr = document.getElementById("hdfFixedColumnText1").value.split(",");
            if (arr.length == 3) {
                if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) {
                    var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML;
                    var cellDescription = MasterTable.getCellByColumnUniqueName(row, arr[1]).innerHTML;
                    if (cellCode != "&nbsp;") {
                        document.getElementById(arr[2]).innerText = "[" + cellCode + "] " + ' -  ' + (cellDescription == "&nbsp;" ? "" : cellDescription);
                    }
                    else { document.getElementById(arr[2]).innerText = cellDescription; }
                }
                if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[1]) != null && MasterTable.getCellByColumnUniqueName(row, arr[0]) == null) {
                    var cellDescription = MasterTable.getCellByColumnUniqueName(row, arr[1]).innerHTML;
                    document.getElementById(arr[2]).innerText = cellDescription;
                }
            } else if (arr.length == 2) {
                if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) {
                    var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; document.getElementById(arr[1]).innerText = cellCode;
                }
            }
        } if (document.getElementById("hdfFixedColumnText2") != null) {
            arr = document.getElementById("hdfFixedColumnText2").value.split(",");
            if (arr.length == 3) {
                if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) {
                    var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; var cellDescription = MasterTable.getCellByColumnUniqueName(row, arr[1]).innerHTML;
                    if (cellCode != "&nbsp;") {
                        document.getElementById(arr[2]).innerText = "[" + cellCode + "] " + ' -  ' + (cellDescription == "&nbsp;" ? "" : cellDescription);
                    } else { document.getElementById(arr[2]).innerText = cellDescription; }
                } if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[1]) != null)
                { var cellDescription = MasterTable.getCellByColumnUniqueName(row, arr[1]).innerHTML; document.getElementById(arr[2]).innerText = cellDescription; }
            } else if (arr.length == 2) { if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) { var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; document.getElementById(arr[1]).innerText = cellCode; } }
        } if (document.getElementById("hdfFixedColumnText3") != null) { arr = document.getElementById("hdfFixedColumnText3").value.split(","); if (arr.length == 3) { if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) { var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; var cellDescription = MasterTable.getCellByColumnUniqueName(row, arr[1]).innerHTML; if (cellCode != "&nbsp;") { document.getElementById(arr[2]).innerText = "[" + cellCode + "] " + ' -  ' + (cellDescription == "&nbsp;" ? "" : cellDescription); } else { document.getElementById(arr[2]).innerText = cellDescription; } if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[1]) != null) { var cellDescription = MasterTable.getCellByColumnUniqueName(row, arr[1]).innerHTML; document.getElementById(arr[2]).innerText = cellDescription; } } } else if (arr.length == 2) { if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) { var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; document.getElementById(arr[1]).innerText = cellCode; } } } if (document.getElementById("hdfFixedColumnText4") != null) { arr = document.getElementById("hdfFixedColumnText4").value.split(","); if (arr.length == 3) { if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) { var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; var cellDescription = MasterTable.getCellByColumnUniqueName(row, arr[1]).innerHTML; if (cellCode != "&nbsp;") { document.getElementById(arr[2]).innerText = "[" + cellCode + "] " + ' -  ' + (cellDescription == "&nbsp;" ? "" : cellDescription); } else { document.getElementById(arr[2]).innerText = cellDescription; } } } else if (arr.length == 2) { if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) { var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; document.getElementById(arr[1]).innerText = cellCode; } } } if (document.getElementById("hdfFixedColumnText5") != null) { arr = document.getElementById("hdfFixedColumnText5").value.split(","); if (arr.length == 3) { if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) { var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; var cellDescription = MasterTable.getCellByColumnUniqueName(row, arr[1]).innerHTML; if (cellCode != "&nbsp;") { document.getElementById(arr[2]).innerText = "[" + cellCode + "] " + ' -  ' + cellDescription; } else { document.getElementById(arr[2]).innerText = cellDescription; } } } else if (arr.length == 2) { if (arr.length > 1 && MasterTable.getCellByColumnUniqueName(row, arr[0]) != null) { var cellCode = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML; document.getElementById(arr[1]).innerText = cellCode; } } }
    }
}
var varOperator1ClientID = ""; var varOperator2ClientID = ""; var varOperator3ClientID = "";
function Calculation() { args = Calculation.arguments; var varResult = 0; if (document.getElementById(varOperator1ClientID).value != "" && document.getElementById(varOperator2ClientID).value != "" && args[0] != "") { if ((args[0]) == "+") { varResult = document.getElementById(varOperator1ClientID).value + document.getElementById(varOperator2ClientID).value; } if ((args[0]) == "-") { varResult = document.getElementById(varOperator1ClientID).value - document.getElementById(varOperator2ClientID).value; } if ((args[0]) == "*") { varResult = document.getElementById(varOperator1ClientID).value * document.getElementById(varOperator2ClientID).value; } if ((args[0]) == "/") { varResult = document.getElementById(varOperator1ClientID).value / document.getElementById(varOperator2ClientID).value; } args[1].value = varResult.toFixed(parseInt(args[3])); if (args[2] != null) { args[2].value = varResult.toFixed(parseInt(args[3])); } if (document.getElementById(varOperator3ClientID) != null) { if (document.getElementById(varOperator1ClientID).value != "" && document.getElementById(varOperator2ClientID).value != "" && document.getElementById(varOperator3ClientID).value != "") { varResult = (document.getElementById(varOperator1ClientID).value * document.getElementById(varOperator2ClientID).value - document.getElementById(varOperator3ClientID).value); args[2].value = varResult.toFixed(parseInt(args[3])); if (parseInt(args[2].value) == 0 || parseInt(args[2].value) < 0) { args[2].value = (document.getElementById(varOperator1ClientID).value * document.getElementById(varOperator2ClientID).value); document.getElementById(varOperator3ClientID).value = 0; } } if ((document.getElementById(varOperator1ClientID).value == "" || document.getElementById(varOperator1ClientID).value == 0) && document.getElementById(varOperator3ClientID).value != "") { var varInput3 = $find(varOperator3ClientID); varInput3.set_value(0); } } } else { args[1].value = 0; if (args[2] != null) { args[2].value = 0; } } }
var varOperator1ClientID = ""; var varOperator2ClientID = ""; var varOperator3ClientID = "";
function CalculationAmount() { args = CalculationAmount.arguments; var varResult = 0; var varInput1 = $find(varOperator1ClientID); var varInput2 = $find(varOperator2ClientID); var varInput3 = $find(varOperator3ClientID); if (varOperator1ClientID == args[0] && varInput2.get_value() != "") { varInput3.set_value(((varInput1.get_value() * varInput2.get_value()).toFixed(parseInt(args[1])))); } else if (varOperator2ClientID == args[0] && varInput1.get_value() != "") { varInput3.set_value(((varInput1.get_value() * varInput2.get_value()).toFixed(parseInt(args[1])))); } else if (varOperator3ClientID == args[0] && varInput1.get_value() != "") { varInput2.set_value(((varInput3.get_value() / varInput1.get_value()).toFixed(parseInt(args[1])))); } }
function RaiseCommand(sender, args) { if (args != null) { args.set_cancel(true); } }

function ShowColumnValueInHeader(varGridID, varCode, varDescription) {

    if (document.getElementById("hdfFixedColumnText1") != null) {
        var a = document.getElementById(varGridID);
        arr = document.getElementById("hdfFixedColumnText1").value.split(",");
        if (varCode == "" && varDescription == "") {
            document.getElementById(arr[2]).innerText = "";
        }
        else {
            document.getElementById(arr[2]).innerText = "[" + varCode + "] " + ' -  ' + varDescription;
        }

    }
    else if (document.getElementById("hdfFixedColumnText2") != null) {
        arr = document.getElementById("hdfFixedColumnText2").value.split(",");
        if (varCode == "" && varDescription == "") {
            document.getElementById(arr[2]).innerText = "";
        }
        else {
            document.getElementById(arr[2]).innerText = "[" + varCode + "] " + ' -  ' + varDescription;
        }

    } else if (document.getElementById("hdfFixedColumnText3") != null) {
        arr = document.getElementById("hdfFixedColumnText3").value.split(",");
        if (varCode == "" && varDescription == "") {
            document.getElementById(arr[2]).innerText = "";
        }
        else {
            document.getElementById(arr[2]).innerText = "[" + varCode + "] " + ' -  ' + varDescription;
        }
    } else if (document.getElementById("hdfFixedColumnText4") != null) {
        arr = document.getElementById("hdfFixedColumnText4").value.split(",");
        if (varCode == "" && varDescription == "") {
            document.getElementById(arr[2]).innerText = "";
        }
        else {
            document.getElementById(arr[2]).innerText = "[" + varCode + "] " + ' -  ' + varDescription;
        }
    }
    else if (document.getElementById("hdfFixedColumnText5") != null) {
        arr = document.getElementById("hdfFixedColumnText5").value.split(",");
        if (varCode == "" && varDescription == "") {
            document.getElementById(arr[2]).innerText = "";
        }
        else {
            document.getElementById(arr[2]).innerText = "[" + varCode + "] " + ' -  ' + varDescription;
        }
    }
}

function ClientShow(sender) { var varWindowName = sender.get_name(); if (varWindowName == "rdWinSearchComponent") { sender.maximize(true); sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.None); sender.set_visibleStatusbar(false); sender.set_visibleTitlebar(true); } else if (varWindowName == "rdWinAddressContact" || varWindowName == "rdWinTCD") { sender.setSize(800, 800); sender.center(true); sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close); sender.set_visibleTitlebar(true); sender.set_visibleStatusbar(false); } else if (varWindowName == "rdWinEarning") { sender.setSize(1500, 1500); sender.center(true); sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close); sender.set_visibleTitlebar(true); sender.set_visibleStatusbar(false); } else if (varWindowName == "rdWindDiscountLogin") { sender.setSize(800, 800); sender.center(true); sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close); sender.set_visibleTitlebar(true); sender.set_visibleStatusbar(false); sender.set_modal(true); } else if (varWindowName == "rdWinLinkPage") { sender.set_visibleStatusbar(false); sender.set_visibleTitlebar(false); sender.maximize(true); } else if (varWindowName == "rdWinCostCenter") { sender.setSize(800, 800); sender.center(true); sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close); sender.set_visibleTitlebar(true); sender.set_visibleStatusbar(false); } else { sender.maximize(true); sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.None); sender.set_visibleStatusbar(false); sender.set_visibleTitlebar(false); } }
function ExitApplication1() { if (event.keyCode == 27 || event.keyCode == 13) { if (confirm(document.getElementById("hdfMsg1").value)) { window.open("", "_top", "resizable, maximized"); window.top.opener = "_self"; window.top.close(); } else { return false; } } else { return false; } }
function ExitApplication() { if (confirm(document.getElementById("hdfMsg1").value)) { window.open("", "_top", "resizable, maximized"); window.top.opener = "_self"; window.top.close(); } else { return false; } }
var tabStrip; var tab;
function ActivateTab(RadTabStripID, RadMultiPagID, value) { tabStrip = $find(RadTabStripID); rdMultipage = $find(RadMultiPagID); if (event.shiftKey == true) { tab = tabStrip.findTabByValue(1); tab.setSelectedIndex = 0; tab._setHighlight; tab.set_selected(true); rdMultipage.set_selectedIndex(0) } else { var tab = tabStrip.findTabByValue(parseInt(value)); } if (tab != null) { tab.set_selected(true); return true; } }
function Open_Help_Page() { var oWnd = GetRadWindow().get_windowManager().open("pg_mc_Help.aspx", "rdWinHelp"); ClientShow(oWnd); }
function Open_Language_Setting_Window_ForAddCont(SoftwareSubComponentID, ModuleID, ModuleReferenceID, AttributeID, InfotypeID) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_general_ULanguageSettingForAddCont.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID + "&ModuleID=" + ModuleID + "&ModuleReferenceID=" + ModuleReferenceID + "&AttributeID=" + AttributeID + "&InfotypeID=" + InfotypeID, "rdWinAddContLang"); oWnd.moveTo(0, 0); ClientShow(oWnd); }
function Open_Language_Setting_Window_ForAddCont(SoftwareSubComponentID, ModuleID, ModuleReferenceID, AttributeID, InfotypeID) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_general_ULanguageSettingForAddCont.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID + "&ModuleID=" + ModuleID + "&ModuleReferenceID=" + ModuleReferenceID + "&AttributeID=" + AttributeID + "&InfotypeID=" + InfotypeID, "rdWinAddContLang2"); oWnd.moveTo(0, 0); ClientShow(oWnd); }
function Open_Language_Setting_Window(SoftwareComponentID, SoftwareSubComponentID, ModuleID, ModuleReferenceID, SerialNo, IsHeader, varSituationID) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_general_ULanguageSetting.aspx?SoftwareComponentID=" + SoftwareComponentID + "&SoftwareSubComponentID=" + SoftwareSubComponentID + "&ModuleID=" + ModuleID + "&ModuleReferenceID=" + ModuleReferenceID + "&ModuleSerialNo=" + SerialNo + "&IsHeader=" + IsHeader + "&SituationID=" + varSituationID, "rdWinLanguage"); oWnd.moveTo(0, 0); ClientShow(oWnd); }
function Open_CommonAddressDetailWindow(varModuleSSCID, varInfoType, varSSCID, varClassID, ModuleID, ModuleReferenceID, SerialNo, SupplierType, varClassCode, varDescription) {
    var oWnd = GetRadWindow().get_windowManager().open("General/pg_MClassDetailInformation.aspx?ModuleSSCID=" + varModuleSSCID + "&InfoType=" + varInfoType + "&SSCID=" + varSSCID + "&ClassID=" + varClassID + "&ModuleID=" + ModuleID + "&ModuleReferenceID=" + ModuleReferenceID + "&SerialNo=" + SerialNo + "&Type= " + SupplierType + "&Code= " + varClassCode + "&Description= " + varDescription, "rdWinAddressContact1"); ClientShow(oWnd);
}
function Open_CommonItemLevelTCDWindow(varSSCID, varModuleDetailID, varModuleReferenceID, varTransactionDate, varGroupTCDID, varGroupTCDCode, varGroupTCD, varTotalAmount, varRowIndex, varTCDLevel, varTCDType) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_fi_acc_Common_TCDDetail.aspx?SSCID=" + varSSCID + "&ModuleDetailID=" + varModuleDetailID + "&ModuleReferenceID=" + varModuleReferenceID + "&TransactionDate=" + varTransactionDate + "&GroupTCDID=" + varGroupTCDID + "&GroupTCDCode=" + varGroupTCDCode + "&GroupTCD=" + varGroupTCD + "&TotalAmount=" + varTotalAmount + "&SerialNo=" + varRowIndex + "&TCDLevel=" + varTCDLevel + "&TCDType=" + varTCDType, "rdWindTCD1"); ClientShow(oWnd); }
function Open_ScanDocument(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varOrganizationUnitID) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_General_MScanClassDetailInformation.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&OrganizationUnitID=" + varOrganizationUnitID, "rdWinScanDocument"); ClientShow(oWnd); }
function Open_EmployeeEarningWindow(varOtherPaymentDeductionID, varRowIndex, varOrganizationUnitID, varModuleDetailID, varReferenceID, varEmployeeID, varCalenderID, varCalenderPeriodID, varAmount, varAmount_Original) {
    var oWnd = GetRadWindow().get_windowManager().open("Account/pg_pm_acc_TProcessEmployeeEarning.aspx?OtherPaymentDeductionID=" + varOtherPaymentDeductionID + "&RowIndex=" + varRowIndex + "&OrganizationUnitID=" + varOrganizationUnitID + "&ModuleDetailID=" + varModuleDetailID + "&ReferenceID=" + varReferenceID + "&EmployeeID=" + varEmployeeID + "&CalenderID=" + varCalenderID + "&CalenderPeriodID=" + varCalenderPeriodID + "&Amount=" + varAmount + " &OriginalAmount=" + varAmount_Original, "rdWinDeduction");
    oWnd.add_close(CallRdWinButton_Employee);
    oWnd.setActive(true);
    ClientShow(oWnd);
}
function Open_EmployeeEarningWindow_Vacation(varOtherPaymentDeductionID, varRowIndex, varOrganizationUnitID, varModuleDetailID, varReferenceID, varEmployeeID, varCalenderID, varCalenderPeriodID, varAmount, varAmount_Original) {
    var oWnd = GetRadWindow().get_windowManager().open("HR/pg_pm_hr_TVacation_Link.aspx?OtherPaymentDeductionID=" + varOtherPaymentDeductionID + "&RowIndex=" + varRowIndex + "&OrganizationUnitID=" + varOrganizationUnitID + "&ModuleDetailID=" + varModuleDetailID + "&ReferenceID=" + varReferenceID + "&EmployeeID=" + varEmployeeID + "&CalenderID=" + varCalenderID + "&CalenderPeriodID=" + varCalenderPeriodID + "&Amount=" + varAmount + " &OriginalAmount=" + varAmount_Original, "rdWinDeduction");
    oWnd.add_close(CallRdWinButton_Employee);
    oWnd.setActive(true);
    ClientShow(oWnd);
}
function Open_CostCenterDetailWindow(varRowIndex, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varPartyCode, varParty, varNetAmount, varDebitCreditID, varSingleCostCenter) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_ctrl_Common_CostCenterDetail.aspx?RowIndex=" + varRowIndex + "&RefDocSoftwareSubComponentID=" + varRefDocSoftwareSubComponentID + "&RefDocID=" + varRefDocID + "&RefDocReferenceID=" + varRefDocReferenceID + "&RefDocDetailID=" + varRefDocDetailID + "&PartyCode=" + varPartyCode + "&Party=" + varParty + "&NetAmount=" + varNetAmount + "&DebitCreditID=" + varDebitCreditID + "&Single=" + varSingleCostCenter, "rdWinCostCenter1"); ClientShow(oWnd); }
function Open_Collection_Information(varModuleID, varModuleReferenceID, varOpeningBalanceRent) { var oWnd = GetRadWindow().get_windowManager().open("RealEstate/pg_re_TContract_Collection.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&OpeningBalanceRent=" + varOpeningBalanceRent, "rdWinCostCenter1"); ClientShow(oWnd); }
function Open_ImageDetailWindow(varRowIndex, varModuleSoftwareSubComponent) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_Common_UploadImage.aspx?RowIndex=" + varRowIndex + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent, "rdWinUploadImage"); oWnd.add_close(CallRdWinButton); oWnd.setActive(true); ClientShow(oWnd); }
function Open_FileDetailWindow(varRowIndex, varModuleSoftwareSubComponent) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_General_TUploadFiles.aspx?RowIndex=" + varRowIndex + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent, "rdWinUploadFiles"); oWnd.add_close(CallRdWinButton); oWnd.setActive(true); ClientShow(oWnd); }
function CallRdWinButton(sender, args) { if (args.get_argument() != null) { if (args.get_argument()[0] == false) { document.getElementById("hdfSoftwareSubComponentID").value = "5,0"; document.getElementById("btnrdwinClose").click(); } else if (args.get_argument()[0] == true) { document.getElementById("hdfSoftwareSubComponentID").value = "5,1"; document.getElementById("btnrdwinClose").click(); } } }
function Download_Window(FileName) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_General_DownloadFiles.aspx?filename=" + FileName, "rdWinDownLoadFiles"); ClientShow(oWnd); }
function Open_Common_AvailiblityRule(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_Common_AvailabilityRule.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinAvailibilityRule"); ClientShow(oWnd); }
function Open_Report_Viewer(SoftwareSubComponentID) { var oWnd = GetRadWindow().get_windowManager().open("pg_mc_ReportViewer.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinReport_Viewer"); ClientShow(oWnd); }
function Open_Report_Viewer_LinkReport(SoftwareSubComponentID) { var oWnd = GetRadWindow().get_windowManager().open("pg_mc_ReportViewer_LinkReport.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinLinkReport_Viewer"); ClientShow(oWnd); }
function CallRdWinButton_Employee(sender, args) { if (args.get_argument() != null) { document.getElementById("hdfSoftwareSubComponentID").value = "5," + args.get_argument()[0] + ""; document.getElementById("btnrdwinClose").click(); } }
function Open_DiscountUserLoginWindow(varLoginCompanyID, varOrganizationUnitID) { var oWnd = GetRadWindow().get_windowManager().open("General/pg_mc_DiscountUserLogin.aspx?LoginCompanyID=" + varLoginCompanyID + "&OrganizationUnitID=" + varOrganizationUnitID, "rdWindDiscountLogin"); ClientShow(oWnd); }
var grid; var row; var MasterTable; var cell; var Url; var varConfirmMSG;
function GetSelectedItemIndex(sender, eventArgs) { grid = sender; MasterTable = grid.get_masterTableView(); row = MasterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()]; cell = MasterTable.getCellByColumnUniqueName(row, "InvoiceNumber").innerHTML; }
function ViewVoucherDetail_KeyDown(sender, eventArgs) { if (event.keyCode == 13) { OpenInvoiceNumberForm(MasterTable, cell); } }
function ViewVoucherDetail_RowClick(sender, eventArgs) {
    grid = sender; MasterTable = grid.get_masterTableView();
    row = MasterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()];
    cell = MasterTable.getCellByColumnUniqueName(row, "InvoiceNumber").innerHTML;
    OpenInvoiceNumberForm(MasterTable, cell);
}
function OpenInvoiceNumberForm(MasterTable, cell) { Url = document.getElementById("hdfUrl").value; varConfirmMSG = document.getElementById("hdfConfirmMSG").value; if (Url != "") { if (Url.indexOf("?") == -1) { var oManager = GetRadWindow().get_windowManager(); oWnd = oManager.open(Url + "?TransactionNumber=" + cell, "rdWinInvoiceNumber"); oWnd.moveTo(0, 0); ClientShow(oWnd); } else { var oManager = GetRadWindow().get_windowManager(); oWnd = oManager.open(Url + "&TransactionNumber=" + cell, "rdWinInvoiceNumber"); oWnd.moveTo(0, 0); ClientShow(oWnd); } } }
function Close_Search_Component_Window(sender, args) { if (args.get_argument() != null) { if (args.get_argument()[1] != null) { if (document.getElementById("hdfSoftwareSubComponentID") != null) { document.getElementById("hdfSoftwareSubComponentID").value = "1," + args.get_argument()[0] + ",true"; document.getElementById("btnrdwinClose").click(); } } else { if (document.getElementById("hdfSoftwareSubComponentID") != null) { document.getElementById("hdfSoftwareSubComponentID").value = "1," + args.get_argument()[0]; document.getElementById("btnrdwinClose").click(); } } } }
document.onmousedown = function (e) { if (navigator.appName == "Microsoft Internet Explorer") { if (document.all) { var message = "Sorry, this function is disabled.\n\n"; message += "This page is copyrighted, and "; message += "all content is protected."; if (event.button == 2 || event.button == 3 || event.button == 6) { alert(message); return false; } } if (document.layers) { if (e.which == 3) { alert(message); return false; } } } else if (navigator.appName == "Netscape") { var message = "Sorry, this function is disabled.\n\n"; message += "This page is copyrighted, and "; message += "all content is protected."; if (event.button == 2 || event.button == 3 || event.button == 6) { alert(message); return false; } } }
if (document.layers) { document.captureEvents(Event.MOUSEDOWN); }
function OnRequestStart(sender, args) { }
function OnResponseEnd(sender, args) { var varOperationButtonTop = document.getElementById("pnlOperationButton_Top"); var varNavigationButtonTop = document.getElementById("pnlNavigationButton_Top"); var varOperationButton = document.getElementById("pnlOperationButton"); var varNavigationButton = document.getElementById("pnlNavigationButton"); if (varOperationButtonTop != null) { varOperationButtonTop.disabled = false; for (i = 0; i < varOperationButtonTop.children.length; i++) { if ((varOperationButtonTop.children[i].id) != "") { var varObject = document.getElementById(varOperationButtonTop.children[i].id); if (varObject != null && varObject.name == "1") { varObject.disabled = false; } } } } if (varNavigationButtonTop != null) { varNavigationButtonTop.disabled = false; for (i = 0; i < varNavigationButtonTop.children.length; i++) { if ((varNavigationButtonTop.children[i].id)) { var varObject = document.getElementById(varNavigationButtonTop.children[i].id); if (varObject != null && varObject.lang == "1") { varObject.disabled = false; } } } } if (varOperationButton != null) { varOperationButton.disabled = false; for (i = 0; i < varOperationButton.children.length; i++) { if ((varOperationButton.children[i].id) != "") { var varObject = document.getElementById(varOperationButton.children[i].id); if (varObject != null && varObject.name == "1") { varObject.disabled = false; } } } } if (varNavigationButton != null) { varNavigationButton.disabled = false; for (i = 0; i < varNavigationButton.children.length; i++) { if ((varNavigationButton.children[i].id) != "") { var varObject = document.getElementById(varNavigationButton.children[i].id); if (varObject != null && varObject.lang == "1") { varObject.disabled = false; } } } } }
function centerElementOnScreen(element) { var scrollTop = document.body.scrollTop; var scrollLeft = document.body.scrollLeft; var viewPortHeight = document.body.clientHeight; var viewPortWidth = document.body.clientWidth; if (document.compatMode == "CSS1Compat") { viewPortHeight = document.documentElement.clientHeight; viewPortWidth = document.documentElement.clientWidth; scrollTop = document.documentElement.scrollTop; scrollLeft = document.documentElement.scrollLeft; } var topOffset = Math.ceil(viewPortHeight / 2 - element.offsetHeight / 2); var leftOffset = Math.ceil(viewPortWidth / 2 - element.offsetWidth / 2); var top = scrollTop + topOffset - 40; var left = scrollLeft + leftOffset - 70; element.style.position = "absolute"; element.style.top = top + "px"; element.style.left = left + "px"; var varOperationButtonTop = document.getElementById("pnlOperationButton_Top"); var varNavigationButtonTop = document.getElementById("pnlNavigationButton_Top"); var varOperationButton = document.getElementById("pnlOperationButton"); var varNavigationButton = document.getElementById("pnlNavigationButton"); if (varOperationButtonTop != null) { varOperationButtonTop.disabled = true; for (i = 0; i < varOperationButtonTop.children.length; i++) { if ((varOperationButtonTop.children[i].id) != "") { var varObject = document.getElementById(varOperationButtonTop.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.name = "1" } } } } if (varNavigationButtonTop != null) { varNavigationButtonTop.disabled = true; for (i = 0; i < varNavigationButtonTop.children.length; i++) { if ((varNavigationButtonTop.children[i].id) != "") { var varObject = document.getElementById(varNavigationButtonTop.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.lang = "1" } } } } if (varOperationButton != null) { varOperationButton.disabled = true; for (i = 0; i < varOperationButton.children.length; i++) { if ((varOperationButton.children[i].id) != "") { var varObject = document.getElementById(varOperationButton.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.name = "1" } } } } if (varNavigationButton != null) { varNavigationButton.disabled = true; for (i = 0; i < varNavigationButton.children.length; i++) { if ((varNavigationButton.children[i].id) != "") { var varObject = document.getElementById(varNavigationButton.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.lang = "1" } } } } }
/*Grid script*/
var masterTable; var Mastergrid; var editedRow; function GetGridObject(sender, eventArgs) { masterTable = sender.get_masterTableView(); Mastergrid = sender; }
function AddNewRow(grd) { var Grid = $find(grd.id); masterTable = Grid.get_masterTableView(); if (masterTable.get_dataItems().length == 0 && masterTable.get_isItemInserted() == false) { masterTable.fireCommand("InitInsert", 0); } }
function Scroll(sender, eventArgs) { eventArgs.scrollControl.scrollLeft = 0; }
function InsertAndCancel(grd, index, itemCount, eventArgs) {
    var Grid = $find(grd); masterTable = Grid.get_masterTableView();
    if (event.keyCode == 27) {
        masterTable.cancelInsert();
        event.keyCode = 0; Grid.focus;
    }
    if (event.keyCode == 89 && event.ctrlKey == true) { fireCommand(grd, index, itemCount); }
}
function fireCommand(grd, index, itemCount) { var Grid = $find(grd); masterTable = Grid.get_masterTableView(); if (index == -1) { masterTable.fireCommand("PerformInsert"); } else { masterTable.fireCommand("Update", index); } }
function MoveRight(grd, index, itemCount) { if (event.keyCode == 9 && event.shiftKey == false) { fireCommand(grd, index, itemCount); } }
function AddNewItem(index, itemCount) { if (index == -1 || parseInt(index) + 1 == itemCount) { masterTable.fireCommand("InitInsert"); } }
function GetItemIndex(sender, eventArgs) { editedRow = eventArgs.get_itemIndexHierarchical(); if (masterTable.PageCount > 1) { if ((parseInt(editedRow) + 1) == masterTable.PageSize) { document.getElementById("hdfSoftwareSubComponentID").value = parseInt(editedRow) + 1; document.getElementById("btnGetData").click(); } if (editedRow == 0 && event.keyCode != 71) { document.getElementById("hdfSoftwareSubComponentID").value = editedRow; document.getElementById("btnGetData").click(); } } var grid = document.getElementById("grdItemInformation"); }
var varItemEdited = false;
function UpdateClick(sender, eventArgs) { masterTable = sender.get_masterTableView(); Mastergrid = sender; if (masterTable.get_isItemInserted() == false && Mastergrid._editIndexes.length == 0) { if (event.keyCode == 69 && event.shiftKey == true) { if (editedRow != null) { if (masterTable._dataItems[editedRow]._element.cells[0].childNodes[0].disabled == false) { masterTable.fireCommand("Edit", editedRow); varItemEdited = true; } } } if (event.keyCode == 68 && event.shiftKey == true) { if (editedRow != null) { masterTable.fireCommand("Delete", editedRow); } } } if (event.keyCode == 85 && event.shiftKey == true) { if (editedRow != null) { masterTable.fireCommand("Update", editedRow); } } }
function GridEditUpdateDelete(keycode, masterTable, Mastergrid) { if (editedRow != null) { if ((keycode == 49 || keycode == 97) && event.ctrlKey == true) { if (masterTable.get_isItemInserted() == true) { masterTable.fireCommand("PerformInsert"); } else if (masterTable.get_isItemInserted() == false && Mastergrid._editIndexes.length != 0) { masterTable.fireCommand("Update", editedRow); } } else if (masterTable.get_isItemInserted() == false && Mastergrid._editIndexes.length == 0 && (keycode == 50 || keycode == 98) && event.ctrlKey == true) { if (masterTable._dataItems[editedRow]._element.cells[0].childNodes[0].disabled == false) { masterTable.fireCommand("Edit", editedRow); } } else if ((masterTable.get_isItemInserted() == true || Mastergrid._editIndexes.length != 0) && (keycode == 51 || keycode == 99) && event.ctrlKey == true) { if (masterTable.get_isItemInserted() == true) { masterTable.cancelInsert(); } else { masterTable.cancelUpdate(editedRow); } } else if (masterTable.get_isItemInserted() == false && Mastergrid._editIndexes.length == 0 && (keycode == 52 || keycode == 100) && event.ctrlKey == true) { masterTable.fireCommand("Delete", editedRow); } } }
function GetActualRate() { var args = GetActualRate.arguments; if (args[0].value != "" && args[1].value != "") { args[2].value = args[0].value * args[1].value; } }

/*Grid script*/

/*Link Page*/
function Open_Multiple_Customer_Information(varModuleID, varModuleReferenceID, varOrganizationUnitID) { var oWnd = GetRadWindow().get_windowManager().open("RealEstate/pg_re_TContract_MultipleCustomer_Info.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID, "rdWinLinkPage_Multiple_Customer_Information"); ClientShow(oWnd); }
function Open_InvoiceDetail(varModuleID, varModuleReferenceID, varTransactionNumber, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_fi_acc_TBankCreditInvoiceDetail.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&TransactionNumber=" + varTransactionNumber + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_InvoiceDetail"); ClientShow(oWnd); }
function Open_BudgetVsActualsAccount(varModuleID, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_fi_ma_MBudgetVsActuals.aspx?ModuleID=" + varModuleID + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_BudgetVsActualsAccount"); ClientShow(oWnd); }
function Open_General_Ledger_Account_CompanyConfiguration(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varChartOfAccountID, varControlAccountTypeID) { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_acc_MGeneralLedgerAccount_CompanyInfo.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID + "&ChartOfAccountID=" + varChartOfAccountID + "&ControlAccountTypeID=" + varControlAccountTypeID, "rdWinLinkPage_General_Ledger_Account_CompanyConfiguration"); ClientShow(oWnd); }
function Open_General_Ledger_Account_CostCenterConfiguration(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_acc_MGeneralLedgerAccount_CostCenterConfiguration.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_General_Ledger_Account_CostCenterConfiguration"); ClientShow(oWnd); }
function Open_General_Ledger_Account_AvailiblityRule(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varChartOfAccountID) { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_acc_MGeneralLedgerAccount_AvailabilityRule.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID + "&ChartOfAccountID=" + varChartOfAccountID, "rdWinLinkPage_General_Ledger_Account_AvailiblityRule"); ClientShow(oWnd); }
function Open_General_Ledger_Account_AccountInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_acc_MGeneralLedgerAccount_AutoPostingAccountRuleDefination.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_General_Ledger_Account_AccountInformation"); ClientShow(oWnd); }
function Open_System_Configuration_HRConfig() { var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_Admin_USystemConfiguration_HRConfig.aspx", "rdWinLinkPage_System_Configuration_HRConfig"); ClientShow(oWnd); }
function Open_Company_CompanyCreditConfig(varModuleID, varCode, varDescription, varModuleSoftwareSubComponentID) { var oWnd = GetRadWindow().get_windowManager().open("Finance/pg_fi_MCompany_Credit_Configuration.aspx?ModuleID=" + varModuleID + "&code=" + varCode + "&description=" + varDescription + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID, "rdWinLinkPage_Company_CompanyCreditConfig"); ClientShow(oWnd); }
function Open_Leave_Process(varModuleID, varCode, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_TLeaveProcess.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Leave_Process"); ClientShow(oWnd); }
function Open_DocumentDetailWindow(varLoanAdvanceSetupID, varLoanAdvanceApplicationID, varFromLoan) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_TEmployeeLoanAdvanceApplication_RequiredDocuments.aspx?LoanAdvanceSetupID=" + varLoanAdvanceSetupID + "&LoanAdvanceApplicationID=" + varLoanAdvanceApplicationID + "&varFromLoan=" + varFromLoan, "rdWinLinkPage_Open_DocumentDetailWindow"); ClientShow(oWnd); }
function Open_SupportingDocumentDetail(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MSupportingDocumentDetail.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_SupportingDocumentDetail"); ClientShow(oWnd); }
function Open_Employee_Family_SpDate(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MEmployee_FAMI_SPDate.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Employee_Family_SpDate"); ClientShow(oWnd); }
function Open_Employee_ID_Lang(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MEmployee_ID_Lang.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_Employee_ID_Lang"); ClientShow(oWnd); }
function Open_EmployeeReplacement(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MEmployeeReplacement.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement"); ClientShow(oWnd); }
function Open_Employee_Qual_Exp_Training(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MEmployee_Qual_Exp_Training.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Employee_Qual_Exp_Training"); ClientShow(oWnd); }
function Open_AssignEmployee_To_PurchasingGroup(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MAssignEmployeeToPurchasingGroup.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_AssignEmployee_To_PurchasingGroup"); ClientShow(oWnd); }
function Open_Customer_Advance() { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_rm_acc_TCustomerAdvanceReceipt.aspx", "rdWinLinkPage_CustomerAdvance"); ClientShow(oWnd); }
function Open_Customer_DebitCredit_Note() { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_rm_acc_TCustomerDebitCreditNote.aspx", "rdWinLinkPage_Customer_DebitCredit_Note"); ClientShow(oWnd); }
function Open_Customer_AdjustmentVoucher() { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_rm_acc_TCustomerAdjustmentVoucher.aspx", "rdWinLinkPage_CustomerAdjustmentVoucher"); ClientShow(oWnd); }
function Open_Supplier_Advance() { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_pm_acc_TSupplierAdvance.aspx", "rdWinLinkPage_SupplierAdvance"); ClientShow(oWnd); }
function Open_Supplier_DebitCredit_Note() { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_pm_acc_TSupplierDebitCreditNote.aspx", "rdWinLinkPage_Supplier_DebitCredit_Note"); ClientShow(oWnd); }
function Open_Supplier_AdjustmentVoucher() { var oWnd = GetRadWindow().get_windowManager().open("Account/pg_pm_acc_TSupplierAdjustmentVoucher.aspx", "rdWinLinkPage_SupplierAdjustmentVoucher"); ClientShow(oWnd); }
function Open_LumpSum() { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MLampsumDefine.aspx", "rdWinLinkPage_LumpSum"); ClientShow(oWnd); }
function Open_LumpSum_SalaryStructureWise() { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MLumpsumDefine_SalaryStructureWise.aspx", "rdWinLinkPage_LumpSum_SalaryStructureWise"); ClientShow(oWnd); }
function Open_Employee_SalesComm_HierarchyConfirgation(varModuleID, varCode, varDescription, varAmendmentNo, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MEmployeeSalesCommission_HierarchyConfirgation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&AmendmentNo=" + varAmendmentNo + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Employee_SalesComm_HierarchyConfirgation"); ClientShow(oWnd); }
function Open_Supplier_OpeningBalanceDocumentWindow(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_TOpeningBalanceDocument.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Supplier_OpeningBalanceDocumentWindow"); ClientShow(oWnd); }
function Open_Supplier_PurchasingInformation_New(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID)
{ var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MSupplier_PurchasingInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Supplier_PurchasingInformation"); ClientShow(oWnd); }
function Open_Supplier_PaymentControl(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MSupplier_PaymentControl.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Supplier_PaymentControl"); ClientShow(oWnd); }
function Open_Supplier_BankInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MSupplier_BankInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Supplier_BankInformation"); ClientShow(oWnd); }
function Open_Supplier_BranchInformation_NEW(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MBranchInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Supplier_BranchInformation"); ClientShow(oWnd); }
function Open_Supplier_AccountingInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MSupplier_AccountingInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Supplier_AccountingInformation"); ClientShow(oWnd); }
function Open_Supplier_PortalInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MSupplier_PortalInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Supplier_PortalInformation"); ClientShow(oWnd); }
function Open_ItemType_SetNumberingSystem() { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItemType_NumberingSystem.aspx", "rdWinLinkPage_ItemType_SetNumberingSystem"); ClientShow(oWnd); }
function Open_Item_CompanyConfigurationWindow(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_CompanyConfiguration.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_CompanyConfigurationWindow"); ClientShow(oWnd); }
function Open_System_Configuration_SettingWindow(varSystemConfigurationTypeID, varBusinessUnitID, varSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_Admin_USystemConfiguration_ConfigurationSetting.aspx?SystemConfigurationTypeID=" + varSystemConfigurationTypeID + "&BusinessUnitID=" + varBusinessUnitID + "&SoftwareSubcomponentID=" + varSoftwareSubcomponentID, "rdWinLinkPage_System_Configuration_SettingWindow"); ClientShow(oWnd); }
function Open_Item_OrganizationUnitConfigurationWindow(varItemID, varItemCode, varItemDescription, varItemTypeID, varItemTypeCode, varItemType) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_OUConfiguration.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription + "&ItemTypeID=" + varItemTypeID + " &ItemTypeCode=" + varItemTypeCode + " &ItemType=" + varItemType, "rdWinLinkPage_Item_OrganizationUnitConfigurationWindow"); ClientShow(oWnd); }
function Open_Item_AttributeDetailWindow(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_AttributeDetail.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_AttributeDetailWindow"); ClientShow(oWnd); }
function Open_Item_OrganizationLevelWindow(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_OrganizationLevel.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_OrganizationLevelWindow"); ClientShow(oWnd); }
function Open_Item_PurchasingInformationWindow(varItemID, varItemCode, varItemDescription, varBaseUOMDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_PurchasingInformation.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription + "&BaseUOMDesc=" + varBaseUOMDescription, "rdWinLinkPage_Item_PurchasingInformationWindow"); ClientShow(oWnd); }
function Open_Item_SalesInformationWindow(varItemID, varItemCode, varItemDescription, varBaseUOMID, varBaseUOMCode, varBaseUOMDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_SalesInformation.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription + "&BaseUOMID=" + varBaseUOMID + "&BaseUOMCode=" + varBaseUOMCode + "&BaseUOM=" + varBaseUOMDescription, "rdWinLinkPage_Item_SalesInformationWindow"); ClientShow(oWnd); }
function Open_Item_SalesGeneralOrganizationUnitWindow(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_SalesGeneralOrganizationUnit.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_SalesGeneralOrganizationUnitWindow"); ClientShow(oWnd); }
function Open_Item_InheritWindow(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_Inherit.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_InheritWindow"); ClientShow(oWnd); }
function Open_Item_WarehouseManagementInformationWindow() { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_WarehouseManagement.aspx?", "rdWinLinkPage_Item_WarehouseManagementInformationWindow"); ClientShow(oWnd); }
function Open_Item_ConsumptionWindow(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_Consumption.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_ConsumptionWindow"); ClientShow(oWnd); }
function Open_Item_InquireStockWindow(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_InquireStock.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_InquireStockWindow"); ClientShow(oWnd); }
function Open_Item_Locking(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_TItem_Locking.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_Locking"); ClientShow(oWnd); }
function Open_Item_Configuration(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_Configuration.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_Configuration"); ClientShow(oWnd); }
function Open_Item_ReorderConfiguration(varItemID, varItemCode, varItemDescription) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MItem_ReorderConfiguration.aspx?ItemID=" + varItemID + "&Code=" + varItemCode + "&Description=" + varItemDescription, "rdWinLinkPage_Item_ReorderConfiguration"); ClientShow(oWnd); }
function Open_Customer_AccountInfo(varCustomerID, varCustomerCode, varCustomerDescription) { var oWnd = GetRadWindow().get_windowManager().open("SalesDistribution/pg_sd_MCustomer_AccountInformation.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage_Customer_AccountInfo"); ClientShow(oWnd); }
function Open_Customer_PortalInfo(varCustomerID, varCustomerCode, varCustomerDescription) { var oWnd = GetRadWindow().get_windowManager().open("SalesDistribution/pg_sd_MCustomer_PortalInformation.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage_Customer_PortalInfo"); ClientShow(oWnd); }
function Open_Customer_CreditConfiguration(varCustomerID, varCustomerCode, varCustomerDescription, varCustomerCreditLimit) { var oWnd = GetRadWindow().get_windowManager().open("SalesDistribution/pg_sd_MCustomer_CreditConfiguration.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription + "&CustomerCreditLimit=" + varCustomerCreditLimit, "rdWinLinkPage_Customer_CreditConfiguration"); ClientShow(oWnd); }
function Open_OpeningBalanceDocument(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_TOpeningBalanceDocument.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_OpeningBalanceDocument"); ClientShow(oWnd); }
function Open_Customer_BranchInformation(varCustomerID, varCustomerCode, varCustomerDescription) { var oWnd = GetRadWindow().get_windowManager().open("SalesDistribution/pg_sd_MCustomer_BranchInformation.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage_Customer_BranchInformation"); ClientShow(oWnd); }
function Open_CompanyLevel(varCustomerID, varCustomerCode, varCustomerDescription, varSSCID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_TOpeningBalanceDocument.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription + "&SSCID=" + varSSCID, "rdWinLinkPage_CompanyLevel"); ClientShow(oWnd); }
function Open_Customer_SalesManMapping(varCustomerID, varCustomerCode, varCustomerDescription) { var oWnd = GetRadWindow().get_windowManager().open("SalesDistribution/pg_sd_MCustomer_SalesManMapping.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage_Customer_SalesManMapping"); ClientShow(oWnd); }
function Open_SysConfig_SalesAndDistribution(varCompanyID) { var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_Admin_USystemConfiguration_SDConfig.aspx?CompanyID=" + varCompanyID, "rdWinLinkPage_SysConfig_SalesAndDistribution"); ClientShow(oWnd); }
function Open_PriceListInputForm(varSoftwareSubComponentID) { var oWnd = GetRadWindow().get_windowManager().open("Reports/pg_rpt_sd_Sales.aspx?SoftwareSubComponentID=" + varSoftwareSubComponentID, "rdWinLinkPage_PriceListInputForm"); ClientShow(oWnd); }
function Open_HRReport(varSoftwareSubComponentID) { var oWnd = GetRadWindow().get_windowManager().open("Reports/pg_rpt_hr_HR.aspx?SoftwareSubComponentID=" + varSoftwareSubComponentID, "rdWinLinkPage_HRReport"); ClientShow(oWnd); }
/*Link Page*/

function HandleKeyDown_For_ForDate(sender, eventArgs) {
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (
        event.shiftKey == true ||
        keycode != 35 && keycode != 36 && keycode != 48 && keycode != 49 && keycode != 50 && keycode != 51 && keycode != 52 &&
        keycode != 53 && keycode != 54 && keycode != 55 && keycode != 56 && keycode != 57 && keycode != 96 && keycode != 97 &&
        keycode != 98 && keycode != 99 && keycode != 100 && keycode != 101 && keycode != 102 && keycode != 103 && keycode != 104 &&
        keycode != 105 && keycode != 116 && keycode != 8 && keycode != 45 && keycode != 189 && keycode != 190 && keycode != 191 &&
        keycode != 9) {
        event.returnValue = false;
    }

}
function onPopupLostFocus(sender, event) {
    var control = document.getElementById("calDateOfIssue");
    if (event.keyCode == 9) {
        var varBehgaviourID;
        if (sender.id.indexOf('grd') == -1) {
            varBehgaviourID = sender.id.substring(3, sender.id.length);
        }
        else {
            varBehgaviourID = sender.id.substring(sender.id.lastIndexOf('_') + 4);
        }
        var be = $find(varBehgaviourID);
        //be._popupElement.style.posLeft = 1;
        //be._popupElement.dir = "rtl";
        //be._popupElement.clientLeft = 1;
        //be._popupElement.scrollLeft = 10;
        //  be._popupElement.align = "center";
        // be._popupElement.runtimeStyle.posLeft = 100;
        // be._popupElement.runtimeStyle.marginRight = 100;
        // be._popupElement.scrollIntoView;
        //  be._popupElement.setActive;
        //  be._popupElement.normalize;
        if (be != null && be != 'undefined') {

            if (be.get_PopupVisible()) {

                be.hidePopup();

            }
        }
    }
}
function getOffset(el) {
    var _x = 0;
    var _y = 0;
    while (el && !isNaN(el.offsetLeft) && !isNaN(el.offsetTop)) {
        _x += el.scrollLeft - el.offsetLeft;
        _y += el.offsetTop - el.scrollTop;
        el = el.parentNode;
    }
    return { top: _y, left: _x };
}
function SetCalenderProperty(grdID, sender, Cal) {
    if (navigator.appName == "Netscape") {
        var scrollArea = document.getElementById(grdID.id + "_GridData");
        var xPo = getOffset(document.getElementById(sender.id)).left;
        //Cal.style.marginLeft = parseInt(document.getElementById(grdID.id).clientWidth) - Math.abs(xPo) + (parseInt(scrollArea.scrollWidth) - parseInt(scrollArea.scrollLeft) - parseInt(document.getElementById(grdID.id).clientWidth)) + "px";
        Cal.style.marginLeft = (parseInt(scrollArea.scrollWidth) - parseInt(document.getElementById(grdID.id).clientWidth) - parseInt(scrollArea.scrollLeft)) + "px";
        //sender.value = Cal.style.marginLeft;  // + "," + document.getElementById(grdID.id).clientWidth + "," + Math.abs(xPo) + "," + parseInt(scrollArea.scrollWidth) + "," + parseInt(scrollArea.scrollLeft); //+ "," + document.getElementById(grdID.id).clientWidth;
    }
}
function ShowPopupControl(sender, event) {
    if (event.keyCode == 9) {
        var varBehgaviourID;
        if (sender.indexOf('grd') == -1) {
            varBehgaviourID = sender.substring(3, sender.length);
        }
        else {
            varBehgaviourID = sender.substring(sender.lastIndexOf('_') + 4);
        }
        var be = $find(varBehgaviourID);

        if (be != null && be != 'undefined') {

            if (be.get_PopupVisible()) {

                be.showPopup();

            }
        }
    }
}

var a;
var b;
var c;
function Substruction(varInput1, varInput2, varInput3, args0, args1, args2) {
    if (args2 == "ar-SA") {

        a = FromArabicToEnglish(varInput1);
        b = FromArabicToEnglish(varInput2);
        c = FromArabicToEnglish(varInput3);
    }
    else {
        a = varInput1.value;
        b = varInput2.value;
        c = varInput3.value;
    }

    a = a == "" ? 0 : a;
    b = b == "" ? 0 : b;
    c = c == "" ? 0 : c;

    if (varOperator1ClientID == args0) {
        c = ((a - b).toFixed(parseInt(args1)));
    } else if (varOperator2ClientID == args0 && a != 0) {
        c = ((a - b).toFixed(parseInt(args1)));
    }
}


var varOperator1ClientID = ""; var varOperator2ClientID = ""; var varOperator3ClientID = "";
var newInput1 = "";
var newInput2 = "";
var newInput3 = "";
function CalculationOFAssetBookValue() {
    args = CalculationOFAssetBookValue.arguments;
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (CheckForNonNumericKey(keycode) == false) {
        var varResult = 0;
        var varInput1 = document.getElementById(varOperator1ClientID);
        var varInput2 = document.getElementById(varOperator2ClientID);
        var varInput3 = document.getElementById(varOperator3ClientID);
        if (keycode == 9 && event.shiftKey == false) {
            if (varOperator1ClientID == args[0]) {
                varInput1.focus();
            }
            else if (varOperator2ClientID == args[0]) {
                varInput2.focus();
            }
            else if (varOperator3ClientID == args[0]) {
                varInput3.focus();
            }
        }

        Substruction(varInput1, varInput2, varInput3, args[0], args[1], args[2]);
        if (args[2] == "ar-SA") {
            ConvertEnglishToArabic(varInput1, a);
            ConvertEnglishToArabic(varInput2, b);
            ConvertEnglishToArabic(varInput3, c);
        }
        else {
            varInput1.value = a == 0 ? "" : a;
            varInput2.value = b == 0 ? "" : b;
            varInput3.value = c == 0 ? "" : c;
            event.returnValue = true;
        }
    }
}

//-----------------------------------
function ConvertEnglishToArabic(txt, EnglishInput) {
    var newValue = "";
    var digits = EnglishInput; // this is your input string
    for (var i = 0; i < digits.length; i++) {
        var ch = digits.charCodeAt(i);
        if (ch >= 48 && ch <= 57) {
            var newChar = ch + 1584;
            newValue = newValue + String.fromCharCode(newChar);
            txt.value = newValue;
        }
        else {
            newValue = newValue + String.fromCharCode(ch);
            txt.value = newValue;
        }
    }
}

//------------------------------------------
var a;
var b;
var c;
function Multiplication(varInput1, varInput2, varInput3, args0, args1, args2) {
    debugger;
    if (args2 == "ar-SA") {
        debugger;
        a = parse(FromArabicToEnglish(varInput1));
        b = parse(FromArabicToEnglish(varInput2));
        c = parse(FromArabicToEnglish(varInput3));
    }
    else {
        a = parse(varInput1.value);
        b = parse(varInput2.value);
        c = parse(varInput3.value);
    }

    a = a == "" ? 0 : a;
    b = b == "" ? 0 : b;
    c = c == "" ? 0 : c;

    if (varOperator1ClientID == args0 && b != 0) {
        c = ((a * b).toFixed(parseInt(args1)));
    } else if (varOperator2ClientID == args0 && a != 0) {
        c = ((a * b).toFixed(parseInt(args1)));
    } else if 
      (varOperator3ClientID == args0 && a != 0) {
        b = ((c / a).toFixed(parseInt(args1)));
    }
    else if (a == 0 && b == 0) {
        c = "";
    }
}

                                        //**------------------------------------ ------------------------------------**\\


var a;
var b;
var c;
var d;
var e;
function Multiplication_withDiscount(varInput1, varInput2, varInput3, varInput4, varInput5, args0, args1, args2) {
    debugger;
    if (args2 == "ar-SA") {

        a = parse(FromArabicToEnglish(varInput1));
        b = parse(FromArabicToEnglish(varInput2));
        c = parse(FromArabicToEnglish(varInput3));
        d = parse(FromArabicToEnglish(varInput4));
        e = parse(FromArabicToEnglish(varInput5));
    }
    else {
        a = parse(varInput1.value);
        b = parse(varInput2.value);
        c = parse(varInput3.value);
        d = parse(varInput4.value);
        e = parse(varInput5.value);
    }

    a = a == "" ? 0 : a;
    b = b == "" ? 0 : b;
    c = c == "" ? 0 : c;
    d = d == "" ? 0 : d;
    e = e == "" ? 0 : e;

    //    var AfterDecimal;
    //    AfterDecimal = a.toString().substring(a.toString().indexOf('.') + 1);
    //    if (AfterDecimal > parseInt(args1)) {
    //        a = parseFloat(a).toFixed(parseInt(args1));
    //    }
    //    AfterDecimal = b.toString().substring(b.toString().indexOf('.') + 1);
    //    if (AfterDecimal > parseInt(args1)) {
    //        b = parseFloat(b).toFixed(parseInt(args1));
    //    }
    //    AfterDecimal = c.toString().substring(c.toString().indexOf('.') + 1);
    //    if (AfterDecimal > parseInt(args1)) {
    //        c = parseFloat(c).toFixed(parseInt(args1));
    //    }
    //    AfterDecimal = d.toString().substring(d.toString().indexOf('.') + 1);
    //    if (AfterDecimal > parseInt(args1)) {
    //        d = parseFloat(d).toFixed(parseInt(args1));
    //    }
    //    AfterDecimal = e.toString().substring(e.toString().indexOf('.') + 1);
    //    if (AfterDecimal > parseInt(args1)) {
    //        e = parseFloat(e).toFixed(parseInt(args1));
    //    }  

    d = ((a * b).toFixed(parseInt(args1)));
    e = ((d - c).toFixed(parseInt(args1)));

}

function FromArabicToEnglish(varArabicValue) {
    var digits = varArabicValue.value;
    var output = "";
    for (var i = 0; i < digits.length; i++) {
        var ch = digits.charCodeAt(i);
        if (ch >= 1632 && ch <= 1641) {
            var newChar = ch - 1584;
            output = output + String.fromCharCode(newChar);
        }
        else {
            output = output + String.fromCharCode(ch);
        }
    }
    return output;
}

// THIS FUNCTION WILL BE USED TO CONVERT ENGLISH DIGITS TO ARABIC ON OTHER LANGUAGE PAGE.... ------
// controlType 1 for asp text box
// controlType 2 for telerik text box
function ConvertNumbersToOtherLanguage(controlType, txtid) {
    if (controlType == 1) {
        var newValue = "";
        var digits = txtid.value; // this is your input string
        for (var i = 0; i < digits.length; i++) {
            var ch = digits.charCodeAt(i);
            if (ch >= 48 && ch <= 57) {
                var newChar = ch + 1584;
                newValue = newValue + String.fromCharCode(newChar);
                txtid.value = newValue;

            }
            else {
                newValue = newValue + String.fromCharCode(ch);
                txtid.value = newValue;
            }
        }
    }
    else if (controlType == 2) {
        var newValue = "";
        var digits = txtid.value; // this is your input string
        for (var i = 0; i < digits.length; i++) {
            var ch = digits.charCodeAt(i);
            if (ch >= 48 && ch <= 57) {
                var newChar = ch + 1584;
                newValue = newValue + String.fromCharCode(newChar);
                txtid.value = newValue;
            }
            else {
                newValue = newValue + String.fromCharCode(ch);
                txtid.value = newValue;
            }
        }
    }

}
// new scripts for numeric fields

// function that accept only numbers  , no . points and no - minus
function Record_Count_Changed(sender, evt, AllowDecimalPoint) {
    var keycode = (evt.which) ? evt.which : event.keyCode
    if ((keycode > 31 && keycode != 1586 && keycode != 46) && (keycode < 48 || keycode > 57))
        event.returnValue = false;
    if (keycode == 46) {
        if (sender.value.indexOf('.') != -1) {
            event.returnValue = false;
        }
        if (AllowDecimalPoint == false) {
            event.returnValue = false;
        }
    }
    if (keycode == 13) { if (document.getElementById("lnkbtnGo") != null) { document.getElementById("lnkbtnGo").click(); } event.returnValue = false; }
}

// function for AllowDecimal
function AllowDecimal(Allow, sender, eventArgs) {
    var varSender = document.getElementById(sender);
    if (Allow == false && varSender.value.indexOf('.') != -1) {
        varSender.value = varSender.value.substring(0, varSender.value.indexOf('.'))
    }
}
// function for AllowDecimal
function AllowDecimal1(Allow, sender, eventArgs, varDecimalDigit) {
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    var AfterDecimal;
    if (Allow == true && (keycode == 190 || keycode == 110)) {
        event.returnValue = true;
    }
    else if (Allow == false && sender.value.indexOf('.') != -1) {
        sender.value = sender.value.substring(0, sender.value.indexOf('.') - 1)
    }
    else if (Allow == false && keycode == 46) {
        event.returnValue = false;
    }
    if (Allow == true) {
        var EnglishEquelent = FromArabicToEnglish(sender);
        AllowDecimalDigits(sender.value, varDecimalDigit, keycode, 0);
    }
}


var varOperator1ClientID = ""; var varOperator2ClientID = ""; var varOperator3ClientID = ""; var varOperator4ClientID = ""; var varOperator5ClientID = "";
var newInput1 = "";
var newInput2 = "";
var newInput3 = "";
var newInput4 = "";
var newInput5 = "";
function CalculatingAmountWithDiscount() {
    args = CalculatingAmountWithDiscount.arguments;
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (CheckForNonNumericKey(keycode) == false) {
        var varResult = 0;
        var varInput1 = document.getElementById(varOperator1ClientID);
        var varInput2 = document.getElementById(varOperator2ClientID);
        var varInput3 = document.getElementById(varOperator3ClientID);
        var varInput4 = document.getElementById(varOperator4ClientID);
        var varInput5 = document.getElementById(varOperator5ClientID);

        if (keycode == 9 && event.shiftKey == false) {
            if (varOperator1ClientID == args[0]) {
                varInput1.focus();
            }
            else if (varOperator2ClientID == args[0]) {
                varInput2.focus();
            }
            else if (varOperator3ClientID == args[0]) {
                varInput3.focus();
            }
        }

        Multiplication_withDiscount(varInput1, varInput2, varInput3, varInput4, varInput5, args[0], args[1], args[2]);
        if (args[2] == "ar-SA") {
            ConvertEnglishToArabic(varInput1, a);
            ConvertEnglishToArabic(varInput2, b);
            ConvertEnglishToArabic(varInput3, c);
            ConvertEnglishToArabic(varInput4, d);
            ConvertEnglishToArabic(varInput5, e);

        }
        else {
            varInput1.value = a == 0 ? "" : a;
            varInput2.value = b == 0 ? "" : b;
            varInput3.value = c == 0 ? "" : c;
            varInput4.value = d == 0 ? "" : d;
            varInput5.value = e == 0 ? "" : e;
            event.returnValue = true;
        }
    }
}

function CalculatingAmountWithDiscountNew(control, roundingValue, culture) {
    //args = CalculatingAmountWithDiscount.arguments;
    debugger;
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (CheckForNonNumericKey(keycode) == false) {
        var varResult = 0;
        var varInput1 = document.getElementById(varOperator1ClientID);
        var varInput2 = document.getElementById(varOperator2ClientID);
        var varInput3 = document.getElementById(varOperator3ClientID);
        var varInput4 = document.getElementById(varOperator4ClientID);
        var varInput5 = document.getElementById(varOperator5ClientID);

        if (keycode == 9 && event.shiftKey == false) {
            if (varOperator1ClientID == control) {
                varInput1.focus();
            }
            else if (varOperator2ClientID == control) {
                varInput2.focus();
            }
            else if (varOperator3ClientID == control) {
                varInput3.focus();
            }
        }

        Multiplication_withDiscount(varInput1, varInput2, varInput3, varInput4, varInput5, control, roundingValue, culture);
        if (culture == "ar-SA") {
            ConvertEnglishToArabic(varInput1, a);
            ConvertEnglishToArabic(varInput2, b);
            ConvertEnglishToArabic(varInput3, c);
            ConvertEnglishToArabic(varInput4, d);
            ConvertEnglishToArabic(varInput5, e);

        }
        else {
            varInput1.value = a == 0 ? "" : a;
            varInput2.value = b == 0 ? "" : b;
            varInput3.value = c == 0 ? "" : c;
            varInput4.value = d == 0 ? "" : d;
            varInput5.value = e == 0 ? "" : e;
            event.returnValue = true;
        }
    }
}
//--------------------------------

// function that accept only numbers  and decimal number upto four places and  for ExchangeRate
function ValidateDecimalPoints(sender, eventArgs, MaxValue, varDecimalPoints) {
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    var MaxValueForExchangeRate = 1000;
    var AfterDecimal;
    var EnglishEquelent = FromArabicToEnglish(sender);
    CheckForDecimalPoints(sender, EnglishEquelent, 4);

}





//----------------------------------------------------------------------------------------------------




function ConvertNumbers(controlType, txtid) {
    if (controlType == 1) {
        var newValue = "";
        var digits = txtid.value; // this is your input string
        for (var i = 0; i < digits.length; i++) {
            var ch = digits.charCodeAt(i);
            if (ch >= 48 && ch <= 57) {
                var newChar = ch + 1584;
                newValue = newValue + String.fromCharCode(newChar);
                txtid.value = newValue;

            }
            else {
                newValue = newValue + String.fromCharCode(ch);
                txtid.value = newValue;
            }
        }
    }
    else if (controlType == 2) {
        var newValue = "";
        var digits = txtid.value; // this is your input string
        for (var i = 0; i < digits.length; i++) {
            var ch = digits.charCodeAt(i);
            if (ch >= 48 && ch <= 57) {
                var newChar = ch + 1584;
                newValue = newValue + String.fromCharCode(newChar);
                txtid.value = newValue;
            }
            else {
                newValue = newValue + String.fromCharCode(ch);
                txtid.value = newValue;
            }
        }
    }

}

// new scripts for numeric fields



function AllowDecimalDigits(sender, varDecimalDigits, MaxValue) {
    var AfterDecimal;
    var BeforDecimal;
    var EnglishEquelent = FromArabicToEnglish(sender);
    if (parseFloat(value) >= MaxValue) { // && CheckForNonNumericKey_ForExchangeRate(varKeyCode) == false) {
        sender.value = MaxValue;

    }
    if (value.indexOf('.') != -1 && varKeyCode != 9 && varKeyCode != 35 && varKeyCode != 36 && varKeyCode != 37 && varKeyCode != 39 && varKeyCode != 46 && varKeyCode != 8) {
        AfterDecimal = value.substring(value.indexOf('.') + 1)

        if (AfterDecimal.length >= varDecimalDigits) {
            event.returnValue = false;
        }
    }
}
//---------------------------------------------------------------------------------------
//---------------------------------------------------------------------------------------

function IsTimeSpan(sender, evt) {
    var keycode = (evt.which) ? evt.which : event.keyCode
    if ((keycode > 31 && keycode != 1586 && keycode != 58) && (keycode < 48 || keycode > 57))
        event.returnValue = false;
    if (keycode == 58) {
        if (sender.value.indexOf(':') != -1) {
            event.returnValue = false;
        }
        if (sender.value == "") {
            event.returnValue = false;
        }
    }
}

function IsNumeric(sender, evt, AllowDecimalPoint) {
    var keycode = (evt.which) ? evt.which : event.keyCode
    if ((keycode > 31 && keycode != 1586 && keycode != 46) && (keycode < 48 || keycode > 57))
        event.returnValue = false;
    if (keycode == 46) {
        if (sender.value.indexOf('.') != -1) {
            event.returnValue = false;
        }
        if (AllowDecimalPoint == false) {
            event.returnValue = false;
        }
    }
}

function IsNumeric_AllowNegative(sender, evt, AllowDecimalPoint) {
    var keycode = (evt.which) ? evt.which : event.keyCode
    if ((keycode > 31 && keycode != 1586 && keycode != 46) && (keycode != 45) && (keycode < 48 || keycode > 57))
        event.returnValue = false;
    if (keycode == 46) {
        if (sender.value.indexOf('.') != -1) {
            event.returnValue = false;
        }
        if (AllowDecimalPoint == false) {
            event.returnValue = false;
        }
    }
    if (keycode == 45) {
        if (sender.value.indexOf('-') != -1) {
            event.returnValue = false;
        }
    }
}

function parse(str) {
    var ar = str.split(/,/);
    if (ar.length == 1) {
        //return Number(ar[0]).toString();
        return ar[0];
    }
    else if (ar.length == 2) {
        return ar[0] + ar[1];
    }
    else {
        return str;
    }

}
var varOldVaue;
function CheckForDecimalPointsAndMaxValue(Sender, event, varDecimalDigits, MaxValue, ConvertToArabic, CallPostBack, ItemIndex) {
    var AfterDecimal;
    var BeforDecimal;
    var EnglishEquelent;
    if (ConvertToArabic == "True" || ConvertToArabic == true) {
        EnglishEquelent = FromArabicToEnglish(Sender);
        Sender.value = parse(EnglishEquelent);
    }
    else {
        Sender.value = parse(Sender.value);
    }

    if (isNaN(Sender.value) == false) {
        if (ConvertToArabic == "True" || ConvertToArabic == true) {
            EnglishEquelent = FromArabicToEnglish(Sender);
            EnglishEquelent = parse(EnglishEquelent);
        }
        else {
            EnglishEquelent = Sender.value == 0 ? "" : Sender.value;
            Sender.value = Sender.value == 0 ? "" : Sender.value;
        }
        if (EnglishEquelent != "") {
            if (EnglishEquelent.indexOf('.') != -1) {
                AfterDecimal = EnglishEquelent.substring(EnglishEquelent.indexOf('.') + 1)
                BeforDecimal = EnglishEquelent.substring(0, EnglishEquelent.indexOf('.'))
                if (AfterDecimal.length >= varDecimalDigits) {
                    Sender.value = parseFloat(EnglishEquelent).toFixed(varDecimalDigits);
                }
            }
            if (parseFloat(EnglishEquelent) >= MaxValue) {
                Sender.value = MaxValue;
            }
            if (ConvertToArabic == "True" || ConvertToArabic == true) {
                ConvertEnglishToArabic(Sender, Sender.value);
            }

            if (CallPostBack == "True" || CallPostBack == true) {
                if (varOldVaue != Sender.value) {
                    if (document.getElementById("btnrdwinClose") != null && document.getElementById("hdfSoftwareSubComponentID") != null) {
                        var ControlID = Sender.id.substring(0, Sender.id.indexOf('_'));
                        varOldVaue = Sender.value;
                        document.getElementById("hdfSoftwareSubComponentID").value = "8," + ControlID + "";
                        if (document.getElementById("hdfSearchComponent") != null) {
                            document.getElementById("hdfSearchComponent").value = +ItemIndex + "";
                        }
                        //document.getElementById("btnrdwinClose").click();
                    }
                }
            }
        }
    }
    else {
        Sender.value = "";
    }
}
function CheckForNonNumericKey(KeyCode, event) {
    if (KeyCode == 35 || KeyCode == 36 || KeyCode == 37 || KeyCode == 38 || KeyCode == 39 || KeyCode == 40 || KeyCode == 11) {
        // event.returnValue = true;
        return true;
    }
    else {
        // event.returnValue = false;
        return false;
    }
}

var varOperator1ClientID = ""; var varOperator2ClientID = ""; var varOperator3ClientID = "";
var newInput1 = "";
var newInput2 = "";
var newInput3 = "";
function CalculationOFAmount1() {
    debugger;
    args = CalculationOFAmount1.arguments;
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (CheckForNonNumericKey(keycode, event) == false) {

        var varResult = 0;
        var varInput1 = document.getElementById(varOperator1ClientID);
        var varInput2 = document.getElementById(varOperator2ClientID);
        var varInput3 = document.getElementById(varOperator3ClientID);
        if (keycode == 9 && event.shiftKey == false) {
            if (varOperator1ClientID == args[0]) {
                varInput1.focus();
            }
            else if (varOperator2ClientID == args[0]) {
                varInput2.focus();
            }
            else if (varOperator3ClientID == args[0]) {
                varInput3.focus();
            }
        }

        Multiplication(varInput1, varInput2, varInput3, args[0], args[1], args[2]);
        if (args[2] == "ar-SA") {
            ConvertEnglishToArabic(varInput1, a);
            ConvertEnglishToArabic(varInput2, b);
            ConvertEnglishToArabic(varInput3, c);
        }
        else {
            varInput1.value = a == 0 ? "" : a;
            varInput2.value = varInput2.value== "" ? "" : b == 0 ? 0 : b;
            varInput3.value = (b == 0 || c == 0) ? 0 : c;
        }
    }
}



