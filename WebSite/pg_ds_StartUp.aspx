<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ds_StartUp.aspx.cs"
    Inherits="DentaSoft.pg_ds_StartUp" Theme="DentaSoftSkin" StylesheetTheme="DentaSoftSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Labguru</title>

    <script src="Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="Scripts/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="https://ajax.microsoft.com/ajax/jQuery/jquery-1.4.2.min.js"></script>
    <script type="text/javascript">

        jQuery(window).bind('beforeunload', function (e) {
            debugger;
            var message = "Why are you leaving?";
            e.returnValue = message;
            DisposeAllRpt();
            return message;
        });


        //$(function () {
        //    $(window).on('beforeunload', function () {
        //        debugger;
        //        DisposeAllRpt();
        //      //  return "Please Log off Labguru properly before closing It.";
        //    });
        //});

        //function handleBrowserCloseButton(event) {
        //    // debugger;
        //    if (($(window).width() - window.event.clientX) < 35 && window.event.clientY < 0) {
        //        alert('Browser close button clicked');
        //    }
        //}

        function stopNavigate() {
            // debugger;
            //$(window).off('beforeunload');
        }

        function SetCurrency() {
            debugger;
            //var varTo = 'INR';
            //var varINRConvert = "0";
            //var SelectedUsers = [];

            //var varSource;
            //var app_id = "d9c17ed7e7d9caa7e4e49983cf06f38c";
            //debugger;
            //$.ajax({
            //    url: 'http://apilayer.net/api/live?access_key=' + app_id,
            //    dataType: 'jsonp',
            //    success: function (json) {
            //        debugger;
            //        varINRConvert = json.quotes.USDINR;
            //        varSource = json.source;

            //        SelectedUsers.push({
            //            CurrValue: varINRConvert
            //        });
            //        $.ajax({
            //            type: "POST",
            //            url: "pg_ds_StartUp.aspx/GetCurrentCurency",
            //            contentType: "application/json; charset=utf-8",
            //            data: JSON.stringify({ "CurrencyValue": SelectedUsers }),
            //            dataType: "json",
            //            success: function (data) {
            //                debugger;
            //            },
            //            error: function (xhr, error, response) {
            //                debugger;
            //            }
            //        });
            //    }
            //});
        }


        // document.onkeydown = function () {
        document.addEventListener('keydown', function (a) {
            document.getElementById("SSS").value = "OK";
            var keycode = (window.event) ? event.keyCode : e.keyCode; if (event.altKey == true) {
                document.getElementById("SSS").value = "NULL";
                return false;
            }
            if (keycode == 93) {
                event.returnValue = false;
            }
            document.getElementById("SSS").value = "SHIFT " + event.shiftKey;
            document.getElementById("SSS").value = "CONTROL " + event.ctrlKey;
            document.getElementById("SSS").value = "KEYCODE " + event.keyCode;
            debugger;
            if ((document.getElementById("hdfSoftwareSubComponentID") != null) && (document.getElementById("btnrdwinClose") != null)) {
                if (event.shiftKey == true && event.ctrlKey == true && event.keyCode == 73) {
                    document.getElementById("hdfSoftwareSubComponentID").value = "4,5032";
                    document.getElementById("btnrdwinClose").click();
                    event.returnValue = false;
                }
                if (event.shiftKey == true && event.ctrlKey == true && event.keyCode == 83) {
                    document.getElementById("hdfSoftwareSubComponentID").value = "4,5016";
                    document.getElementById("btnrdwinClose").click();
                    event.returnValue = false;
                }
            }



        }, true);

    </script>

    <script language="javascript" type="text/jscript">
        function GetRadWindow() { var oWindow = null; if (window.radWindow) { oWindow = window.radWindow; } else if (window.frameElement != null && window.frameElement.radWindow) { oWindow = window.frameElement.radWindow; } return oWindow; }
        function onBeforeClose(oWindow, arg) { if (oWindow.get_name() == "NavigationWindow") { arg.set_cancel(true); } }
        function ClosePage(navigateUrl) {
            debugger;
            var oManager = GetRadWindowManager();
            var windows = oManager.get_windows();
            var wnd = windows[0];
            if ((wnd.get_navigateUrl() != null)
                && (wnd.get_navigateUrl() != "WebForm2.aspx")) {
                if (confirm(document.getElementById("hdfMsg3").value) == true) {
                    document.getElementById("btnrdwinClose").click();
                    document.getElementById("hdfDataFieldID").value = navigateUrl;
                    wnd.setUrl(navigateUrl, 'NavigationWindow');
                }
                else {
                    event.returnValue = false;
                }
            } else {
                if ((wnd.get_navigateUrl() != "WebForm2.aspx") || (navigateUrl != "WebForm2.aspx")) {
                    document.getElementById("hdfDataFieldID").value = navigateUrl;
                }
                wnd.setUrl(navigateUrl, 'NavigationWindow');
            }

        }
        function ExitPageClick() { var oManager = GetRadWindowManager(); var windows = oManager.get_windows(); if (windows.length == 1) { if ((windows[0].get_navigateUrl() != null) && (windows[0].get_navigateUrl() != "WebForm2.aspx")) { if (confirm(document.getElementById("hdfMsg3").value) == true) { document.getElementById("btnrdwinClose").click(); document.getElementById("hdfDataFieldID").value = windows[0].get_navigateUrl(); windows[0].setUrl("WebForm2.aspx", 'NavigationWindow'); } } } else { if ((windows[(windows.length - 1)].get_navigateUrl() != null) && (windows[(windows.length - 1)].get_navigateUrl() != "WebForm2.aspx")) { if (confirm(document.getElementById("hdfMsg3").value) == true) { document.getElementById("btnrdwinClose").click(); document.getElementById("hdfDataFieldID").value = windows[(windows.length - 1)].get_navigateUrl(); windows[(windows.length - 1)].close(); } } } }
        function ExitAppClick() { if (confirm(document.getElementById("hdfMsg1").value)) { document.getElementById("btnrdwinClose").click(); window.close(); } else { return false; } }
        function SignOut() {
            if (confirm(document.getElementById("hdfMsg2").value) == true) {
                document.getElementById("hdfMsg2").value = "SignOut";
                stopNavigate();
                document.getElementById("btnrdwinClose").click();
            } else { return false; }
        }



        function CloseAllPage() {
            debugger;
            var oManager = GetRadWindowManager();
            var windows = oManager.get_windows();
            if (windows.length == 1) {
                if ((windows[0].get_navigateUrl() != null)
                    && (windows[0].get_navigateUrl() != "WebForm2.aspx")) {
                    if (true == true) {
                        document.getElementById("btnrdwinClose").click();
                        document.getElementById("hdfDataFieldID").value = windows[0].get_navigateUrl();
                        windows[0].setUrl("WebForm2.aspx", 'NavigationWindow');
                    }
                }
            }
            else {
                if ((windows[(windows.length - 1)].get_navigateUrl() != null)
                    && (windows[(windows.length - 1)].get_navigateUrl() != "WebForm2.aspx")) {
                    var varlength = windows.length;
                    window.location.href = "pg_ds_StartUp.aspx";
                    document.getElementById("btnrdwinClose").click();
                    //for (var i = 1; i <= varlength; i++) {
                    //    debugger;
                    //    if (windows.length == 1) {
                    //        windows.length = windows.length + 1;
                    //    }
                    //    if (true == true) {
                    //        debugger;
                    //       
                    //        document.getElementById("hdfDataFieldID").value = windows[(windows.length - i)].get_navigateUrl();
                    //        windows[windows.length - i].close();
                    //    }
                    //}
                }
            }
        }

        function onClicking(sender, eventArgs) {
            debugger;
            var item = eventArgs.get_item();
            var navigateUrl = item.get_navigateUrl();

            if (navigateUrl && navigateUrl != "#") {
                var oManager = GetRadWindowManager();
                var windows = oManager.get_windows(); if (windows.length == 1) {
                    if (windows[0].get_navigateUrl() != "WebForm2.aspx") {
                        if (confirm(document.getElementById("hdfMsg3").value) == true) {
                            // alert(document.getElementById("hdfPreviousPage").value);
                            document.getElementById("btnrdwinClose").click();
                            document.getElementById("hdfPreviousPage").value = navigateUrl;
                            // alert(document.getElementById("hdfPreviousPage").value);
                            document.getElementById("hdfDataFieldID").value = windows[0].get_navigateUrl(); windows[0].setUrl(navigateUrl, 'NavigationWindow');
                        } else {
                            event.returnValue = false;
                        }
                    } else {
                        document.getElementById("hdfDataFieldID").value = navigateUrl;
                        windows[0].setUrl(navigateUrl, 'NavigationWindow');
                    }
                } else {
                    for (var i = (windows.length - 1); i >= 0; i--) {
                        if (confirm(document.getElementById("hdfMsg3").value) == true) { document.getElementById("hdfDataFieldID").value = document.getElementById("hdfDataFieldID").value + "," + windows[i].get_navigateUrl(); if (i != 0) { windows[i].close(); } else { windows[i].setUrl(navigateUrl, 'NavigationWindow'); } } else { event.returnValue = false; document.getElementById("btnrdwinClose").click(); return; }
                    } document.getElementById("btnrdwinClose").click();
                }
            }
        }
        function ExitClick() { var oManager = GetRadWindowManager(); var windows = oManager.get_windows(); var wnd = windows[0]; if ((wnd.get_navigateUrl() != null) && (wnd.get_navigateUrl() != "WebForm2.aspx")) { if (confirm(document.getElementById("hdfMsg3").value)) { wnd.setUrl = null; wnd.close(); } else { event.returnValue = false; } } }
        function Close() { if (event.keyCode == 27) { if (confirm(document.getElementById("hdfMsg3").value)) { wnd.setUrl(navigateUrl); } else { return false; } } else { document.getElementById("btnClick1").click(); } }
        function OPEN(sender, eventArgs) { var item = eventArgs.get_item(); item.open(); }
        function MouseOver() { window.status = "s"; return true; }
        function ChangePasswordWindow() {
            var oManager = GetRadWindowManager();
            var oWnd = oManager.open("Admin/pg_Admin_ChangePassword.aspx");
            oWnd.center(true);
            oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
            oWnd.set_visibleTitlebar(true);
            oWnd.set_visibleStatusbar(false);
            oWnd.set_modal(true);
            oWnd.setSize(800, 800);
        }

       // setInterval(MyTooltip1, 300000);//--Vivek --Release alert
        function MyTooltip1() {
            var tooltip = $find("MyTooltip");
            $.ajax({
                type: "POST",
                url: "pg_ds_StartUp.aspx/MyTooltip1",
                data: '{}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    if (data.d != "") {
                        //  MyText.innerText = data.d;
                        $("#MyText").html(data.d);
                        tooltip.show();
                    }
                    else {
                        tooltip.hide();
                        MyText.innerText = "";
                    }
                },
                failure: function () {
                    debugger;
                    // alert("Success");
                },
                error: function (xhr, status, error) {
                    debugger;
                    // alert("error occured!!");
                }
            });
        }

        function DisposeAllRpt() {
            debugger;
            $.ajax({
                type: "POST",
                url: "pg_ds_StartUp.aspx/DisposeAllRpt",
                data: '{}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    // alert("Success");
                },
                failure: function () {
                    debugger;
                    // alert("Success");
                },
                error: function (xhr, status, error) {
                    debugger;
                    // alert("error occured!!");
                }
            });
        }


        //setInterval(SetCount, 300000);///5 min
        function SetCount() {
            // debugger;
            $.ajax({
                type: "POST",
                url: "pg_ds_StartUp.aspx/GetQueriesCount",
                //data: '{}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    // debugger;
                    if (data != null)
                        var parsedJson = JSON.parse(data.d);

                    if (parsedJson.length > 0) {
                        document.getElementById("lblNQ").innerText = JSON.parse(data.d)[0].COUNT;
                        if (document.getElementById("lblChat") != null)
                            document.getElementById("lblChat").innerText = JSON.parse(data.d)[0].Chat;
                    }
                }
            });
        }

        function popWin() {
            popupCenter("LinkForms/pg_pp_ShowQueryNotifications.aspx");
        }

        function popupCenter(url) {
            //  debugger;
            var title = "Query Details";
            var w = 1230, h = 550;
            var left = (screen.width / 2) - (w / 2);
            var top = (screen.height / 3) - (h / 3);
            var newWindow = window.open(url, title, 'toolbar=no, addressbar=no,location=no, directories=no, status=no, menubar=no, scrollbars=no, resizable=no, copyhistory=no, width=' + w + ', height=' + h + ', top=' + top + ', left=' + left);

            if (window.focus) {
                newWindow.focus();
            }
        }


        function popChatWin(UserID) {
            // debugger;
            popupCenter_Chat("LabguruChat.aspx");
        }
        var newChatWindow = false;
        function popupCenter_Chat(url) {
            // debugger;
            if (newChatWindow && !newChatWindow.closed) {  //checks to see if window is open
                newChatWindow.focus();
            }
            else {
                var title = "Labguru Chat";
                var w = 520, h = 485;
                var left = (screen.width / 2) + 145;
                var top = (screen.height / 3) - (h / 6);
                newChatWindow = window.open(url, title, 'toolbar=no, addressbar=no,location=no, directories=no, status=no, menubar=no, scrollbars=no, resizable=no, copyhistory=no, width=' + w + ', height=' + h + ', top=' + top + ', left=' + left);
                //    debugger;
            }

            if (window.focus) {
                newChatWindow.focus();
            }
        }


        function myFunction() {
            // window.open("Calcy.html", "_blank", "top=300, left=200, width=480, height=340");
            popupCenter_Chat("Calcy.html");

        }



    </script>



    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>



    <style type="text/css">
        .message {
            position: fixed;
            border: 1px solid;
            border-radius: 10px;
            clear: both;
            padding: 10px;
            /*padding-left: 30px;*/
            _position: absolute; /* The inset shadow */
            -webkit-box-shadow: inset 1px 1px 0px 0px rgba(255, 255, 255, 0.65);
            -moz-box-shadow: inset 1px 1px 0px 0px rgba(255, 255, 255, 0.65);
            box-shadow: inset 1px 1px 0px 0px rgba(255, 255, 255, 0.65);
            width: 42%;
            border: 1px solid;
            display: none;
            left: 22%;
            background-color: skyblue;
            border-color: #55a12c;
            text-align: center;
        }

        .MyTooltip {
            background-color: #f44336;
            color: white;
            opacity: 1;
            transition: opacity 0.6s;
            margin-bottom: 15px;
            Width: 670px;
            Height: 250px;
            text-align: center;
            border: 3px solid green;
        }
    </style>
    <script type="text/javascript">
        $.fn.notify = function (settings_overwrite) {
            settings = {
                placement: "top",
                default_class: ".message",
                delay: 0
            };
            $.extend(settings, settings_overwrite);

            $(settings.default_class).each(function () { $(this).hide(); });

            $(this).show().css(settings.placement, -$(this).outerHeight());
            obj = $(this);

            if (settings.placement == "bottom") {
                setTimeout(function () { obj.animate({ bottom: "0" }, 500) }, settings.delay);
            }
            else {
                setTimeout(function () { obj.animate({ top: "16" }, 500) }, settings.delay);
            }
        }

        /** begin notification alerts
        -------------------------------------**/
        $(document).ready(function () {
            debugger;
            $("#notify_success").css('opacity', '');
            $("#notify_success").notify();

            //$("#Support").css('opacity', '');
            //$("#Support").notify();


        });

        $(document).ready(function () {
            $.each($('.ui-li-count'), function (i, v) {
                if ($(this).html() == 0) {
                    $(this).hide();
                }
            });
        });

        function display_c() {
            var refresh = 1000; // Refresh rate in milli seconds
            mytime = setTimeout('display_ct()', refresh)
        }

        function display_ct() {
            var x = new Date()
            // x = x.toLocaleString("en-GB");
            document.getElementById('ct').innerHTML = x;
            display_c();
        }
    </script>

    <%--<script language="javascript" type="text/javascript">
        //Session timeout in minute.
        debugger;
        var sessionTimeout = 30;

        //Session timeout warning before 2 minute.
        var sessionTimeoutWarning = parseInt(sessionTimeout) - 2;

        //Session timeout in millisecond.
        var sTimeout = parseInt(sessionTimeout) * 60 * 1000;

        setTimeout('SessionWarning()', sTimeout);

       // setTimeout(' Redirect()', sTimeout);
        function SessionWarning() {
            //Calculating minutes before timeout in millisecond.
            var minutesForExpiry = (parseInt(sessionTimeout) - parseInt(sessionTimeoutWarning));

            var message = "Your session will expire in another " + minutesForExpiry + " mins! Please refresh the page before the session expires";
            alert(message);

            setTimeout('Redirect()', (minutesForExpiry * 1000 * 60));

        }

        function Redirect() {
            var msg = "Session expired. You will be redirected to login page";
            alert(msg);
            window.location = "index.aspx";
        }

    </script>--%>
    <link href="Image/favicon.ico" rel="shortcut icon" />
</head>
<body bgcolor="#ffffff" onload="display_ct();">

    <form id="frmStartup" runat="server" style="height: 100%" contextmenu="true">

        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnClick1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="RadWindowManager1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="btnChangePassword" />
                        <%-- <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="MainMenu">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnrdwinClose" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnClick1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDataFieldID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPreviousPage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnChangePassword">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnChangePassword" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="impNQ5">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblNQ" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnFinancialYear" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="impSv">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpSessionView" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSView" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="FinancialYear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpFinancialYear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblFinancialYear1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tbfi" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbFinancialYear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="lblColon6f" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblColon5f" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblLoginOUCapFinance" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnFinancialYear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblLoginOUName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblLoginFinancialYear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpFinancialYear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="impNQ5" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNQ" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbFinancialYear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnFinancialYear" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="LoginInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpLoginInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


            </AjaxSettings>
        </telerik:RadAjaxManager>
        <telerik:RadWindowManager ID="RadWindowManager1" runat="server" SkinID="DentaSoft_Window"
            ReloadOnShow="true" IconUrl="../Image/eSolution.ico" RestrictionZoneID="fraPageContainer"
            KeepInScreenBounds="true" VisibleTitlebar="false" VisibleStatusbar="false" DestroyOnClose="true"
            TabIndex="-1" OnClientBeforeClose="onBeforeClose">
            <Windows>
                <telerik:RadWindow ID="NavigationWindow" runat="server" Modal="false" InitialBehaviors="Maximize"
                    BorderStyle="None" BorderWidth="0px" TabIndex="-1" Behaviors="None" ShowContentDuringLoad="true"
                    OnClientBeforeClose="onBeforeClose" VisibleOnPageLoad="true" NavigateUrl="WebForm2.aspx"
                    RestrictionZoneID="fraPageContainer">
                </telerik:RadWindow>
            </Windows>
        </telerik:RadWindowManager>


        <telerik:RadToolTip ID="MyTooltip" Position="Center" runat="server" Width="700px" Height="50px"
            RelativeTo="Mouse" ManualClose="true" Animation="Slide" ManualCloseButtonText="Close Me" ShowCallout="true"
            BackColor="Gray" BorderColor="Black" Font="Sans-serif">
            <div class="MyTooltip" style="text-align: center;">
                <table>
                    <tr>
                        <td>
                            <asp:Label runat="server" ID="MyText" Font-Bold="true" Style="font-size: x-large;"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </telerik:RadToolTip>

        <div class="message" id="notify_success" style="width: 700px; height: 25px; display: none;">
            <asp:Label ID="lblLoginOUName" runat="server" Text="" Style="color: white; font-size: 15px; font-family: 'Times New Roman'; font-weight: bold;"></asp:Label>
            <br />
            <span style="color: white;">Current Date & Time : </span><span id='ct' style="color: white;"></span>
        </div>



        <input type="button" onclick="DisposeAllRpt();" value="dont click me" style="display: none;" />

        <table cellpadding="0" cellspacing="0" border="0" width="100%">
            <tr>
                <td valign="top" width="10" height="7">
                    <img alt="" src="image/Page_Left_Curve_Top.gif" border="0" />
                </td>
                <td height="7" style="background: url(image/Page_Top_Border.gif) repeat-x top;" valign="top"></td>
                <td valign="top" height="7" width="10">
                    <img alt="" src="image/Page_Right_Curve_Top.gif" border="0" />
                </td>
            </tr>
            <tr>
                <td width="7" style="background: url(image/Page_Left_Border.gif) repeat-y left;" valign="top"></td>
                <td valign="top">
                    <!-- Table for Main Page Container Starts -->
                    <table cellpadding="0" cellspacing="0" border="0" class="main_outer_container">
                        <tr>
                            <td valign="top" style="width: 100%">
                                <table class="main_outer_container" cellpadding="0" cellspacing="0" border="0" style="table-layout: auto">
                                    <tr>
                                        <td valign="top">
                                            <table class="main_outer_container" cellpadding="0" cellspacing="0" border="0">
                                                <tr style="background-color: White;" valign="top">
                                                    <td style="width: 250px" valign="top">
                                                        <img alt="" src="Image/Labguru_landing_page_logo_small.gif" />
                                                        &nbsp;&nbsp;&nbsp;
                                                        <span style="text-align: inherit; font-weight: bold; font-size: 15px; color: darkgreen;">
                                                            <a href="http://supportlaxmigroup.com/" target="_blank" title="Click to connect support system of Labguru">Labguru Support</a>
                                                        </span>
                                                         
                                                        <span class="user_info" style="text-align: match-parent; display: none;">
                                                            <asp:ImageButton ID="LoginInfo" runat="server" ToolTip="Login Info." Style="font-weight: bold;" Height="30px" Width="35px"
                                                                ImageUrl="~/Image/LoginInfo.png" TabIndex="-1" OnClick="LoginInfo_Click" Visible="false" />
                                                            <asp:Label ID="Label2" runat="server" Text=" " Style="color: blue; font-weight: bold; vertical-align: top;"></asp:Label>
                                                            <telerik:RadToolTip ID="tltpLoginInfo" Position="Center" Animation="Resize"
                                                                runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="500px"
                                                                Height="300px" ShowEvent="FromCode" ContentScrolling="Auto">
                                                                <asp:Table runat="server">
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginApplicationID_lab" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login ApplicationID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginApplicationID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LocalCurrencyID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Local CurrencyID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon6" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LocalCurrencyID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginReferenceID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login ReferenceID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon7" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginReferenceID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginLanguageID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login LanguageID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon8" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginLanguageID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="FinancialYearClose_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Financial Year Close" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon9" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="FinancialYearClose" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="FinancialYearClose_New_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Financial Year Close_New" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon10" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="FinancialYearClose_New" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginFinancialYearID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Financial Year ID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon11" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginFinancialYearID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginFinancialYear_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Financial Year " SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon12" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginFinancialYear" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginOrganizationUnitID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Organization UnitID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon13" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginOrganizationUnitID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginOrganizationUnitCode_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Organization Unit Code" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon14" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginOrganizationUnitCode" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginOULegacyCode_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login OU LegacyCode" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon15" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginOULegacyCode" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginOrganizationID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login OrganizationID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon16" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginOrganizationID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginOrganization_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Organization" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon17" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginOrganization" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="RoleTypeID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Role TypeID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon18" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="RoleTypeID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginRoleTypeID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login RoleTypeID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon19" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginRoleTypeID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginUserRole_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login UserRole" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon20" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginUserRole" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginUserID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login UserID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon21" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginUserID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginUser_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login User" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon22" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginUser" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginUserDescription_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login User Description" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon23" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginUserDescription" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginCompanyChartOfAccountID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Company ChartOfAccountID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon24" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginCompanyChartOfAccountID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginCompanyChartOfAccountCode_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Company ChartOfAccountCode" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon25" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginCompanyChartOfAccountCode" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginCompanyChartOfAccount_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Company ChartOfAccount" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon26" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginCompanyChartOfAccount" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginCompanyID_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login CompanyID" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon27" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginCompanyID" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginCompanyCode_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login CompanyCode" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon28" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginCompanyCode" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginCompany_lbl" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Company" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon29" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="LoginCompany" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginServerDate" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Server Date" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon111" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginServerDateSet" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginLastDateTime_lbl" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Last DateTime" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Label4" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="LoginLastDateTime" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="MailBoxLayerApiKey_lbl" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="MailBox Layer Api Key" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Label5" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="MailBoxLayerApiKey" runat="server" Font-Bold="true" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="Label3" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Do Not Allow PastDateEntry" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Label6" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Do_Not_Allow_PastDateEntry" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="Label8" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Do Not Allow FutureDateEntry" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Label9" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Do_Not_Allow_FutureDateEntry" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>

                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="Label7" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Is Super Admin" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Label10" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Is_SuperAdmin" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>

                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="Label11" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Allow Charge RedoCase" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Label12" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="AllowChargeRedoCase" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="Label13" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Allow Change Purchase Rate" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Label14" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="AllowChangePurchaseRate" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>

                                                                </asp:Table>
                                                            </telerik:RadToolTip>
                                                        </span>


                                                        <span class="user_info" style="text-align: match-parent; display: none;">


                                                            <asp:ImageButton ID="impSv" runat="server" ToolTip="Session View" Style="font-weight: bold;"
                                                                ImageUrl="~/Image/eye(2).png" TabIndex="-1" OnClick="impSv_Click" Visible="false" />

                                                            <asp:Label ID="lblSv" runat="server" Text=" " Style="color: blue; font-weight: bold; vertical-align: top;" Visible="false"></asp:Label>
                                                            <telerik:RadToolTip ID="tltpSessionView" Position="Center" Animation="Resize"
                                                                runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="510px"
                                                                Height="200px" ShowEvent="FromCode" ContentScrolling="Auto">
                                                                <asp:Label ID="lblSView" runat="server" Style="color: blue; font-weight: bold; vertical-align: top;"></asp:Label>
                                                                <asp:Button ID="btnSessionKill" runat="server" Text="Session Kill" Width="80px"
                                                                    OnClick="btnSessionKill_Click" CssClass="btn_TurGreen" TabIndex="25" />
                                                            </telerik:RadToolTip>
                                                        </span>
                                                        <span class="user_info" style="text-align: match-parent; display: none;">
                                                            <asp:ImageButton ID="impNQ5" runat="server" ToolTip="Query Notifications" Style="font-weight: bold;"
                                                                ImageUrl="~/Image/Notification.jpg" OnClientClick="popWin(); return false;" TabIndex="-1" />
                                                            <asp:Label ID="lblNQ" runat="server" Text=" " Style="color: blue; font-weight: bold; vertical-align: top;"></asp:Label>
                                                        </span>
                                                    </td>
                                                    <td align="right">
                                                        <span class="user_info" style="text-align: match-parent;">
                                                            <asp:ImageButton ID="FinancialYear" runat="server" ToolTip="Change Financial Year" Width="35px" Style="font-weight: bold;"
                                                                ImageUrl="~/Image/Financial_Year.png" Height="30px" TabIndex="-1" OnClick="FinancialYear_Click" />

                                                            <telerik:RadToolTip ID="tltpFinancialYear" Position="Center" Animation="Resize"
                                                                runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="400px" Height="170px" ShowEvent="FromCode" ContentScrolling="Auto">
                                                                <asp:Table runat="server" ID="tbfi">
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="lblLoginUserCap_Finanace" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login User" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon1f" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblLoginUserfinance" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>

                                                                    <asp:TableRow>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblLoginCompanyCapfinance" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Company" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon3f" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblLoginCompanyfinance" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblLoginFinancialYearCapFinance" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Financial Year " SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon4f" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblLoginFinancialYearFinance" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblLoginOUCapFinance" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Login Organization Unit" SkinID="NoSkin" Visible="false"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon5f" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin" Visible="false"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblLoginOUFinance" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblOrganizationUnit" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                                                                Text="Current Organization Unit" SkinID="NoSkin" Visible="false"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="lblColon6f" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin" Visible="false"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="DentaSoft_Max_Combo" TabIndex="1" ZIndex="50001" Style="color: Black; font-family: Tahoma; font-size: 11px; width: 200px;" OnSelectedIndexChanged="cmbOrganizationUnit_SelectedIndexChanged"
                                                                                AccessibilityMode="true" AutoPostBack="true" Visible="false">
                                                                            </telerik:RadComboBox>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>
                                                                        <asp:TableCell>
                                                                            <asp:Label ID="lblCurrentFinancialYear" runat="server" Text="Current Financial Year" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell VerticalAlign="Middle">
                                                                            <asp:Label ID="Label1" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                                                                SkinID="NoSkin"></asp:Label>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell>
                                                                            <telerik:RadComboBox ID="cmbFinancialYear" runat="server" SkinID="DentaSoft_Max_Combo" TabIndex="1" ZIndex="50001" Style="color: Black; font-family: Tahoma; font-size: 11px; width: 200px;"
                                                                                AccessibilityMode="true">
                                                                            </telerik:RadComboBox>
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                    <asp:TableRow>

                                                                        <asp:TableCell>
                                                                        </asp:TableCell>
                                                                        <asp:TableCell>

                                                                        </asp:TableCell>
                                                                        <asp:TableCell>
                                                                            <br />
                                                                            <asp:Button ID="btnFinancialYear" runat="server" Text="Confirm" CssClass="btn_TurGreen" Width="100px" OnClick="btnFinancialYear_Click" TabIndex="2" />
                                                                        </asp:TableCell>
                                                                    </asp:TableRow>
                                                                </asp:Table>
                                                            </telerik:RadToolTip>
                                                        </span>
                                                        <asp:ImageButton ID="ImageButton1" runat="server" ToolTip="Calculator" Style="font-weight: bold;"
                                                            ImageUrl="~/Calcy/Calcy.png" Width="25px" TabIndex="-1" OnClientClick="myFunction(); return false;" />


                                                        <span class="user_info" style="text-align: match-parent; display: none;">
                                                            <asp:ImageButton ID="imgbtnChat" runat="server" ToolTip="Labguru Chat" Style="font-weight: bold;"
                                                                ImageUrl="~/Image/Chat.jpg" TabIndex="-1" OnClientClick="popChatWin(this.getAttribute('UserID')); return false;" />
                                                            <asp:Label ID="lblChat" runat="server" Text=" " Style="color: blue; font-weight: bold; vertical-align: top;"></asp:Label>
                                                        </span>

                                                        <%--<span class="user_info" style="text-align: match-parent;">
                                                            <asp:ImageButton ID="imgbtnChat" runat="server" ToolTip="Send Messages" Style="font-weight: bold;"
                                                                ImageUrl="~/Image/Chat.jpg" TabIndex="-1" OnClick="imgbtnChat_Click" />
                                                            <asp:Label ID="lblChat" runat="server" Text=" " Style="color: blue; font-weight: bold; vertical-align: top;"></asp:Label>
                                                        </span>--%>

                                                        <%--<span class="user_info">
                                                            <asp:ImageButton ID="imgRQ1" runat="server" ToolTip="Resolved Queries" Style="font-weight: bold;"
                                                                ImageUrl="~/Image/BlueSquare_32x32.png" OnClick="impNQ_Click" TabIndex="-1" />
                                                            <asp:Label ID="lblRQ" runat="server" Text="0" Style="color: skyblue; font-weight: bold; vertical-align: top;"></asp:Label>
                                                        </span>

                                                        <span class="user_info">
                                                            <asp:ImageButton ID="imgPR6" runat="server" ToolTip="Portal Response" Style="font-weight: bold;"
                                                                ImageUrl="~/Image/RedCircle_32x32.png" OnClick="impNQ_Click" TabIndex="-1" />
                                                            <asp:Label ID="lblPR" runat="server" Text="0" Style="color: red; font-weight: bold; vertical-align: top;"></asp:Label>
                                                        </span>--%>

                                                        <asp:ImageButton ID="btnChangePassword" runat="server" ToolTip="Change Password"
                                                            ImageUrl="~/Image/ChangePassword_New1.gif" OnClick="Changepassword_Click" TabIndex="-1" />
                                                        <span class="user_info">
                                                            <img alt="" src="Image/LoginUser.bmp" id="imgbtnLoginInformation" runat="server" />
                                                        </span><span class="user_info">
                                                            <img alt="Close Currently Opened Page" title="Close Currently Opened Page" src="Image/PageClose.jpg"
                                                                id="imgbtnPageExit" onclick="ExitPageClick()" style="cursor: pointer;" />
                                                        </span><span class="user_info">
                                                            <img alt="Log Out From Application" src="Image/SignOut.jpg" title="Log Out From Application"
                                                                id="imgbtnSignOut" onclick="SignOut();" style="cursor: pointer;" />
                                                        </span><span class="user_info">
                                                            <img alt="Exit From Application" src="Image/CloseApplication.jpg" title="Exit From Application"
                                                                id="imgbtnPageExitApp" onclick="ExitAppClick()" style="cursor: pointer;" />
                                                        </span>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table cellpadding="0" cellspacing="0" border="0" width="100%" id="tblMenu" runat="server">
                                                <tr>
                                                    <td style="width: 100%; background-color: #D8D7AF">
                                                        <telerik:RadMenu ID="MainMenu" runat="server" OnClientItemFocus="OPEN" OnItemCreated="MainMenu_ItemCreated"
                                                            OnItemDataBound="MainMenu_ItemDataBound" TabIndex="1"
                                                            OnClientItemClicked="onClicking">
                                                            <CollapseAnimation Type="None" />
                                                        </telerik:RadMenu>

                                                    </td>
                                                </tr>
                                            </table>
                                            <table class="main_outer_container" cellpadding="0" cellspacing="0" border="0" id="tblMenu1"
                                                runat="server">
                                                <tr>
                                                    <td valign="bottom" height="3px" style="background: url(image/hr2.gif) repeat-x bottom; width: 100%; background-color: #D8D7AF"></td>
                                                </tr>
                                            </table>
                                            <table cellpadding="0" cellspacing="0" border="0" style="background-color: #D8D7AF; width: 100%"
                                                id="tblMenu2" runat="server">
                                                <tr>
                                                    <td valign="middle" height="25px" style="background-color: #D8D7AF; width: 100%; text-align: center">
                                                        <asp:Label ID="lblLoginClientCap" runat="server" Text="Welcome " ForeColor="#208787"
                                                            SkinID="NoSkin" Font-Size="15px"></asp:Label>
                                                        <asp:Label ID="lblLoginClient" runat="server" Font-Size="15px" Font-Bold="true" ForeColor="#208787"
                                                            SkinID="NoSkin"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
                <td width="7" style="background: url(image/Page_Right_Border.gif) repeat-y right;"></td>
            </tr>
            <tr>
                <td width="7" style="background: url(image/Page_Left_Border.gif) repeat-y left;"></td>
                <td>
                    <iframe id="fraPageContainer" name="PageContainer"
                        style="height: 780px; width: 100%; background-color: White;" frameborder="0" scrolling="no"></iframe>
                </td>
                <td width="7" style="background: url(image/Page_Right_Border.gif) repeat-y right;"></td>
            </tr>
            <tr>
                <td valign="bottom" height="7" width="10">
                    <img alt="" src="image/Page_Left_Curve_Bottom.gif" border="0" />
                </td>
                <td height="7" style="background: url(image/Page_Bottom_Border.gif) repeat-x bottom;"></td>
                <td height="7" width="10" valign="bottom">
                    <img alt="" src="image/Page_Right_Curve_Bottom.gif" border="0" />
                </td>
            </tr>
        </table>
        <telerik:RadToolTip ID="tltpLoginInformation" Position="MiddleLeft" Animation="Resize"
            runat="server" Width="450px" Height="130px" ManualClose="false" ShowEvent="OnMouseOver"
            TargetControlID="imgbtnLoginInformation" ContentScrolling="None" IsClientID="true">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginUserCap" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login User" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon1" runat="server" Font-Bold="true" ForeColor="#208787" Text=" :"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginUser" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginOrganizationCap" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login Organization" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon2" runat="server" Font-Bold="true" ForeColor="#208787" Text=" :"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginOrganization" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginCompanyCap" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login Company" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon3" runat="server" Font-Bold="true" ForeColor="#208787" Text=" :"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginCompany" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginFinancialYearCap" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login Financial Year " SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon4" runat="server" Font-Bold="true" ForeColor="#208787" Text=" :"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginFinancialYear" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginOUCap" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login Organization Unit" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon5" runat="server" Font-Bold="true" ForeColor="#208787" Text=" :"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginOU" runat="server" Font-Bold="true" ForeColor="#208787" SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLastLogindatetime" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Last Login Date Time" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon222" runat="server" Font-Bold="true" ForeColor="#208787" Text=" :"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLastLogindatetimeSet" runat="server" Font-Bold="true" ForeColor="#208787" SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpLoginInformation_Portal" Position="MiddleLeft" Animation="Resize"
            runat="server" Width="450px" Height="100px" ManualClose="false" ShowEvent="OnMouseOver"
            TargetControlID="imgbtnLoginInformation" ContentScrolling="None" IsClientID="true">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginUserCap_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login User" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon1_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text=" :" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginUser_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginCustomerCap_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login Customer" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon3_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text=" :" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginCustomer_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginCompanyCap_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login Company" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon2_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text=" :" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginCompany_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginOfficeCap_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login Office" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon4_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text=" :" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginOffice_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblLoginDoctorCap_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text="Login Doctor" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblColon5_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            Text=" :" SkinID="NoSkin"></asp:Label>
                    </td>
                    <td valign="middle">
                        <asp:Label ID="lblLoginDoctor_Portal" runat="server" Font-Bold="true" ForeColor="#208787"
                            SkinID="NoSkin"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <%--<asp:HiddenField ID="hdfCurrenyID" runat="server" />--%>
        <asp:HiddenField ID="hdfMsg1" runat="server" />
        <asp:HiddenField ID="hdfMsg2" runat="server" />
        <asp:HiddenField ID="hdfMsg3" runat="server" />
        <asp:HiddenField ID="hdfDataFieldID" runat="server" />
        <asp:HiddenField ID="hdfPreviousPage" runat="server" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <input type="text" id="SSS" style="display: none;" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <%-- <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" DestroyOnClose="true"
        Modal="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>--%>
    </form>
</body>
</html>
