<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_SA_TCaseEntry.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_SA_TCaseEntry" Theme="DentaSoftSkin"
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
    <link href="../App_Themes/Buttons.css" rel="stylesheet" />
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            border-radius: 4px;
            text-shadow: 0 1px 1px rgba(0, 0, 0, 0.2);
        }

        .button-success {
            background: rgb(28, 184, 65); /* this is a green */
        }

        #pnlOtherInfo {
            overflow-x: auto;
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
    </style>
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

            function Open_ScanDocument(varCode, varCallFromJobInquiry) {
                var oWnd = radopen("../LinkForms/pg_SA_TCaseEntry_ScanDocuments.aspx?Code=" + varCode + "&CallFromJobInquiry=" + varCallFromJobInquiry, "RadWindow1");
                oWnd.Center();
            }

            function Open_JobCardPrint(varJobEntryID, varReferenceID, varJobEntryNo, varSource, varStepID) {
                var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID + "&Source=" + varSource + "&StepID=" + varStepID, "RadWindow1");
                // oWnd.setSize(1500, 1500); 
                oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                oWnd.set_visibleTitlebar(true);
                oWnd.set_visibleStatusbar(false);
            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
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
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbAttention" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetail" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetail" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetail" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetail" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecordTop">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbStep" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbFabricationMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAge" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rblistGender" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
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

                <telerik:AjaxSetting AjaxControlID="grdProcessDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="grdDetailInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProcessDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="cmbCaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbApprovedBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobDesignCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCorrectionJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDigitalDentist" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnsetLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPatientEntryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rblistGender" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAge" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCaseAction">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseAction" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--  <telerik:AjaxSetting AjaxControlID="imgPatientEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rblistGender" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>

                <telerik:AjaxSetting AjaxControlID="btnCustomerDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpCustomerDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbStep">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbFabricationMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblFabricationMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageJobEntryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVirtualStep" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVirtualStep" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbFabricationMode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbVirtualStep" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnVirtualSetup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVirtualStep" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rblistLocalOutstation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="dtpOutstationPatient" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbVirtualStep">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpVirtualsetupDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnVirtualSetup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpVirtualsetupDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <asp:Panel ID="pnlMain" runat="server">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td></td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB ENTRY - ALIGNERS"></asp:Label>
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
                            <asp:Button ID="btnOpen" runat="server" Text="Print" CssClass="Operation_Button"
                                TabIndex="-1" Width="45px" CommandName="Print RPT" OnClick="btnOpen_Click" ValidationGroup="SavingValidation" />
                            <asp:Button ID="Button1" runat="server" Text="Print" CssClass="Operation_Button"
                                Visible="false" TabIndex="-1" Width="45px" CommandName="Print RPT" OnClick="btnPrint1_Click"
                                ValidationGroup="SavingValidation" />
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
                                        <telerik:RadTab Text="Preferences" Value="2" PageViewID="pgvInvoiceInformation"
                                            TabIndex="-1">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Other Instructions" Value="3" PageViewID="pgvOtherInstruction"
                                            TabIndex="-1">
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Bad Impression and Reason" Value="5" PageViewID="pgvImpressionandReason"
                                            TabIndex="-1">
                                        </telerik:RadTab>
                                    </Tabs>
                                </telerik:RadTabStrip>
                                <telerik:RadMultiPage ID="rdmulpageJobEntryInformation" runat="server" SelectedIndex="0"
                                    Height="235px" SkinID="Pages_MultiPage">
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
                                                                TabIndex="1" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode__TextChanged">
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
                                                            <telerik:RadComboBox ID="cmbJobTypeSoftwareSubComponent" SkinID="Pages_Combo" TabIndex="2"
                                                                runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbJobTypeSoftwareSubComponent_SelectedIndexChanged">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbNumberingType" HighlightTemplatedItems="true" SkinID="Pages_Combo"
                                                                TabIndex="3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged">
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
                                                                AutoCompleteType="Disabled" TabIndex="4">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnImpressionCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnImpressionCode_Click" />
                                                            <asp:HiddenField ID="hdfImpressionID" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblImpressionDate" runat="server" Text="Impression date" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpTransactiondate" runat="server"
                                                                TabIndex="5">
                                                            </telerik:RadDatePicker>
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
                                                            <asp:Label ID="lblReferenceJobNo" runat="server" Text="Alternate job no."></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReferenceEntryNo" runat="server"
                                                                TabIndex="7">
                                                            </telerik:RadTextBox>
                                                        </td>

                                                        <td>
                                                            <asp:Label ID="lblLocation" runat="server" Text="Location" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>

                                                            <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo_WithoutWidth" TabIndex="8" Width="130px"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                            <%--</td>
                                                        <td>--%>
                                                            <asp:Button ID="btnsetLocation" runat="server" Text="Set Location" class="btn_TurGreen"
                                                                CommandName="Refresh" OnClick="btnsetLocation_Click" />
                                                        </td>

                                                        <td>
                                                            <asp:Label ID="lblPlanType" runat="server" Text="Plan Type" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>

                                                            <telerik:RadComboBox ID="cmbPlanType" SkinID="Pages_Combo" TabIndex="8" Width="130px" runat="server">
                                                                <Items>
                                                                    <telerik:RadComboBoxItem Value="0" Text="" />
                                                                    <telerik:RadComboBoxItem Value="1" Text="New case" />
                                                                    <telerik:RadComboBoxItem Value="2" Text="Midcourse Corrections" />
                                                                    <telerik:RadComboBoxItem Value="3" Text="Refinements" />
                                                                </Items>
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="Label11" runat="server" Text="Case Type" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>

                                                            <telerik:RadComboBox ID="cmbCaseType" SkinID="Pages_Combo" TabIndex="9" AutoPostBack="true" OnSelectedIndexChanged="cmbCaseType_SelectedIndexChanged"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td style="display: none;">
                                                            <asp:Label ID="Label10" runat="server" Text="Is Digital Case"></asp:Label>
                                                        </td>
                                                        <td style="display: none;">
                                                            <asp:CheckBox ID="chkIsDigitalCase" runat="server" TabIndex="10" />
                                                        </td>


                                                        <td style="display: none;">
                                                            <asp:Label ID="LabelApprovedBy" runat="server" Text="Approved By (Aligner)"></asp:Label>
                                                        </td>
                                                        <td style="display: none">

                                                            <telerik:RadComboBox ID="cmbApprovedBy" SkinID="Pages_Combo" TabIndex="11"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label9" runat="server" Text="Digital Dentist"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbDigitalDentist" SkinID="Pages_Combo" TabIndex="15"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label8" runat="server" Text="Production Due Date" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadDateTimePicker SkinID="Pages_DTP_DT_Miid" ID="dtpExpectedDeliveryDate_New"
                                                                runat="server" TabIndex="12">
                                                                <ClientEvents OnDateSelected="DateSelected" />
                                                            </telerik:RadDateTimePicker>
                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblPatientEntry" runat="server" Text="Patient ID" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPatientEntryCode" runat="server"
                                                                TabIndex="13" AutoPostBack="true" OnTextChanged="txtPatientEntryCode_TextChanged">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgPatientEntry" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgPatientEntry_Click" />
                                                            <asp:HiddenField ID="hdfPatientEntryID" runat="server" />
                                                            <asp:HiddenField ID="hdfPatientReferenceID" runat="server" />
                                                        </td>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox ID="txtPatient" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                                                            </telerik:RadTextBox>
                                                            <%--<asp:HiddenField ID="hdfParentCustomerID" runat="server" />--%>
                                                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                                            <asp:HiddenField ID="hdfReferenceCustomerID" runat="server" />
                                                            <asp:HiddenField ID="hdfIsGroupCustomer" runat="server" />
                                                            <asp:HiddenField ID="hdfPreferenceFeedBackID" runat="server" />
                                                            <asp:HiddenField ID="hdfDoctorID" runat="server" />
                                                            <asp:HiddenField ID="hdfBranchID" runat="server" />
                                                            <asp:HiddenField ID="hdfShadeGuide" runat="server" />
                                                        </td>
                                                        <td align="left">
                                                            <asp:RadioButtonList ID="rblistGender" runat="server" RepeatDirection="Horizontal" TabIndex="14" Enabled="false">
                                                                <asp:ListItem Value="M">M</asp:ListItem>
                                                                <asp:ListItem Value="F">F</asp:ListItem>
                                                            </asp:RadioButtonList>



                                                        </td>
                                                        <td align="center">
                                                            <telerik:RadNumericTextBox ID="txtAge" runat="server" TabIndex="-1" MaxValue="100" MinValue="0" Width="20%"
                                                                Font-Names="Tahoma" Font-Size="11px" SkinID="Pages_Text_Mid_WithoutWidth" EnableEmbeddedSkins="false" Enabled="false">
                                                                <NumberFormat DecimalDigits="0" />
                                                            </telerik:RadNumericTextBox>
                                                            &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp; 
                                                            <asp:Button ID="btnCustomerDetail" runat="server" Text="View Customer Detail" CssClass="btn_TurGreen" ToolTip="Click to View Customer Information"
                                                                TabIndex="15" OnClick="btnCustomerDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblExpectedDeliveryDate" runat="server" Text="Exp. delivery date" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadDateTimePicker SkinID="Pages_DTP_DT_Miid" ID="dtpExpectedDeliveryDate"
                                                                runat="server" TabIndex="16">
                                                                <ClientEvents OnDateSelected="DateSelected" />
                                                            </telerik:RadDateTimePicker>
                                                        </td>
                                                        <td colspan="2">
                                                            <asp:RadioButton ID="rbUrgentCase" runat="server" Text="Urgent Case" GroupName="Urgent"></asp:RadioButton>
                                                            <asp:RadioButton ID="rbOneDyRus" runat="server" Text="One Day Rush" GroupName="Urgent"></asp:RadioButton>
                                                            <asp:RadioButton ID="rbTwoDyRus" runat="server" Text="Two Day Rush" GroupName="Urgent"></asp:RadioButton>
                                                            <asp:RadioButton ID="rbNone" runat="server" Text="None" GroupName="Urgent"></asp:RadioButton>
                                                            <asp:RadioButton ID="rbOnedayExtra" runat="server" Text="One Day Extra" GroupName="Urgent" Visible="false"></asp:RadioButton>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label6" runat="server" Text="Case Action"></asp:Label>
                                                        </td>
                                                        <td>

                                                            <telerik:RadComboBox ID="cmbCaseAction" SkinID="Pages_Combo" TabIndex="17"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblStep" runat="server" Text="Stage" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbStep" SkinID="Pages_Combo" TabIndex="18" AutoPostBack="true" OnSelectedIndexChanged="cmbStep_SelectedIndexChanged"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>

                                                        <td>
                                                            <asp:Label ID="lblFabricationMode" runat="server" Text="Fabrication Mode"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbFabricationMode" SkinID="Pages_Combo" TabIndex="19" runat="server" Enabled="false"
                                                                AutoPostBack="true" OnSelectedIndexChanged="cmbFabricationMode_SelectedIndexChanged">
                                                                <Items>
                                                                    <telerik:RadComboBoxItem Value="0" Text=""></telerik:RadComboBoxItem>
                                                                    <telerik:RadComboBoxItem Value="1" Text="All at One Go"></telerik:RadComboBoxItem>
                                                                    <telerik:RadComboBoxItem Value="2" Text="Phase Delivery"></telerik:RadComboBoxItem>
                                                                    <telerik:RadComboBoxItem Value="3" Text="Manual"></telerik:RadComboBoxItem>
                                                                    <telerik:RadComboBoxItem Value="4" Text="Retainer"></telerik:RadComboBoxItem>
                                                                </Items>
                                                            </telerik:RadComboBox>
                                                        </td>

                                                        <td>
                                                            <asp:Label ID="lblVirtualStep" runat="server" Text="Virtual Setup"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbVirtualStep" SkinID="Pages_Combo" Width="50px" AutoPostBack="true" TabIndex="20"
                                                                runat="server" Enabled="false"
                                                                OnSelectedIndexChanged="cmbVirtualStep_SelectedIndexChanged">
                                                            </telerik:RadComboBox>

                                                            <asp:Button ID="btnVirtualSetup" runat="server" Text="..." CssClass="btn_TurGreen" ToolTip="Click to View Virtual Setup Information"
                                                                TabIndex="21" OnClick="btnVirtualSetup_Click" ValidationGroup="SavingValidationGetDetail" Enabled="false" />
                                                        </td>
                                                    </tr>

                                                </table>
                                            </div>
                                        </div>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="pgvInvoiceInformation" runat="server">
                                        <div class="Control_Holder_Head">
                                            <div class="Control_Holder" style="padding: 2px;">
                                                <asp:Panel ID="pnlOtherInfo" runat="server">
                                                    <table border="0">
                                                        <tr>
                                                            <td valign="top">
                                                                <table border="0" id="tblEnclWithCase" style="width: 175px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label13" runat="server" Text="Enclosed With Case" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblImpressions" runat="server" Text="Impressions : " SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblImpression" runat="server" Text="Diagnostic Imp."></asp:Label>
                                                                            <asp:CheckBox ID="chkImpressionUL" runat="server" Text="U" />
                                                                            <asp:CheckBox ID="chkImpressionLower" runat="server" Text="L" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label16" runat="server" Text="Diagnostic Models"></asp:Label>
                                                                            <asp:CheckBox ID="chkModelsUL" runat="server" Text="U" />
                                                                            <asp:CheckBox ID="chkModelsLower" runat="server" Text="L" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblFinalImp" runat="server" Text="Final Imp."></asp:Label>
                                                                            <asp:CheckBox ID="chkFinalImpU" runat="server" Text="U" />
                                                                            <asp:CheckBox ID="chkFinalImpL" runat="server" Text="L" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label88" runat="server" Text="Full Arch Imp."></asp:Label>
                                                                            <asp:CheckBox ID="chkFullArch" runat="server" AutoPostBack="true" OnCheckedChanged="chkFullArch_CheckedChanged" />


                                                                            <telerik:RadNumericTextBox ID="txtFullArch" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label7" runat="server" Text="Final Model"></asp:Label>
                                                                            <asp:CheckBox ID="chkfinalmodelupper" runat="server" Text="U" />
                                                                            <asp:CheckBox ID="chkfinalmodellower" runat="server" Text="L" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:Label ID="lblBite" runat="server" Text="Bite Registration"></asp:Label>
                                                                            <asp:CheckBox ID="chkBite" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td></td>
                                                                        <td></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="6">
                                                                            <asp:Label ID="lblFinishing" runat="server" Text="Finishing Instructions :" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblFI_Upper_From" runat="server" Text="Upper aligner from" Width="150px"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <telerik:RadNumericTextBox ID="txtFI_Upper_Fr" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="50px"
                                                                                DataType="System.Int32" AutoPostBack="true">
                                                                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                                                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                                                                            </telerik:RadNumericTextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblFI_Upper_To" runat="server" Text="To" Width="70px"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <telerik:RadNumericTextBox ID="txtFI_Upper_To" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="50px"
                                                                                DataType="System.Int32" AutoPostBack="true">
                                                                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                                                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                                                                            </telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblFI_Lower_From" runat="server" Text="Lower aligner from" Width="150px"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <telerik:RadNumericTextBox ID="txtFI_Lower_Fr" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="50px"
                                                                                DataType="System.Int32" AutoPostBack="true">
                                                                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                                                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                                                                            </telerik:RadNumericTextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblFI_Lower_To" runat="server" Text="To" Width="70px"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <telerik:RadNumericTextBox ID="txtFI_Lower_To" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="50px"
                                                                                DataType="System.Int32" AutoPostBack="true">
                                                                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                                                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                                                                            </telerik:RadNumericTextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>

                                                            <td valign="top">
                                                                <table border="0" id="tblPhotographs" style="width: 175px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblPhotographs" runat="server" Text="Photographs" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblIntraOral" runat="server" Text="Intra Oral :" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkFrontOcclusionView" runat="server" />
                                                                            <asp:Label ID="lblFrontOcclusionView" runat="server" Text="Front Occlusion View"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkRightOcclusionView" runat="server" />
                                                                            <asp:Label ID="lblRightOcclusionView" runat="server" Text="Right Occlusion View"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkLeftOcclusionView" runat="server" />
                                                                            <asp:Label ID="lblLeftOcclusionView" runat="server" Text="Left Occlusion View"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkUpperOcclusalView" runat="server" />
                                                                            <asp:Label ID="lblUpperOcclusalView" runat="server" Text="Upper Occlusal View"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkLowerOcclusalView" runat="server" />
                                                                            <asp:Label ID="lblLowerOcclusalView" runat="server" Text="Lower Occlusal View"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblExtraOral" style="width: 175px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label2" runat="server" Text="" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblExtraOral" runat="server" Text="Extra Oral : " SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkFrontFaceNotSmiling" runat="server" />
                                                                            <asp:Label ID="lblFrontFaceNotSmiling" runat="server" Text="Front Face Not Smiling"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkFrontFaceSmiling" runat="server" />
                                                                            <asp:Label ID="lblFrontFaceSmiling" runat="server" Text="Front Face Smiling"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkProfileNotSmiling" runat="server" />
                                                                            <asp:Label ID="lblProfileNotSmiling" runat="server" Text="Profile Not Smiling"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkProfileSmiling" runat="server" />
                                                                            <asp:Label ID="lblProfileSmiling" runat="server" Text="Profile Smiling"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chk34thFaceSmiling" runat="server" />
                                                                            <asp:Label ID="lbl34thFaceSmiling" runat="server" Text="3/4th Face Smiling"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top">
                                                                <table border="0" id="tblRadiographs" style="width: 175px;">
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="Label4" runat="server" Text="" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblRadiographs" runat="server" Text="Radiographs : " SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkOPG" runat="server" />
                                                                            <asp:Label ID="lblOPG" runat="server" Text="OPG"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkLatCeph" runat="server" />
                                                                            <asp:Label ID="lblLatCeph" runat="server" Text="Lat Ceph"></asp:Label>
                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:CheckBox ID="chkCBCT" runat="server" />
                                                                            <asp:Label ID="lblCBCT" runat="server" Text="CBCT"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblOther" runat="server" Text="Other" SkinID="RequiredField"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkAnterior" runat="server" />
                                                                            <asp:Label ID="lblAnterior" runat="server" Text="Anterior"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:CheckBox ID="chkFullArchother" runat="server" />
                                                                            <asp:Label ID="lblFullArch" runat="server" Text="Full Arch"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <asp:RadioButtonList ID="rblistLocalOutstation" runat="server" RepeatDirection="Horizontal" TabIndex="13"
                                                                                OnSelectedIndexChanged="rblistLocalOutstation_SelectedIndexChanged1" AutoPostBack="true">
                                                                                <asp:ListItem Value="Local">Local</asp:ListItem>
                                                                                <asp:ListItem Value="Outstation Patient">Outstation Patient</asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="5">
                                                                            <telerik:RadDatePicker ToolTip="Available Till" SkinID="Pages_DTP" ID="dtpOutstationPatient" runat="server" TabIndex="14" Visible="false">
                                                                            </telerik:RadDatePicker>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td valign="top" rowspan="5">
                                                                <table border="0" id="tblother" style="width: 400px;">
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="lblTentativePlan" runat="server" Text="Tentative Plan"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="10">
                                                                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtTentativePlan" runat="server" TabIndex="-1" TextMode="MultiLine" Rows="11">
                                                                            </telerik:RadTextBox>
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
                                                        <td class="TD1"></td>
                                                        <td class="TD2"></td>
                                                        <td class="TD3"></td>
                                                    </tr>
                                                    <%--<div>
                                                        <br />--%>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblOtherInstructions" runat="server" Text="Other Instructions"></asp:Label>
                                                        </td>
                                                        <td colspan="2">
                                                            <%--&nbsp;&nbsp;&nbsp;--%>
                                                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtOtherInstructions" runat="server" TabIndex="-1" TextMode="MultiLine" Rows="7">
                                                            </telerik:RadTextBox>
                                                        </td>




                                                        <%--</div>--%>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblAttention" runat="server" Text="Attention"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbAttention" runat="server" TabIndex="10">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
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
                                                            <asp:CheckBox ID="chkBadImpression" runat="server" AutoPostBack="true" TabIndex="19"
                                                                OnCheckedChanged="chkBadImpression_CheckChanged" />

                                                            <asp:Label ID="lblBadImpression" runat="server" Text="Bad impression"></asp:Label>
                                                        </td>

                                                        <td>

                                                            <telerik:RadComboBox ID="cmbBadReasonCode" SkinID="Pages_Combo" TabIndex="20"
                                                                runat="server" AutoPostBack="true" Enabled="false">
                                                            </telerik:RadComboBox>
                                                        </td>

                                                    </tr>

                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkLabRedo" runat="server" AutoPostBack="true" TabIndex="21" Enabled="false"
                                                                OnCheckedChanged="chkLabRedo_CheckChanged" />

                                                            <asp:Label ID="lblLabRedo" runat="server" Text="Lab Redo"></asp:Label>


                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbLabRedo" SkinID="Pages_Combo" TabIndex="22"
                                                                runat="server" AutoPostBack="true" Enabled="false">
                                                            </telerik:RadComboBox>
                                                        </td>

                                                        <td>
                                                            <asp:Label ID="lblRedoAttempt" runat="server" Text="Redo Attempt "></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbRedoAttempt" SkinID="Pages_Combo" TabIndex="23" Enabled="false"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>


                                                            <asp:CheckBox ID="chkDoctorRedo" runat="server" AutoPostBack="true" TabIndex="24"
                                                                OnCheckedChanged="chkDoctorRedo_CheckChanged" Enabled="false" />
                                                            <asp:Label ID="lblDoctorRedo" runat="server" Text="Doctor Redo"></asp:Label>

                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbDoctorRedo" SkinID="Pages_Combo" TabIndex="25"
                                                                runat="server" AutoPostBack="true" Enabled="false">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblCorrectionJob" runat="server" Text="Correction Job"></asp:Label>

                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbCorrectionJob" SkinID="Pages_Combo" TabIndex="25"
                                                                runat="server" AutoPostBack="true" Enabled="false">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblCorrectionAttempt" runat="server" Text="Correction Attempt "></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox ID="cmbCorrectionAttempt" SkinID="Pages_Combo" TabIndex="23" Enabled="false"
                                                                runat="server">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblRemarks" runat="server" Text="Remarks"></asp:Label>
                                                        </td>
                                                        <td colspan="3">
                                                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtRemarks" runat="server" TabIndex="26">
                                                            </telerik:RadTextBox>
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

                                    <asp:HiddenField ID="hdfProductID" runat="server" />
                                    <asp:HiddenField ID="hdfSharedRequiredID" runat="server" />
                                    <asp:HiddenField ID="hdfToothPreferenceDetailID" runat="server" />
                                    <asp:HiddenField ID="hdfAlloyID" runat="server" />
                                    <asp:HiddenField ID="hdfAlloyCode" runat="server" />
                                    <asp:HiddenField ID="hdfAlloy" runat="server" />
                                    <asp:HiddenField ID="hdfUserCanChangeAlloy" runat="server" />
                                    <asp:HiddenField ID="hdfDefultProcessPlanID" runat="server" />

                                    <asp:CheckBox ID="chkFullAndFinal" Checked="true" Text="Full and final?" runat="server" Visible="false"
                                        TabIndex="27" />
                                    <asp:HiddenField ID="hdfJobDesign" runat="server" />
                                </td>


                                <td></td>
                                <td style="display: none;">
                                    <asp:CheckBox ID="chkIsProductChange" Text="Product Change" runat="server" />
                                </td>
                                <td>
                                    <asp:LinkButton ID="lnkbtnProcess" runat="server" Visible="false" Text="Select Correction Process"></asp:LinkButton>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkDesignWiseStage" TextAlign="Right" runat="server" Text=" Process design wise?"
                                        TabIndex="28" Visible="false" />
                                </td>
                                <td>
                                    <asp:Label ID="lblCouponCode" runat="server" Text="Coupon Code" Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCouponCode" runat="server" AutoPostBack="false" AutoCompleteType="Disabled"
                                        CssClass="barcodeinput" buttonnear="#btntxtCouponCode" TabIndex="29" Visible="false">
                                    </telerik:RadTextBox>
                                    <asp:Button Style="display: none;" runat="server" ID="btntxtCouponCode"
                                        Visible="false" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="8">
                                    <telerik:RadGrid ID="grdDetailInformation" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow_WithShortCut"
                                        OnPreRender="grdDetailInformation_PreRender" OnNeedDataSource="grdDetailInformation_NeedDataSource"
                                        OnItemDataBound="grdDetailInformation_ItemDataBound" OnItemCreated="grdDetailInformation_ItemCreated"
                                        OnItemCommand="grdDetailInformation_ItemCommand" Height="150px">
                                        <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" TabIndex="30">
                                            <CommandItemTemplate>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    onkeydown="AddNewRow(grdDetailInformation)" TabIndex="31">
                                                </asp:LinkButton>
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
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
                                                <telerik:GridDropDownColumn DataField="ProductID" UniqueName="ProductID#"
                                                    HeaderText="Product" DataType="System.Int32" HeaderStyle-Width="200px"
                                                    DataSourceID="dsProduct" ListTextField="Description" ListValueField="ProductID"
                                                    HeaderStyle-Font-Bold="true">
                                                </telerik:GridDropDownColumn>


                                                <telerik:GridBoundColumn DataField="ProductCode" ReadOnly="true" UniqueName="ProductCode"
                                                    HeaderStyle-Font-Italic="true" HeaderText="Product code" DataType="System.String" Visible="false"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="Product" UniqueName="Product"
                                                    HeaderStyle-Font-Italic="true" HeaderText="Product" DataType="System.String" Visible="false"
                                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />


                                                <telerik:GridDropDownColumn DataField="JobDesignID" UniqueName="JobDesignID#"
                                                    HeaderText="Job Design" DataType="System.Int32" HeaderStyle-Width="100px"
                                                    DataSourceID="dsJobDesign" ListTextField="Description" ListValueField="JobDesignID"
                                                    HeaderStyle-Font-Bold="true">
                                                </telerik:GridDropDownColumn>


                                                <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" Visible="false"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design" Visible="false"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />

                                                <telerik:GridNumericColumn NumericType="Number" DataField="Price" UniqueName="Price" DataFormatString="{0:N}"
                                                    HeaderText="Price" DataType="System.Decimal" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-VerticalAlign="Top" />


                                                <telerik:GridNumericColumn NumericType="Number" DataField="UpperAligner" UniqueName="UpperAligner"
                                                    HeaderText="Upper Aligner" Visible="true" DataType="System.String" HeaderStyle-Width="82px" DataFormatString="{0:N}" />

                                                <telerik:GridNumericColumn NumericType="Number" DataField="LowerAligner" UniqueName="LowerAligner"
                                                    HeaderText="Lower Aligner" Visible="true" DataType="System.String" HeaderStyle-Width="82px" DataFormatString="{0:N}" />


                                                <telerik:GridNumericColumn NumericType="Number" DataField="NoOfUnit" UniqueName="NoOfUnit"
                                                    HeaderText="No Of Unit" Visible="true" DataType="System.String" HeaderStyle-Width="80px" DataFormatString="{0:N}" />


                                                <telerik:GridNumericColumn NumericType="Number" DataField="Weight" UniqueName="Weight"
                                                    HeaderText="Weight" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-VerticalAlign="Top" Visible="false" />


                                                <telerik:GridNumericColumn NumericType="Number" DataField="RefPrice" UniqueName="RefPrice" Visible="false"
                                                    HeaderText="Ref. Price" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                                    ItemStyle-VerticalAlign="Top" />
                                                <telerik:GridNumericColumn DataField="AlloyID" UniqueName="AlloyID" Visible="false"
                                                    NumericType="Number" DataType="System.Int32" HeaderStyle-Width="50px" />
                                                <telerik:GridBoundColumn DataField="AlloyCode" UniqueName="AlloyCode@" HeaderText="Alloy Code"
                                                    DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="Alloy" UniqueName="Alloy$" HeaderText="Alloy"
                                                    DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" Visible="false" />

                                                <telerik:GridCheckBoxColumn DataField="RequiredDesignWise" UniqueName="RequiredDesignWise"
                                                    HeaderText="Stage Design Wise" DataType="System.Boolean" HeaderStyle-Width="100px"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                                </telerik:GridCheckBoxColumn>



                                                <telerik:GridTemplateColumn DataField="CorrectionDetails" UniqueName="CorrectionDetails" HeaderText="Correction Details" HeaderStyle-Width="102px"
                                                    ReadOnly="true" Visible="true" FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkbtnCorrectionDetails" runat="server" Text="..."
                                                            ForeColor="Blue" ToolTip="" OnClick="lnkbtnCorrectionDetails_Click"></asp:LinkButton>
                                                        <asp:HiddenField ID="ProductID" runat="server" Value='<%# Eval("ProductID")%>' />
                                                        <asp:HiddenField ID="JobDesignID" runat="server" Value='<%# Eval("JobDesignID")%>' />
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>



                                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                    HeaderStyle-Width="200px" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="Remark1" Visible="false" UniqueName="Remark1"
                                                    HeaderText="Remark (Org. Lang.)" HeaderStyle-Width="500px" DataType="System.String"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />

                                                <telerik:GridCheckBoxColumn DataField="Latest" UniqueName="Latest" Visible="false"
                                                    DataType="System.Boolean" HeaderStyle-Width="50px">
                                                </telerik:GridCheckBoxColumn>


                                                <telerik:GridBoundColumn DataField="ToothNumberSequenceID" UniqueName="ToothNumberSequenceID"
                                                    HeaderText="ToothNumberSequenceID" Visible="false" DataType="System.String" HeaderStyle-Width="150px" />

                                                <telerik:GridBoundColumn DataField="SelectedToothNumber" UniqueName="SelectedToothNumber"
                                                    HeaderText="Selected Teeth" Visible="false" DataType="System.String" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />

                                                <telerik:GridCheckBoxColumn DataField="UserCanChangeAlloy" UniqueName="UserCanChangeAlloy"
                                                    Visible="false" HeaderStyle-Width="50px" DataType="System.Boolean">
                                                </telerik:GridCheckBoxColumn>

                                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                    DataType="System.String" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modified By"
                                                    DataType="System.String" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="150px" />






                                                <telerik:GridNumericColumn DataField="PriceAfterDiscount" UniqueName="PriceAfterDiscount" HeaderText="Discount Amt"
                                                    Visible="false" DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />





                                                <telerik:GridNumericColumn NumericType="Number" DataField="PriceListPrice" UniqueName="PriceListPrice"
                                                    HeaderText="PriceListPrice" DataType="System.Decimal" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" Visible="false" />
                                                <telerik:GridNumericColumn NumericType="Number" DataField="RefPriceListPrice" UniqueName="RefPriceListPrice"
                                                    HeaderText="Ref. PriceListPrice" DataType="System.Decimal" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="IsProductChange" UniqueName="IsProductChange" HeaderText="Product Change"
                                                    DataType="System.Boolean" HeaderStyle-Width="80px" Visible="false">
                                                </telerik:GridCheckBoxColumn>


                                                <telerik:GridNumericColumn NumericType="Number" DataField="ProcessPlanID" UniqueName="ProcessPlanID"
                                                    Visible="false" DataType="System.String" HeaderStyle-Width="75px" />

                                                <telerik:GridNumericColumn DataField="JobEntryDesignDetailID" UniqueName="JobEntryDesignDetailID"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" HeaderStyle-Width="50px" />
                                                <telerik:GridBoundColumn DataField="CouponCode" UniqueName="CouponCode" HeaderText="Coupon Code"
                                                    DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" Visible="false" />

                                                <telerik:GridCheckBoxColumn DataField="RequiredShade" UniqueName="RequiredShade" Visible="false"
                                                    DataType="System.Boolean" HeaderStyle-Width="50px">
                                                </telerik:GridCheckBoxColumn>


                                                <telerik:GridCheckBoxColumn DataField="IsSystemAdded" UniqueName="IsSystemAdded" Visible="false"
                                                    DataType="System.Boolean" HeaderStyle-Width="50px">
                                                </telerik:GridCheckBoxColumn>
                                                <telerik:GridCheckBoxColumn DataField="IsDigitalModelProduct" UniqueName="IsDigitalModelProduct" Visible="false"
                                                    DataType="System.Boolean" HeaderStyle-Width="50px">
                                                </telerik:GridCheckBoxColumn>



                                            </Columns>
                                        </MasterTableView>
                                        <ClientSettings AllowExpandCollapse="true" EnablePostBackOnRowClick="false">
                                            <Selecting AllowRowSelect="true" />
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                            <ClientEvents />
                                        </ClientSettings>
                                    </telerik:RadGrid>


                                    <telerik:RadToolTip ID="tltpCustomerDetail" Position="TopCenter" Animation="Resize" runat="server"
                                        IsClientID="true" ManualClose="true" Skin="Web20" Width="600px" Height="200px"
                                        ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                                        <asp:Label ID="Label23" runat="server" Text="Customer Details:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 14em"></asp:Label>

                                        <table class="PanelTable" border="0">
                                            <tr>
                                                <td class="TD1_1"></td>
                                                <td class="TD1_2"></td>
                                                <td class="TD1_3"></td>
                                                <td class="TD1_4"></td>

                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCustomerCode" runat="server" Text="Customer Code :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="txtCustomerCode" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCustomer" runat="server" Text="Customer :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="txtCustomer" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblBranchCode" runat="server" Text="Branch Code :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="txtBranchCode" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblBranch" runat="server" Text="Branch :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="txtBranch" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                            </tr>
                                            <tr>

                                                <td>
                                                    <asp:Label ID="lblDoctor" runat="server" Text="Doctor :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td colspan="3">
                                                    <asp:Label ID="txtDoctor" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </telerik:RadToolTip>


                                    <telerik:RadToolTip ID="tltpVirtualsetupDetail" Position="TopCenter" Animation="Resize" runat="server"
                                        IsClientID="true" ManualClose="true" Skin="Web20" Width="600px" Height="150px"
                                        ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                                        <asp:Label ID="Label5" runat="server" Text="Virtual Setup Details:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 14em"></asp:Label>

                                        <table class="PanelTable" border="0">
                                            <tr>
                                                <td class="TD1_1"></td>
                                                <td class="TD1_1"></td>
                                                <td class="TD1_1"></td>
                                                <td class="TD1_1"></td>
                                                <td class="TD1_1"></td>
                                                <td class="TD1_1"></td>

                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="lblUpperAligner" runat="server" Text="Tot. Upper AL :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblUpperAlignerVal" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:Label ID="lblLowerAligner" runat="server" Text="Tot. Lower AL :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblLowerAlignerVal" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>

                                            </tr>

                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="lblUpperAlignerD" runat="server" Text="Tot. Upper AL Delivered :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblUpperAlignerValD" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:Label ID="lblLowerAlignerD" runat="server" Text="Tot. Lower AL Delivered:" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblLowerAlignerValD" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="lblUpperAlignerBal" runat="server" Text="Bal. Upper AL :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblUpperAlignerValBal" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <asp:Label ID="lblLowerAlignerBal" runat="server" Text="Bal. Lower AL :" Style="font-weight: bold;"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblLowerAlignerValBal" runat="server" ReadOnly="true"
                                                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                                    </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </telerik:RadToolTip>


                                    <telerik:RadToolTip ID="tltpProcessDetail" Position="Center" Animation="Slide" runat="server"
                                        IsClientID="true" ManualClose="true" Skin="Web20" Width="500px" Height="500px" data-ProductID="" data-DesignID=""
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
                                                    <asp:HiddenField ID="tltpProductID" runat="server" />
                                                    <asp:HiddenField ID="tltpJobDesignID" runat="server" />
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
                                <td style="width: 20%; display: none;">
                                    <asp:LinkButton ID="lnkbtnApplyCoupons" Enabled="false" runat="server" Text="Apply Coupons" Visible="false"
                                        CssClass="Operation_Button"></asp:LinkButton>
                                </td>

                                <td style="width: 30%; display: none;">
                                    <asp:LinkButton ID="lnkbtnSupplierWarrantyInformation" runat="server" Enabled="false" Text="Supplier Warranty Information"
                                        CssClass="Operation_Button" Visible="false"></asp:LinkButton>
                                </td>

                                <td style="width: 20%">
                                    <asp:LinkButton ID="lnkbtnScanDocument" Enabled="false" runat="server" Text="Impression Documents"
                                        CssClass="Operation_Button"></asp:LinkButton>
                                </td>

                                <td style="width: 20%; display: none;">
                                    <asp:LinkButton ID="lnkbtnReminderForMaterial" Enabled="false" runat="server" Text="Material Information"
                                        CssClass="Operation_Button" Visible="false"></asp:LinkButton>
                                </td>

                                <td style="width: 20%; display: none;">
                                    <asp:LinkButton ID="lnkbtnReasonAndComments" runat="server" Enabled="false" Text="Comments"
                                        CssClass="Operation_Button" Visible="false"></asp:LinkButton>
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

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" DestroyOnClose="true"
            Modal="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>

        <asp:SqlDataSource ID="dsProduct" runat="server" OnInit="dsProduct_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsJobDesign" runat="server" OnInit="dsJobDesign_Init"></asp:SqlDataSource>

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
    </form>
</body>
</html>
