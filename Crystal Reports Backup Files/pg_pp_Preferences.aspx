<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Preferences.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_Preferences" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .td_width20 {
            width: 20%;
        }

        .td_width5 {
            width: 5%;
        }

        .td_width10 {
            width: 10%;
        }

        .td_width15 {
            width: 15%;
        }

        .tblDoctorInfo input[type="text"] {
            width: 100%;
            border: none;
            border-bottom: 1px solid;
            outline: 0;
        }

        input[type="text"].calRight {
            width: 93%;
            background: white url(../Image/calender.png) right no-repeat;
            padding-right: 15px;
        }

        .btn-style {
            border: solid 1px #ffffff;
            border-radius: 5px;
            moz-border-radius: 5px;
            -webkit-box-shadow: 0px 0px 5px rgba(0,0,0,1.0);
            -moz-box-shadow: 0px 0px 5px rgba(0,0,0,1.0);
            box-shadow: 0px 0px 5px rgba(0,0,0,1.0);
            font-size: 20px;
            color: #ffffff;
            padding: 4px 20px;
            background: #053494;
            background: -webkit-gradient(linear, left top, left bottom, color-stop(0%,#053494), color-stop(100%,#499ed3));
            background: -moz-linear-gradient(top, #053494 0%, #499ed3 100%);
            background: -webkit-linear-gradient(top, #053494 0%, #499ed3 100%);
            background: -o-linear-gradient(top, #053494 0%, #499ed3 100%);
            background: -ms-linear-gradient(top, #053494 0%, #499ed3 100%);
            background: linear-gradient(top, #053494 0%, #499ed3 100%);
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#053494', endColorstr='#499ed3',GradientType=0 );
        }

        .td_width20 input[type='text'] {
            width: 70%;
            border: none;
            border-bottom: 1px solid;
            outline: 0;
        }

        input[type="radio"]:checked + label {
            font-weight: bold;
            font-style: italic;
        }

        select.ddlCombo {
            border: none;
            outline: 0;
            width: 100%;
            border-bottom: 1px solid;
        }

        div h3 {
            width: 80%;
        }
    </style>
    <style type="text/css">
        .message {
            position: fixed;
            border: 1px solid;
            border-radius: 3px;
            clear: both; /*padding: 15px;
            padding-left: 30px;*/
            _position: absolute; /* The inset shadow */
            -webkit-box-shadow: inset 1px 1px 0px 0px rgba(255, 255, 255, 0.65);
            -moz-box-shadow: inset 1px 1px 0px 0px rgba(255, 255, 255, 0.65);
            box-shadow: inset 1px 1px 0px 0px rgba(255, 255, 255, 0.65);
            width: 60%;
            border: 1px solid;
            color: #fff;
            display: none;
        }

        .info {
            border-color: #446d99;
            color: #446d99;
            background: #a5c8f4;
            left: 20%;
        }

        .error {
            border-color: #EC9494;
            color: #AB4343;
            background: #f6a2a2;
            left: 20%;
        }

        .warning {
            border-color: #FFCA77;
            color: #A96903;
            background: #ffe8c3;
            left: 20%;
        }

        .success {
            background-color: #61b832;
            border-color: #55a12c;
            color: #65715B;
            left: 20%;
        }

        .message h3 {
            margin: 0 0 5px 0;
        }

        .message p {
            margin: 0;
        }

        .message span.icon {
            display: inline-block;
            width: 30px;
            height: 25px;
            position: absolute;
            left: 7px;
            top: 40%;
            margin-top: -8px;
        }

        .message.success span.icon {
            background: url(../Image/success.png);
            background-size: 30px 24px;
            background-repeat: no-repeat;
        }

        .message.error span.icon {
            background: url(../Image/error.png);
            background-size: 30px 24px;
            background-repeat: no-repeat;
        }

        .message.warning span.icon {
            background: url(../Image/warning.png);
            background-size: 30px 24px;
            background-repeat: no-repeat;
        }

        .message.info span.icon {
            background: url(../Image/info.png);
            background-size: 30px 24px;
            background-repeat: no-repeat;
        }

        .closeDiv {
            display: block;
            float: right;
            width: 15px;
            height: 15px;
            background: url(../Image/cross.png) no-repeat center center;
        }
    </style>

    <script src="../Scripts/jquery.min.js" type="text/javascript"></script>

    <script src="../Scripts/jquery.dynDateTime.min.js" type="text/javascript"></script>

    <script src="../Scripts/calendar-en.min.js" type="text/javascript"></script>

    <link href="../css/calendar-blue.css" rel="stylesheet" type="text/css" />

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
                setTimeout(function () { obj.animate({ top: "0" }, 500) }, settings.delay);
            }
        }

        /** begin notification alerts
        -------------------------------------**/
        $(document).ready(function ($) {
            //$('.message').on('click', (function () {
            //    $(this).fadeTo('slow', 0, function () {
            //        $(this).slideUp("slow", function () {
            //            //$(this).remove();
            //            $(this).css('display', 'none');
            //        });
            //    });
            //}));
            $('.closeDiv').on('click', (function (event) {
                event.preventDefault();
                $('.message').fadeTo('slow', 0, function () {
                    $('.message').slideUp("slow", function () {
                        //$(this).remove();
                        $('.message').css('display', 'none');
                    });
                });
            }));
        });

        //        $(document).ready(function() {
        //            $("input.success_trigger").click(function() {
        //                $("#notify_success").css('opacity', '');
        //                $("#notify_success").notify();
        //                return false;
        //            });
        //        });
        function ShowDivOnSuccess() {
            $(document).ready(function () {
                $("#notify_success").css('opacity', '');
                $("#notify_success").notify();
                return false;
            });
        }
        function ShowDivOnError() {
            $(document).ready(function () {
                $("#notify_error").css('opacity', '');
                $("#notify_error").notify();
                return false;
            });
        }
        function ShowDivOnWarning() {
            $(document).ready(function () {
                $("#notify_warning").css('opacity', '');
                $("#notify_warning").notify();
                return false;
            });
        }
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%=txtDate.ClientID %>").dynDateTime({
                showsTime: false,
                ifFormat: "%m/%d/%Y", //"%Y/%m/%d %H:%M",
                daFormat: "%l;%M %p, %e %m,  %Y",
                align: "BR",
                electric: false,
                singleClick: false,
                displayArea: ".siblings('.dtcDisplayArea')",
                button: ".next()"
            });
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $(document).keyup(function (e) {
                if (e.keyCode == 27) { CloseThisPage(); }   // escape key maps to keycode `27`
            });
            $("input[name=rbgMargin]:radio").change(function () {
                var selected = $('input[name=rbgMargin]:checked').val();
                if (selected == "5") {
                    $('.OtherMargin').css('display', '');
                }
                else {
                    $('.OtherMargin').css('display', 'none');
                }
            });
            $("input[name=rbgContact]:radio").change(function () {
                var selected = $('input[name=rbgContact]:checked').val();
                if (selected == "4") {
                    $('.OtherContact').css('display', '');
                }
                else {
                    $('.OtherContact').css('display', 'none');
                }
            });
            $("input[name=rbgOcclusion]:radio").change(function () {
                var selected = $('input[name=rbgOcclusion]:checked').val();
                if (selected == "4") {
                    $('.OtherOcclusion').css('display', '');
                }
                else {
                    $('.OtherOcclusion').css('display', 'none');
                }
            });
            $("input[name=rbgPointicDesign]:radio").change(function () {
                var selected = $('input[name=rbgPointicDesign]:checked').val();
                if (selected == "6") {
                    $('.OtherPointicDesign').css('display', '');
                }
                else {
                    $('.OtherPointicDesign').css('display', 'none');
                }
            });
            $("input[name=rbgMetalCollar]:radio").change(function () {
                var selected = $('input[name=rbgMetalCollar]:checked').val();
                if (selected == "5") {
                    $('.OtherMetalCollar').css('display', '');
                }
                else {
                    $('.OtherMetalCollar').css('display', 'none');
                }
            });
            $("input[name=rbgUndercuts]:radio").change(function () {
                var selected = $('input[name=rbgUndercuts]:checked').val();
                if (selected == "4") {
                    $('.OtherUndercut').css('display', '');
                }
                else {
                    $('.OtherUndercut').css('display', 'none');
                }
            });
        });

        function onUpdatePanelcall() {

            $("input[name=rbgMargin]:radio").change(function () {
                var selected = $('input[name=rbgMargin]:checked').val();
                if (selected == "5") {
                    $('.OtherMargin').css('display', '');
                }
                else {
                    $('.OtherMargin').css('display', 'none');
                }
            });
            $("input[name=rbgContact]:radio").change(function () {
                var selected = $('input[name=rbgContact]:checked').val();
                if (selected == "4") {
                    $('.OtherContact').css('display', '');
                }
                else {
                    $('.OtherContact').css('display', 'none');
                }
            });
            $("input[name=rbgOcclusion]:radio").change(function () {
                var selected = $('input[name=rbgOcclusion]:checked').val();
                if (selected == "4") {
                    $('.OtherOcclusion').css('display', '');
                }
                else {
                    $('.OtherOcclusion').css('display', 'none');
                }
            });
            $("input[name=rbgPointicDesign]:radio").change(function () {
                var selected = $('input[name=rbgPointicDesign]:checked').val();
                if (selected == "6") {
                    $('.OtherPointicDesign').css('display', '');
                }
                else {
                    $('.OtherPointicDesign').css('display', 'none');
                }
            });
            $("input[name=rbgMetalCollar]:radio").change(function () {
                var selected = $('input[name=rbgMetalCollar]:checked').val();
                if (selected == "5") {
                    $('.OtherMetalCollar').css('display', '');
                }
                else {
                    $('.OtherMetalCollar').css('display', 'none');
                }
            });
            $("input[name=rbgUndercuts]:radio").change(function () {
                var selected = $('input[name=rbgUndercuts]:checked').val();
                if (selected == "4") {
                    $('.OtherUndercut').css('display', '');
                }
                else {
                    $('.OtherUndercut').css('display', 'none');
                }
            });


            $("#<%=txtDate.ClientID %>").dynDateTime({
                showsTime: false,
                ifFormat: "%m/%d/%Y", //"%Y/%m/%d %H:%M",
                daFormat: "%l;%M %p, %e %m,  %Y",
                align: "BR",
                electric: false,
                singleClick: false,
                displayArea: ".siblings('.dtcDisplayArea')",
                button: ".next()"
            });

            //$('.message').on('click', (function () {
            //    $(this).fadeTo('slow', 0, function () {
            //        $(this).slideUp("slow", function () {
            //            //$(this).remove();
            //            $(this).css('display', 'none');
            //        });
            //    });
            //}));
            $('.closeDiv').on('click', (function (event) {
                event.preventDefault();
                $('.message').fadeTo('slow', 0, function () {
                    $('.message').slideUp("slow", function () {
                        //$(this).remove();
                        $('.message').css('display', 'none');
                    });
                });
            }));
            ShowOthersTextboxes();
        }
        function ShowOthersTextboxes() {
            if ($('input[name=rbgMargin]:checked').val() == "5") {
                $('.OtherMargin').css('display', '');
            }
            else {
                $('.OtherMargin').css('display', 'none');
            }
            if ($('input[name=rbgContact]:checked').val() == "4") {
                $('.OtherContact').css('display', '');
            }
            else {
                $('.OtherContact').css('display', 'none');
            }
            if ($('input[name=rbgOcclusion]:checked').val() == "4") {
                $('.OtherOcclusion').css('display', '');
            }
            else {
                $('.OtherOcclusion').css('display', 'none');
            }
            if ($('input[name=rbgPointicDesign]:checked').val() == "6") {
                $('.OtherPointicDesign').css('display', '');
            }
            else {
                $('.OtherPointicDesign').css('display', 'none');
            }
            if ($('input[name=rbgMetalCollar]:checked').val() == "5") {
                $('.OtherMetalCollar').css('display', '');
            }
            else {
                $('.OtherMetalCollar').css('display', 'none');
            }

            if ($('input[name=rbgUndercuts]:checked').val() == "4") {
                $('.OtherUndercut').css('display', '');
            }
            else {
                $('.OtherUndercut').css('display', 'none');
            }
        }

        function setRadioButtonValue(group, value) {
            $("input[name=" + group + "][value=" + value + "]").attr('checked', 'checked');
        }

        function CloseThisPage() {
            var r = confirm("Do you want to exit?");
            if (r == true) {
                var IsFromMenuRedirect = $('#<%= hdnFromMenuRedirect.ClientID %>').val();
                if (IsFromMenuRedirect == "1") {
                    window.location.href = '../WebForm2.aspx';
                }
                else {
                    self.close();
                }
            }
        }
        function sellRadioButtonUnchecked(group) {
            $("input[name=" + group + "]").attr('checked', false);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="upnlContent" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="ddlCustomerList" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="ddlBranchList" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="ddlDoctorList" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnClose" EventName="Click" />
            </Triggers>
            <ContentTemplate>
                <div id="wrapper" align="center">
                    <div align="center" style="border: 1px solid #ccc; width: 65%; min-height: 95%;">
                        <div class="success message" id="notify_success">
                            <a class="closeDiv" href="#"></a>
                            <span class="icon"></span>
                            <h3>Congrats, you did it!</h3>
                            <p>
                                This is just a success notification message.
                            </p>
                        </div>
                        <div class="error message" id="notify_error">
                            <a class="closeDiv" href="#"></a>
                            <span class="icon"></span>
                            <h3>Something Went Wrong!</h3>
                            <p>
                                This is just a error notification message.
                            </p>
                        </div>
                        <div class="warning message" id="notify_warning">
                            <a class="closeDiv" href="#"></a>
                            <span class="icon"></span>
                            <h3>*Fields are Required!</h3>
                            <p>
                                This is just a required notification message.
                            </p>
                        </div>
                        <div id="header" style="padding-top: 10px;">
                            <asp:Image runat="server" ID="imgHeader" ImageUrl="~/Image/LG_Logo.png" Style="width: 99%;" />
                        </div>
                        <div id="divContent" style="text-align: left; width: 95%;">
                            Default Preferences highlighted in <b>bold</b> / <i>italics</i>
                            <br />
                            NOTE: Written instructions on Rx will always override preferences
                        <center>
                            <h3>
                                <span style="border: 1px solid #ccc; border-radius: 10px; padding: 5px; padding-left: 30px; font-size: 23px; padding-right: 30px; background-color: #499ED3; color: #FFF;">Doctor
                                    Preference Form </span>
                            </h3>
                        </center>
                            <table class="tblDoctorInfo">
                                <tr>
                                    <td class="td_width5">* Customer:
                                    </td>
                                    <td class="td_width15">
                                        <asp:DropDownList runat="server" ID="ddlCustomerList" class="ddlCombo" DataTextField="CustomerName"
                                            Visible="false" DataValueField="CustomerID" AutoPostBack="true" OnSelectedIndexChanged="ddlCustomerList_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtCustomerName" runat="server" ReadOnly="true"></asp:TextBox>
                                        <asp:TextBox ID="txtCustomerCode" runat="server" Visible="false" OnTextChanged="txtCustomerCode_TextChanged"
                                            AutoPostBack="true"></asp:TextBox>
                                    </td>
                                    <td class="td_width5">&nbsp;
                                    </td>
                                    <td class="td_width5">* Office:
                                    </td>
                                    <td class="td_width15">
                                        <asp:DropDownList runat="server" ID="ddlBranchList" class="ddlCombo" DataTextField="Description"
                                            DataValueField="CustomerBranchID" AutoPostBack="true" OnSelectedIndexChanged="ddlBranchList_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtBranchName" runat="server" ReadOnly="true" Visible="false"></asp:TextBox>
                                        <asp:TextBox ID="txtBranchCode" runat="server" Visible="false"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_width5">* Dr. Name:
                                    </td>
                                    <td class="td_width15">
                                        <asp:DropDownList runat="server" ID="ddlDoctorList" class="ddlCombo" DataTextField="Description"
                                            AutoPostBack="true" DataValueField="DoctorID" OnSelectedIndexChanged="ddlDoctorList_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtDoctorName" runat="server" ReadOnly="true" Visible="false"></asp:TextBox>
                                    </td>
                                    <td class="td_width5">&nbsp;
                                    </td>
                                    <td class="td_width5">Date:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtDate" runat="server" class="calRight" onkeypress="javascript:return false;"></asp:TextBox>
                                        <%--<img src="~/Image/calender.png"
                                runat="server" alt="Cal" />--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_width5">Phone:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_width5">&nbsp;
                                    </td>
                                    <td class="td_width5">Cell:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtCell" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_width5">Address:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtAddress" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_width5">&nbsp;
                                    </td>
                                    <td class="td_width5">City:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtCity" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_width5">State:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtState" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_width5">&nbsp;
                                    </td>
                                    <td class="td_width5">Office Hours:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtOfficeHrs" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_width5">Email:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="td_width5">&nbsp;
                                    </td>
                                    <td class="td_width5">Website:
                                    </td>
                                    <td class="td_width15">
                                        <asp:TextBox ID="txtWebsite" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                            <center>
                                <h3>
                                    <span style="font-size: 23px; color: #499ED3;"><u>Prosthesis Preferences</u></span></h3>
                            </center>
                            For tech questions, do we talk to
                        <asp:RadioButton ID="rbDoctor" GroupName="assistGroup" Text="Doctor" runat="server" />
                            <asp:RadioButton ID="rbAssistant" GroupName="assistGroup" Text="Assistant" runat="server" />
                            &nbsp;&nbsp;&nbsp;&nbsp;Name :
                        <asp:TextBox ID="txtAssistPerson" runat="server" Style="width: 35%; border: none; border-bottom: 1px solid; outline: 0;"></asp:TextBox><br />
                            Preferable mode of contact:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:RadioButton ID="rbAsistEmail" GroupName="contactGroup" Text="Email" runat="server" />&nbsp;
                        <asp:RadioButton ID="rbAsistText" GroupName="contactGroup" Text="Text" runat="server" />
                            &nbsp;&nbsp;&nbsp;&nbsp;Cell/Email :
                        <asp:TextBox ID="txtAssistContact" runat="server" Style="width: 35%; border: none; border-bottom: 1px solid; outline: 0;"></asp:TextBox><br />
                            <br />
                            <center>
                                You can change your preferences at any time, just call 1-855-GO-LAXMI
                            </center>
                            <br />
                            <table>
                                <tr>
                                    <td class="td_width20">
                                        <b>1. Margin</b><br />
                                        <asp:RadioButton ID="rbShoulderMargin" GroupName="rbgMargin" Text=" Shoulder Margin "
                                            value="1" runat="server" /><br />
                                        <asp:RadioButton ID="rbShoulderWithBevelMargin" GroupName="rbgMargin" Text=" Shoulder with Bevel Margin "
                                            value="2" runat="server" /><br />
                                        <asp:RadioButton ID="rbChamferMargin" GroupName="rbgMargin" Text=" Chamfer Margin "
                                            value="3" runat="server" /><br />
                                        <asp:RadioButton ID="rbFeatherMargin" GroupName="rbgMargin" Text=" Feather Margin "
                                            value="4" runat="server" /><br />
                                        <%--<asp:RadioButton ID="rbOtherMargin" GroupName="rbgMargin" Text=" Others " runat="server" value="5"
                                        value="OtherMargin" />--%>
                                        <asp:RadioButton ID="rbOtherMargin" GroupName="rbgMargin" Text=" Others " runat="server"
                                            value="5" />
                                        <asp:TextBox ID="txtOtherMargin" runat="server" class="OtherMargin" Style="display: none;"></asp:TextBox>
                                    </td>
                                    <td class="td_width10"></td>
                                    <td class="td_width20">
                                        <b>2. Contact</b><br />
                                        <asp:RadioButton ID="rbBroadContact" GroupName="rbgContact" Text=" Broad " runat="server"
                                            value="1" /><br />
                                        <asp:RadioButton ID="rbLightContact" GroupName="rbgContact" Text=" Light (Point)"
                                            value="2" runat="server" /><br />
                                        <asp:RadioButton ID="rbTightContact" GroupName="rbgContact" Text=" Tight " runat="server"
                                            value="3" /><br />
                                        <%--<asp:RadioButton ID="rbOtherContact" GroupName="rbgContact" Text=" Others " runat="server" value="4"
                                        value="OtherContact" />--%>
                                        <asp:RadioButton ID="rbOtherContact" GroupName="rbgContact" Text=" Others " runat="server"
                                            value="4" />
                                        <asp:TextBox ID="txtOtherContact" runat="server" class="OtherContact" Style="display: none;"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_width20">
                                        <b>3. Occlusion </b>
                                        <br />
                                        <asp:RadioButton ID="rbPositiveOcclusion" GroupName="rbgOcclusion" Text=" Positive Occlusion "
                                            value="1" runat="server" /><br />
                                        <asp:RadioButton ID="rbOutOfOcclusion" GroupName="rbgOcclusion" Text=" Out of Occlusion "
                                            value="2" runat="server" /><br />
                                        <asp:RadioButton ID="rbSlightlyOutOcclusion" GroupName="rbgOcclusion" Text=" Slightly Out "
                                            value="3" runat="server" /><br />
                                        <%--<asp:RadioButton ID="rbOtherOcclusion" GroupName="rbgOcclusion" Text=" Others " runat="server" value="4"
                                        value="OtherOcclusion" />--%>
                                        <asp:RadioButton ID="rbOtherOcclusion" GroupName="rbgOcclusion" Text=" Others " runat="server"
                                            value="4" />
                                        <asp:TextBox ID="txtOtherOcclusion" runat="server" class="OtherOcclusion" Style="display: none;"></asp:TextBox>
                                    </td>
                                    <td class="td_width10"></td>
                                    <td class="td_width20">
                                        <b>4. Pointic Design</b><br />
                                        <asp:RadioButton ID="rbFullRidgeLapPointicDesign" GroupName="rbgPointicDesign" Text=" Full Ridge Lap "
                                            value="1" runat="server" /><br />
                                        <asp:RadioButton ID="rbModifiedRidgeLapPointicDesign" GroupName="rbgPointicDesign"
                                            value="2" Text=" Modified Ridge Lap" runat="server" /><br />
                                        <asp:RadioButton ID="rbOvatePointicDesign" GroupName="rbgPointicDesign" Text=" Ovate "
                                            value="3" runat="server" /><br />
                                        <asp:RadioButton ID="rbBulletPointicDesign" GroupName="rbgPointicDesign" Text=" Bullet "
                                            value="4" runat="server" /><br />
                                        <asp:RadioButton ID="rbSanitaryPointicDesign" GroupName="rbgPointicDesign" Text=" Sanitary "
                                            value="5" runat="server" /><br />
                                        <%--<asp:RadioButton ID="rbOtherPointicDesign" GroupName="rbgPointicDesign" Text=" Others " value="6"
                                        runat="server" value="OtherPointicDesign" />--%>
                                        <asp:RadioButton ID="rbOtherPointicDesign" GroupName="rbgPointicDesign" Text=" Others "
                                            value="6" runat="server" />
                                        <asp:TextBox ID="txtOtherPointicDesign" runat="server" class="OtherPointicDesign"
                                            Style="display: none;"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_width20">
                                        <b>5. Metal Collar </b>
                                        <br />
                                        <asp:RadioButton ID="rbNoMetalCollar" GroupName="rbgMetalCollar" Text=" No Metal Collar "
                                            value="1" runat="server" /><br />
                                        <asp:RadioButton ID="rbLingualMetalCollar" GroupName="rbgMetalCollar" Text=" Metal Lingual Collar "
                                            value="2" runat="server" /><br />
                                        <asp:RadioButton ID="rb180DegMetalCollar" GroupName="rbgMetalCollar" Text=" 180&deg; Metal Collar "
                                            value="3" runat="server" /><br />
                                        <asp:RadioButton ID="rb360DegMetalCollar" GroupName="rbgMetalCollar" Text=" 360&deg; Metal Collar "
                                            value="4" runat="server" /><br />
                                        <%--<asp:RadioButton ID="rbOtherMetalCollar" GroupName="rbgMetalCollar" Text=" Others " value="5"
                                            runat="server" value="OtherMetalCollar" />--%>
                                        <asp:RadioButton ID="rbOtherMetalCollar" GroupName="rbgMetalCollar" Text=" Others "
                                            value="5" runat="server" />
                                        <asp:TextBox ID="txtOtherMetalCollar" runat="server" class="OtherMetalCollar" Style="display: none;"></asp:TextBox>
                                    </td>
                                    <td class="td_width10"></td>
                                    <td class="td_width20">
                                        <b>6. Less Clearance In Occlusion </b>
                                        <br />
                                        <asp:RadioButton ID="rbCallDoctorLessClrInOcclusion" GroupName="rbgLessClrInOcclusion"
                                            value="1" Text=" Call Doctor " runat="server" /><br />
                                        <asp:RadioButton ID="rbTrimOpposingLessClrInOcclusion" GroupName="rbgLessClrInOcclusion"
                                            value="2" Text=" Trim Opposing" runat="server" /><br />
                                        <asp:RadioButton ID="rbTrimPrepWithRedCopingLessClrInOcclusion" GroupName="rbgLessClrInOcclusion"
                                            value="3" Text=" Trim Prep With Reduction Coping " runat="server" /><br />
                                        <asp:RadioButton ID="rbTrimPrepWithoutRedCopingLessClrInOcclusion" GroupName="rbgLessClrInOcclusion"
                                            value="4" Text=" Trim Prep Without Reduction Coping " runat="server" /><br />
                                        <asp:RadioButton ID="rbMetalOcclusionLessClrInOcclusion" GroupName="rbgLessClrInOcclusion"
                                            value="5" Text=" Metal Occlusion Only " runat="server" /><br />
                                        <asp:RadioButton ID="rbMetalIslandLessClrInOcclusion" GroupName="rbgLessClrInOcclusion"
                                            value="6" Text=" Metal Island " runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="td_width20">
                                        <b>7. Undercuts in Prep</b><br />
                                        <asp:RadioButton ID="rbCallDoctorUndercut" GroupName="rbgUndercuts" Text=" Call Doctor "
                                            value="1" runat="server" /><br />
                                        <asp:RadioButton ID="rbTrimPrepWithRedCopingUndercut" GroupName="rbgUndercuts" Text=" Trim Prep With Reduction Coping "
                                            runat="server" value="2" /><br />
                                        <asp:RadioButton ID="rbAdjPrepWithRedCopingMarkInRedUndercut" GroupName="rbgUndercuts"
                                            value="3" Text=" Adjust Prep Without Reduction Coping (Mark in Red) " runat="server" /><br />
                                        <%--<asp:RadioButton ID="rbOtherUndercut" GroupName="rbgUndercuts" Text=" Others " runat="server" value="4"
                                        value="OtherUndercut" />--%>
                                        <asp:RadioButton ID="rbOtherUndercut" GroupName="rbgUndercuts" Text=" Others " runat="server"
                                            value="4" />
                                        <asp:TextBox ID="txtOtherUndercut" runat="server" class="OtherUndercut" Style="display: none;"></asp:TextBox>
                                    </td>
                                    <td class="td_width10"></td>
                                    <td class="td_width20">
                                        <b>8. Impression Issue</b><br />
                                        <asp:RadioButton ID="rbCallDoctorImpression" GroupName="rbgImpression" Text=" Call Doctor "
                                            value="1" runat="server" /><br />
                                        <asp:RadioButton ID="rbGoAheadImpression" GroupName="rbgImpression" Text=" Go Ahead (No Guarantee)*"
                                            value="2" runat="server" /><br />
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <br />
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn-style" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="btn-style" OnClick="btnClose_Click" />
                            <%--<input type="button" value="Close" class="btn-style" onclick="CloseME();"/>--%>
                        </div>
                    </div>
                </div>
                <asp:HiddenField ID="hdnFromMenuRedirect" runat="server" Value="0" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
