
//////////////////////////////////////////////////////////////////////////////////////////////////
var needToConfirm = true;
window.onbeforeunload = function beforeunload() { if (event.keyCode == 27) { needToConfirm = false; confirmExit(); } }

function confirmExit() {
    if (needToConfirm == true) {
        needToConfirm = false;
        if (document.getElementById("btnrdwinClose") != null) {
            if (confirm(document.getElementById("btnrdwinClose").value) == true) {
                document.getElementById("hdfSoftwareSubComponentID").value = "2";
                document.getElementById("btnrdwinClose").click();
                return true;
            }
            else {
                return false;
            }
        }
    }

    else {
        if (document.getElementById("btnrdwinClose") != null) {
            document.getElementById("hdfSoftwareSubComponentID").value = "2";
            document.getElementById("btnrdwinClose").click();
        }
        return true;
    }
}
document.onkeydown = function() {
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (event.altKey == true) { return false; }
    if (document.activeElement.id == "" && document.activeElement.name == undefined == true) {
        if (event.keyCode == 9 || event.shiftKey == true) {
            var varControl;

            abc = document.activeElement;
            abc.focus = false;
            for (i = 0; i < document.forms[0].length; i++) {
                if (document.forms[0][i].id.indexOf("txt") == 0) {
                    varControl = $find(document.forms[0][i].id);
                    if (varControl != null && varControl._textBoxElement.tabIndex != -1) {
                        varControl.focus();
                        return;
                    }
                }
                else if (document.forms[0][i].id.indexOf("cmb") == 0) {
                    varControl = $find(document.forms[0][i].id.substring(0, document.forms[0][i].id.indexOf("_")));
                    if (varControl != null && varControl._enabled == true && varControl._inputDomElement.tabIndex != -1) {
                        varControl.get_inputDomElement().focus();
                        return;
                    }
                }
            }
        }
    }
    if (document.activeElement.id.indexOf("grd") == -1) {

        if ((keycode == 8) && ((document.activeElement.id == "" && document.activeElement.name == undefined) || document.activeElement.readOnly == true)) {
            event.returnValue = false;
            return;
        }
        //Enter key
        if (keycode == 13) {
            if (document.getElementById("hdfSearchComponent") != null) {
                document.getElementById("hdfSearchComponent").value = "";
            }
            //  event.returnValue = false;
        }

        //ctrl + n
        if (keycode == 78 && event.ctrlKey == true) {
            event.returnValue = false;
        }
        //ctrl + 0
        if ((keycode == 48 || keycode == 96) && event.ctrlKey == true) {
            if (document.getElementById("btnSaveAndAuthorize") != null) {
                document.getElementById("btnSaveAndAuthorize").click();
            }
            event.returnValue = false;
        }
        //ctrl + 1
        if ((keycode == 49 || keycode == 97) && event.ctrlKey == true) {
            if (document.getElementById("btnSave") != null) {
                document.getElementById("btnSave").click();
            }
            event.returnValue = false;
        }
        //ctrl + 2
        if ((keycode == 50 || keycode == 98) && event.ctrlKey == true) {
            if (document.getElementById("btnSearch") != null) {
                document.getElementById("btnSearch").click();
            }
            event.returnValue = false;
        }
        //ctrl + 3
        if ((keycode == 51 || keycode == 99) && event.ctrlKey == true) {
            if (document.getElementById("btnClear") != null) {
                document.getElementById("btnClear").click();
            }
            event.returnValue = false;
        }
        //ctrl + 4
        if ((keycode == 52 || keycode == 100) && event.ctrlKey == true) {
            if (document.getElementById("btnDelete") != null) {
                document.getElementById("btnDelete").click();
            }
            event.returnValue = false;
        }
        //ctrl + 5
        if ((keycode == 53 || keycode == 101) && event.ctrlKey == true) {
            if (document.getElementById("btnRefresh") != null) {
                document.getElementById("btnRefresh").click();
            }
            event.returnValue = false;
        }
        //ctrl + left arrow
        if (keycode == 37 && event.ctrlKey == true && event.shiftKey == false) {
            if (document.getElementById("lnkbtnPrevious") != null) {
                document.getElementById("lnkbtnPrevious").click();
            }
            //event.returnValue = false;
        }
        //ctrl + up arrow
        if (keycode == 38 && event.ctrlKey == true) {
            if (document.getElementById("txtRecord") != null) {
                document.getElementById("txtRecord").outerText = 1;
                document.getElementById("txtRecord").value = 1;
            }
            if (document.getElementById("txtRecord_Top") != null) {
                if (document.getElementById("txtRecord_Top") != null) {
                    document.getElementById("txtRecord_Top").outerText = 1;
                    document.getElementById("txtRecord_Top").value = 1;
                }
            }
            if (document.getElementById("lnkbtnGo") != null) {
                document.getElementById("lnkbtnGo").click();
            }
            event.returnValue = false;
        }
        //ctrl + right arrow
        if (keycode == 39 && event.ctrlKey == true && event.shiftKey == false) {
            if (document.getElementById("lnkbtnNext") != null) {
                document.getElementById("lnkbtnNext").click();
            }
            //event.returnValue = false;
        }
        //ctrl + down arrow
        if (keycode == 40 && event.ctrlKey == true) {
            if (document.getElementById("txtRecord") != null) {
                document.getElementById("txtRecord").outerText = document.getElementById("lblRecord").innerHTML;
                document.getElementById("txtRecord").value = document.getElementById("lblRecord").innerHTML;
            }
            if (document.getElementById("txtRecord_Top") != null) {
                if (document.getElementById("txtRecord_Top") != null) {
                    document.getElementById("txtRecord_Top").outerText = document.getElementById("lblRecord").innerHTML;
                    document.getElementById("txtRecord_Top").value = document.getElementById("lblRecord").innerHTML;
                }
            }
            if (document.getElementById("lnkbtnGo") != null) {
                document.getElementById("lnkbtnGo").click();
            }
            event.returnValue = false;
        }

        //F5 key
        //    if (keycode == 116) {
        //        event.keyCode = 0;
        //        event.returnValue = false;
        //        return false;
        //    }

        //Ctrl + H History Disable
        if (keycode == 72 && event.ctrlKey == true) {
            event.keyCode = 0;
            event.returnValue = false;
            return false;
        }

        //    //Ctrl + H History Disable
        //    if (keycode == 8) {
        //            event.keyCode = 0;
        //            event.returnValue = false;
        //            return false;
        //        }

        //escape key
        ////////////////////        if (keycode == 27) {
        ////////////////////            //        if (ForLinkPage == false) {
        ////////////////////            var wnd = null;
        ////////////////////            {
        ////////////////////                if (window.radWindow) {
        ////////////////////                    wnd = window.radWindow;
        ////////////////////                }
        ////////////////////                else if (frameElement != null) {
        ////////////////////                    if (window.frameElement.radWindow) {
        ////////////////////                        wnd = window.frameElement.radWindow;
        ////////////////////                    }
        ////////////////////                }
        ////////////////////                if (wnd != null) {
        ////////////////////                    if (wnd.get_windowManager().getWindowByName("NavigationWindow") != null) {
        ////////////////////                        if (wnd.get_navigateUrl() != null) {
        ////////////////////                            needToConfirm = true;
        ////////////////////                            if (confirmExit() == true) {
        ////////////////////                                wnd.setUrl("WebForm2.aspx", 'NavigationWindow');
        ////////////////////                                needToConfirm = false;
        ////////////////////                            }
        ////////////////////                        }
        ////////////////////                    }
        ////////////////////                    else {
        ////////////////////                        if (wnd.get_navigateUrl() != null) {
        ////////////////////                            needToConfirm = true;
        ////////////////////                            if (confirmExit() == true) {
        ////////////////////                                wnd.Close();
        ////////////////////                                needToConfirm = false;
        ////////////////////                            }
        ////////////////////                        }
        ////////////////////                    }
        ////////////////////                }
        ////////////////////            }
        ////////////////////            //        }
        ////////////////////            //        else {
        ////////////////////            //            ForLinkPage = false;
        ////////////////////            //            if (frameElement != null) {
        ////////////////////            //                if (window.frameElement.radWindow) {
        ////////////////////            //                    wnd = window.frameElement.radWindow;
        ////////////////////            //                }
        ////////////////////            //            }
        ////////////////////            //            if (confirmExit() == true) {
        ////////////////////            //                wnd.Close();

        ////////////////////            //                var oManager = GetRadWindowManager();
        ////////////////////            //                var windows = oManager.get_windows();
        ////////////////////            //                var wnd = windows[0];
        ////////////////////            //                wnd.setUrl("WebForm2.aspx", 'NavigationWindow');
        ////////////////////            //                needToConfirm = false;
        ////////////////////            //            }
        ////////////////////            //        }
        ////////////////////        }
        ////////////////////    }
        //escape key
        if (keycode == 27) {
            var wnd = null;
            wnd = GetRadWindow();
            if (wnd != null) {
                needToConfirm = true;
                if (wnd.get_navigateUrl() != null) {
                    needToConfirm = true;
                    if (confirmExit() == true) {
                        if (wnd.get_name() == "NavigationWindow") {
                            wnd.setUrl("WebForm2.aspx", 'NavigationWindow');
                        }
                        else {
                            wnd.close();
                            var abc = wnd.get_windowManager().getActiveWindow();
                        }
                        needToConfirm = false;
                    }
                }
            }
        }
    }
    // grid related functionality code......
    else {
        if (keycode == 8 && document.activeElement.name == undefined) {
            event.returnValue = false;
            return;
        }
        else {
            var varGridID;
            if (document.activeElement.id.indexOf("_") == -1) {
                varGridID = document.activeElement.id;
            }
            else {
                varGridID = document.activeElement.id.substring(0, document.activeElement.id.indexOf("_"));
            }
            var varGrid = $find(varGridID);
            if (varGrid != null) {
                masterTable = varGrid.get_masterTableView();
                Mastergrid = varGrid;
                GridEditUpdateDelete(keycode, masterTable, Mastergrid);
                document.getElementById(varGridID).focus;
            }
        }
    }
}

function HandleKeyDown_Record_Count_Changed(sender, eventArgs) {
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (keycode == 109 || keycode == 189) {
        event.returnValue = false;
    }
    if (keycode == 13) {
        if (document.getElementById("lnkbtnGo") != null) {
            document.getElementById("lnkbtnGo").click();
        }
        event.returnValue = false;
    }
}

function HandleKeyDown_For_ReadOnlyText(sender, eventArgs) {
    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (keycode == 8 && keycode == 46) {
        event.returnValue = false;
    }
    else if (keycode != 37 && keycode != 39 && keycode != 9) {
        event.returnValue = false;
    }
}

function HandleKeyDown_For_NegativeSign(sender, eventArgs) {

    var keycode = (window.event) ? event.keyCode : e.keyCode;
    if (keycode == 109 || keycode == 189) {
        event.returnValue = false;
    }
}

function GetRadWindow() {
    debugger;
    var oWindow = null;
    if (window.radWindow)
        oWindow = window.radWindow;
    else if (window.frameElement.radWindow)
        oWindow = window.frameElement.radWindow;
    return oWindow;
}
var ForSearchComponent = false;

function Open_Help_Window(varSoftwareSubComponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("/General/pg_General_Help.aspx?SoftwareSubComponentID=" + varSoftwareSubComponentID, "rdWinHelp");
    //oWnd = radopen("/General/pg_General_Help.aspx?SoftwareSubComponentID=" + varSoftwareSubComponentID, "rdWinHelp");
}
function Open_Report_Viewer(SoftwareSubComponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("pg_ds_ReportViewer.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinReport_Viewer");
    ClientShow(oWnd);
}
function Open_Report_Viewer_RDLC(SoftwareSubComponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("pg_rdlc_ReportViewer.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinReport_Viewer");
    ClientShow(oWnd);
}
function Open_Report_Viewer1(SoftwareSubComponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("pg_ds_ReportViewer_Barcode.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinReport_Viewer");
    ClientShow(oWnd);
}
function Open_Report_Viewer2(SoftwareSubComponentID) {
    debugger;
   // var oWnd = GetRadWindow().get_windowManager().open("../pg_ds_ReportViewer_Barcode.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinReport_Viewer1");
    var oWnd = radopen("../pg_ds_ReportViewer_Barcode.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinReport_Viewer2");
    oWnd.Center();
   // ClientShow(oWnd);
    //oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
    //oWnd.set_visibleTitlebar(true);
    //oWnd.set_visibleStatusbar(true);
    //oWnd.setActive(true);
    //oWnd.set_modal(true);
   

   // popupCenterForBarcode("../pg_ds_ReportViewer_Barcode.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID);
}
function popupCenterForBarcode(url) {
    debugger;
    var title = "Impression Barcode";
    var w = 200, h = 200    ;
    var left = (screen.width / 2) - (w / 2);
    var top = (screen.height / 3) - (h / 3);
    var newWindow = window.open(url, title, 'toolbar=no, addressbar=no,location=no, directories=no, status=no, menubar=no, scrollbars=no, resizable=no, copyhistory=no, width=' + w + ', height=' + h + ', top=' + top + ', left=' + left);

    if (window.focus) {
        newWindow.focus();
    }
}
function Open_Report_Viewer_LinkReport(SoftwareSubComponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("pg_ds_ReportViewer_LinkReport.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinLinkReport_Viewer");
    ClientShow(oWnd);
}
function Open_Report_Viewer_Print(SoftwareSubComponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("pg_ds_ReportViewer_Print.aspx?SoftwareSubComponentID=" + SoftwareSubComponentID, "rdWinReport_Viewer");
    ClientShow(oWnd);
}

function Open_Search_Component_OR_Link_Window(varSoftwareComponentID, varSoftwareSubComponentID, varCallingFromControlID, varSearchComponentButtonID, varUrl) {

    if (varSearchComponentButtonID == '') {
        ForSearchComponent = true;
        oWnd = radopen("../pg_ds_Search1.aspx?SoftwareComponentID=" + varSoftwareComponentID + "&SoftwareSubComponentID=" + varSoftwareSubComponentID + "&CallingFrom=" + varCallingFromControlID, "rdWinSearchComponent");
        oWnd.moveTo(0, 0);
        if (event != null) {
            event.returnValue = false;
        }
    }
    else {
        if (event != null && event.ctrlKey == false && event.keyCode == 13) {
            if (document.getElementById(varCallingFromControlID) != null) {
                if (document.getElementById(varCallingFromControlID).value == "") {
                    document.getElementById(varSearchComponentButtonID).click();
                    event.returnValue = false;
                }
                else if ((document.getElementById(varCallingFromControlID).value != "") && (varUrl == '')) {
                    document.getElementById(varSearchComponentButtonID).click();
                    event.returnValue = false;
                }
            }
            else {
                document.getElementById(varSearchComponentButtonID).click();
                event.returnValue = false;
            }
        }
        if (event != null && varUrl != "" && varUrl != null && varUrl == "NOT FOUND") {
            if (event.keyCode == 45) {
                alert("No rights");
            }
        }
        if (event != null && varUrl != "" && varUrl != null && varUrl != "NOT FOUND") {
            if (event.keyCode == 45) {
                Show_Pages(varUrl);
                //                ForSearchComponent = false;
                //                oWnd = radopen('../' + varUrl, "RadWindow1");
            }
        }
    }
}

function Show_Pages(varUrl) {
    if (GetRadWindow() == null) {
        var oManager = GetRadWindowManager();
        var windows = oManager.get_windows();
        if (windows.length == 1) {
            if (windows[0].get_navigateUrl() != "WebForm2.aspx") {
            }
            windows[0].setUrl(varUrl, 'NavigationWindow');
        }
        return;
    }
    if ((GetRadWindow().get_windowManager().getActiveWindow() != null) && (GetRadWindow().get_windowManager().getActiveWindow().get_navigateUrl() != varUrl) && (GetRadWindow().get_windowManager().getActiveWindow().get_navigateUrl() != '/' + varUrl)) {
        var oManager = GetRadWindow().get_windowManager();
        if (oManager.get_windows().length == 1) {
            oWnd = oManager.open(varUrl, "wndPage" + varUrl);
            if (varUrl.indexOf('pg_Admin_NumberingSystem.aspx') != -1) {
                oWnd.add_close(Close_NumberingSystem_Page);
            }
            ClientShow(oWnd);
        }
        else {
            var windows = oManager.get_windows();
            for (var i = 0; i < windows.length; i++) {
                if ((windows[i].get_navigateUrl() == varUrl) || (windows[i].get_navigateUrl() == '/' + varUrl)) {
                    alert('Already open!!');
                    return;
                }
            }
            oWnd = oManager.open(varUrl, "wndPage" + varUrl);
            if (varUrl.indexOf('pg_Admin_NumberingSystem.aspx') != -1) {
                oWnd.add_close(Close_NumberingSystem_Page);
            }
            ClientShow(oWnd);
            return;
        }
    }
}

function Set_Value(varHiddenFieldID, varItemIndex, varSoftwareSubComponentID, varGridID, varCallingFromControlID) {
    if (document.getElementById(varHiddenFieldID) != null) {
        document.getElementById(varHiddenFieldID).value = varItemIndex + "," + varSoftwareSubComponentID + "," + varGridID + "," + varCallingFromControlID;
    }
}

//function ClientShow(sender) {
//    if (ForSearchComponent == false) {
//        sender.set_visibleTitlebar(false);
//    }
//}
function ClientShow(sender) {
    var varWindowName = sender.get_name();
    if (varWindowName == "rdWinSearchComponent") {
        sender.maximize(true);
        sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.None);
        sender.set_visibleStatusbar(false);
        sender.set_visibleTitlebar(true);
    }
    else if (varWindowName == "rdWinAddressContact" || varWindowName == "rdWinTCD") {
        sender.setSize(800, 800);
        sender.center(true);
        sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
        sender.set_visibleTitlebar(true);
        sender.set_visibleStatusbar(false);
    }
    else if (varWindowName == "rdWinEarning") {
        sender.setSize(1500, 1500);
        sender.center(true);
        sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
        sender.set_visibleTitlebar(true);
        sender.set_visibleStatusbar(false);
    }
    else if (varWindowName == "rdWindDiscountLogin") {
        sender.setSize(800, 800);
        sender.center(true);
        sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
        sender.set_visibleTitlebar(true);
        sender.set_visibleStatusbar(false);
        sender.set_modal(true);
    }
    else if (varWindowName == "rdWinLinkPage") {
        sender.set_visibleStatusbar(false);
        sender.set_visibleTitlebar(false); sender.maximize(true);
    }
    else if (varWindowName == "rdWinCostCenter") {
        sender.setSize(800, 800); sender.center(true);
        sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
        sender.set_visibleTitlebar(true); sender.set_visibleStatusbar(false);
    }
   

    else {
        sender.maximize(true);
        //sender.set_behaviors(Telerik.Web.UI.WindowBehaviors.None);
        sender.set_visibleStatusbar(false);
        sender.set_visibleTitlebar(false);
    }
}


function ExitApplication1() {
    if (event.keyCode == 27 || event.keyCode == 13) {
        if (confirm(document.getElementById("hdfMsg1").value)) {
            window.open("", "_top", "resizable, maximized");
            window.top.opener = "_self";
            window.top.close();
        }
        else {
            return false;
        }
    }
    else {
        return false;
    }
}
function ExitApplication() {
    if (confirm(document.getElementById("hdfMsg1").value)) {
        window.open("", "_top", "resizable, maximized");
        window.top.opener = "_self";
        window.top.close();
    }
    else {
        return false;
    }
}
function Resize_Window() {
    window.moveTo(0, 0);
    window.resizeTo(screen.availWidth, screen.availHeight);
}


function NoEvent() {
    if (event.keyCode == 27) {
        event.returnValue = false;
    }
}

function Open_CommonItemLevelTCDWindow(varSSCID, varModuleDetailID, varModuleReferenceID, varTransactionDate, varGroupTCDID, varGroupTCDCode, varGroupTCD, varTotalAmount, varRowIndex, varTCDLevel, varTCDType) {
    var oWnd = GetRadWindow().get_windowManager().open("General/pg_fi_acc_Common_TCDDetail.aspx?SSCID=" + varSSCID + "&ModuleDetailID=" + varModuleDetailID + "&ModuleReferenceID=" + varModuleReferenceID + "&TransactionDate=" + varTransactionDate + "&GroupTCDID=" + varGroupTCDID + "&GroupTCDCode=" + varGroupTCDCode + "&GroupTCD=" + varGroupTCD + "&TotalAmount=" + varTotalAmount + "&SerialNo=" + varRowIndex + "&TCDLevel=" + varTCDLevel + "&TCDType=" + varTCDType, "rdWinTCD");
}

function SetDTPFocus(sender, eventArgs) {
    var varDTPSender;
    var varDTP;
    varDTPSender = sender._calendarDomObject.id.substring(0, sender._calendarDomObject.id.indexOf('_'))
    if (varDTPSender != null) {
        varDTP = $find(varDTPSender);
        varDTP.get_textBox().focus();
    }

}
function Open_Customer_AccountInfo(varCustomerID, varCustomerCode, varCustomerDescription) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_AccountInformation.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}
function Open_Customer_PortalInfo(varCustomerID, varCustomerCode, varCustomerDescription) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_PortalInformation.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}
function Open_OpeningBalanceDocument(varCustomerID, varCustomerCode, varCustomerDescription, varSSCID) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_TOpeningBalanceDocument.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription + "&SSCID=" + varSSCID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}
function Open_Customer_BranchInformation(varCustomerID, varCustomerCode, varCustomerDescription, varNatureID) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_BranchInformation.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription + "&NatureID=" + varNatureID, "rdWinLinkPage");

    oWnd.Center();
    ClientShow(oWnd);
}
function Open_Prospect_BranchInformation(varProspectID, varProspectCode, varProspectDescription) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MProspect_BranchInformation.aspx?ModuleID=" + varProspectID + "&Code=" + varProspectCode + "&Description=" + varProspectDescription, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Common_AvailiblityRule(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("General/pg_Common_AvailiblityRule.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Common_Map_Tax_Info(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MCustomer_Tax.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}




//Added By Vishal
function Open_AllowWeight_AWMapping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MCustomer_AllowWeight_AWMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
        oWnd.Center();
        ClientShow(oWnd);
}

//Added By Rupesh
function Open_BDE_DeliveryBoy_Mapping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MCustomer_BDE_DeliveryBoy_Mapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Admin_MUser_ForgotPassword(varUserCode) {
    var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_Admin_MUser_ForgotPassword.aspx?UserCode=" + varUserCode, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

////Added By Vikash
function Open_Common_CommunicationRule(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("General/pg_Common_CommunicationRule.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}
//Added By Sudhir
function Open_Customer_SalesManMapping(varCustomerID, varCustomerCode, varCustomerDescription) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_SalesManMapping.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
    ClientShow(oWnd);
}
//Added By Sudhir
function Open_Customer_CreditConfiguration(varCustomerID, varCustomerCode, varCustomerDescription, varCustomerCreditLimit) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_CreditConfiguration.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription + "&CreditLimit=" + varCustomerCreditLimit, "rdWinLinkPage");
    ClientShow(oWnd);
}

//Neha
function Open_Common_AddAdditionalInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_PP_MCustomer_AddAdditionalInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_PP_TSetPreferences(varCustomerID, varJobPreferenceID, strMessage) {
    if (varJobPreferenceID == 0) {
        alert(strMessage);
    }
    else {
        var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_PP_MCustomer_JobPreference.aspx?ModuleID=" + varCustomerID + "&JobPreferenceID=" + varJobPreferenceID, "rdWinLinkPage");
        oWnd.Center();
        ClientShow(oWnd);
    }
}
function Open_PP_MCustomer_ParentBranchMapping(varParentCustomerID, varParentCustomerCode, varParentCustomerDescription, varCustomerCode, varCustomerName, varCustomerCodeID, strMessage) {
    if (varParentCustomerID == 0) {
        alert(strMessage);
    }
    else {
        var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_ParentBranchMapping.aspx?ParentCustomerID=" + varParentCustomerID + "&ParentCode=" + varParentCustomerCode + "&ParentDescription=" + varParentCustomerDescription + "&CustomerCode=" + varCustomerCode + "&CustomerName=" + varCustomerName + "&ModuleID=" + varCustomerCodeID, "rdWinLinkPage");
        oWnd.Center();
        ClientShow(oWnd);
    }
}
function Open_Employee_Family_SpDate(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {

    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MEmployee_FAMI_SPDate.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Employee_ID_Lang(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {

    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MEmployee_ID_Lang.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Employee_Qual_Exp_Training(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {

    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MEmployee_Qual_Exp_Training.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}
function Open_Employee_Replacement(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {

    var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MEmployeeReplacement.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}
function Open_AssignEmployee_To_PurchasingGroup(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {

    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MAssignEmployeeToPurchasingGroup.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}
function Open_General_Ledger_Account_CompanyConfiguration(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varChartOfAccountID) {
    var oWnd = GetRadWindow().get_windowManager().open("Finance/pg_acc_MGeneralLedgerAccount_CompanyConfiguration.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID + "&ChartOfAccountID=" + varChartOfAccountID, "rdWinAccountInfo");
    oWnd.Center();
    ClientShow(oWnd);
}
function Open_Supplier_AccountInfo(varCompanyID, varSupplierID, varSupplierCode, varSupplierDescription, varChecked) {
    oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MSupplier_AccountInformation.aspx?CompanyID=" + varCompanyID.value + "&SupplierID=" + varSupplierID + "&Code=" + varSupplierCode.value + "&Description=" + varSupplierDescription.value, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Supplier_BranchInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MSupplier_BranchInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

//function Open_Common_AvailiblityRule(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
//    oWnd = GetRadWindow().get_windowManager().open("General/pg_Common_AvailiblityRule.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
//    oWnd.Center();
//    ClientShow(oWnd);
//}

function Open_Supplier_OpeningBalanceDocumentWindow(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_TOpeningBalanceDocument.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Supplier_PortalInformation(varModuleID, varCode, varDescription) {
    oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MSupplier_PortalInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}





function Open_Supplier_OrganizationLevelMapping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    oWnd = GetRadWindow().get_windowManager().open("General/pg_Common_OrganizationLevelMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}


function Open_Supplier_PurchasingInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MSupplier_PurchasingInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Supplier_PaymentControl(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MSupplier_PaymentControl.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Supplier_BankInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_MSupplier_BankInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}

function Open_Supplier_AccountingInformation(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
    oWnd = GetRadWindow().get_windowManager().open("pg_mm_MSupplier_AccountingInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode.value + "&Description=" + varDescription.value + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
    oWnd.Center();
    ClientShow(oWnd);
}
function Open_ImageDetailWindow(varRowIndex, varModuleSoftwareSubComponent) {
    oWnd = GetRadWindow().get_windowManager().open("General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varRowIndex + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent, "rdWinLinkPage");
    oWnd.Center();
    oWnd.add_close(CallRdWinButton);
    ClientShow(oWnd);
}

function CallRdWinButton(sender, args) { if (args.get_argument() != null) { if (args.get_argument()[0] == false) { document.getElementById("hdfSoftwareSubComponentID").value = "5,0"; document.getElementById("btnrdwinClose").click(); } else if (args.get_argument()[0] == true) { document.getElementById("hdfSoftwareSubComponentID").value = "5,1"; document.getElementById("btnrdwinClose").click(); } } }


function Open_RoleSpecialPrivilegeWindow(varRoleID, varSSCID) {
    var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_Admin_MRoleSpecialPrivilege.aspx?RoleID=" + varRoleID + " &SSCID=" + varSSCID, "rdWinLinkPage");
    ClientShow(oWnd);
}
function Open_CustomerBranchWindow(varRowIndex, varCustomerPortalID, varCustomerID, varCustomerCode, varCustomer) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomerPortal_Branch.aspx?RowIndex=" + varRowIndex + "&CustomerPortalID=" + varCustomerPortalID + "&CustomerID=" + varCustomerID + "&CustomerCode=" + varCustomerCode + "&Customer=" + varCustomer, "rdWinBranch");
    ClientShow(oWnd);
}
function Open_CustomerBranchDoctorWindow(varRowIndex, varCustomerPortalID, varCustomerID, varCustomerBranchID, varCustomerBranchCode, varCustomerBranch) {
    var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomerPortal_Branch_Doctor.aspx?BranchIndex=" + varRowIndex + "&CustomerPortalID=" + varCustomerPortalID + "&CustomerID=" + varCustomerID + "&CustomerBranchID=" + varCustomerBranchID + "&CustomerBranchCode=" + varCustomerBranchCode + "&CustomerBranch=" + varCustomerBranch, "rdWinDoctor");
    ClientShow(oWnd);
}

function Open_CostCenterDetailWindow(varRowIndex, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varRefDocDetailID, varPartyCode, varParty, varNetAmount, varDebitCreditID, varSingleCostCenter) {
    var oWnd = GetRadWindow().get_windowManager().open("General/pg_ctrl_Common_CostCenterDetail.aspx?RowIndex=" + varRowIndex + "&RefDocSoftwareSubComponentID=" + varRefDocSoftwareSubComponentID + "&RefDocID=" + varRefDocID + "&RefDocReferenceID=" + varRefDocReferenceID + "&RefDocDetailID=" + varRefDocDetailID + "&PartyCode=" + varPartyCode + "&Party=" + varParty + "&NetAmount=" + varNetAmount + "&DebitCreditID=" + varDebitCreditID + "&Single=" + varSingleCostCenter, "rdWinCostCenter1");
    ClientShow(oWnd);
}

function GetSelectedItemIndex(sender, eventArgs) {
    grid = sender; MasterTable = grid.get_masterTableView();
    row = MasterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()];
    varJobEntryID = MasterTable.getCellByColumnUniqueName(row, "JobEntryID").innerHTML;
    varJobEntryReferenceID = MasterTable.getCellByColumnUniqueName(row, "ReferenceID").innerHTML;
}
function ViewCaseDetail_KeyDown(sender, eventArgs) {
    if (event.keyCode == 13) {
        OpenCaseDetailForm(MasterTable, varJobEntryID, varJobEntryReferenceID);
    }
}
function ViewCaseDetail_RowClick(sender, eventArgs) {
    grid = sender;
    MasterTable = grid.get_masterTableView();
    row = MasterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()];
    varJobEntryID = MasterTable.getCellByColumnUniqueName(row, "JobEntryID").innerHTML;
    varJobEntryReferenceID = MasterTable.getCellByColumnUniqueName(row, "ReferenceID").innerHTML;
    OpenCaseDetailForm(MasterTable, varJobEntryID, varJobEntryReferenceID);
}
function OpenCaseDetailForm(varJobEntryID, varJobEntryReferenceID) {
    Url = "Production/pg_pp_TJobInquiry.aspx?JobEntryID=" + varJobEntryID + "&ReferenceID=" + varJobEntryReferenceID + "";
    var oManager = GetRadWindow().get_windowManager();
    oWnd = oManager.open(Url, "rdWinInvoiceNumber");
    oWnd.moveTo(0, 0);
    ClientShow(oWnd);
}