<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="DentaSoft.Index"
    Theme="DentaSoftSkin" StylesheetTheme="DentaSoftSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title></title>

    <script src="Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="Scripts/Script.js" type="text/javascript"></script>
    <script src="Scripts/Script_New.js" type="text/javascript"></script>
    <script src="Scripts/GridFunctions.js" type="text/javascript"></script>


    <%--    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>--%>


    <script type="text/javascript">
        function CloseForm() {
            debugger
            var controller = Telerik.Web.UI.RadToolTipController.getInstance();
            $("#txtPassword_text").focus();
            var tooltip = controller.get_activeToolTip();
            if (tooltip) tooltip.hide();
        }


        function Open_Admin_MUser_ForgotPassword(varUserCode) {
            var oWnd = radopen("Admin/pg_pp_Admin_MUser_ForgotPassword.aspx?UserCode=" + varUserCode, "rdWinLinkPage1");
            oWnd.Center();
        }

    </script>
    <style type="text/css">
        body {
            overflow: hidden;
        }


        .btn_Exit {
            display: inline-block;
            padding: 6px 10px;
            font-size: 12px;
            cursor: pointer;
            text-align: center;
            text-decoration: none;
            outline: none;
            color: #fff;
            border: none;
            border-radius: 8px;
            background-color: #ff6c6c;
            box-shadow: 0 2px 6px 0 rgba(0,0,0,0.2), 0 3px 2px 0 rgba(0,0,0,0.19);
        }

            .btn_Exit:hover {
                content: '\00bb';
                position: absolute;
                /*opacity: 0;*/
                top: 0;
                /*right: -20px;*/
                transition: 0.5s;
                height: 30px;
                background-color: #b11000;
                cursor: pointer;
                display: inline-block;
                position: relative;
                transition: 0.5s;
            }

        .btn_Login {
            display: inline-block;
            padding: 6px 10px;
            font-size: 12px;
            cursor: pointer;
            text-align: center;
            text-decoration: none;
            outline: none;
            color: #fff;
            border: none;
            border-radius: 8px;
            background-color: #36bda4;
            box-shadow: 0 2px 6px 0 rgba(0,0,0,0.2), 0 3px 2px 0 rgba(0,0,0,0.19);
        }

            .btn_Login:hover {
                content: '\00bb';
                position: absolute;
                /*opacity: 0;*/
                top: 0;
                /*right: -20px;*/
                transition: 0.5s;
                height: 30px;
                background-color: #13a2dc;
                cursor: pointer;
                display: inline-block;
                position: relative;
                transition: 0.5s;
            }
        /*.btn_Login span {
             
            }

         .btn_Login span:after {
                  
                }*/

        /*.btn_Login:hover span {
                padding-right: 25px;
            }

                .btn_Login:hover span:after {
                    opacity: 1;
                    right: 0;
                }*/

        /*.btn_Login:active {
        background-color: #3e8e41;
        transform: translateY(4px);
    }*/
    </style>
     
</head>
<body bgcolor="#ffffff">
    <form id="frmLogin" runat="server" defaultbutton="btnUserLogin">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        </telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnUserLogin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="captchaLogin" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRoleTypeLogin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnUserRoleTypeLogin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCompany">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCompanyCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnBack">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCompanyLogin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCustomerLogin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnBackToLogin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLoginType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserRoleTypeSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserCompanyOUSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpChangePassword">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnUserLogin" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpChangePassword" UpdatePanelRenderMode="Inline" />                       
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnUserLogin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnUserLogin" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpChangePassword" UpdatePanelRenderMode="Inline" />                       
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
         
        <%-- <input type="text" style=" border-style: none;
    border-bottom:  outset gray  ;
border-top: none;border-left:none;border-right:none""  />--%>

        <asp:Panel ID="pnlCustomerLogin" runat="server" Visible="false">
            <table align="center" style="width: 100%; height: 550px; table-layout: fixed; background-image: url('image/Client_Portal_Login.jpg'); background-position: top; background-repeat: no-repeat;"
                border="0" cellpadding="0"
                cellspacing="0">
                <tr>
                    <td>
                        <asp:Panel ID="pnlCPUserSelection" runat="server" Visible="false">
                            <table border="0">
                                <tr>
                                    <td style="height: 100px; width: 420px;">&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td style="width: 300px;">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td align="left">
                                        <asp:Label ID="lblCPUser" runat="server" Text="User"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <telerik:RadTextBox ID="txtCPUser" runat="server" SkinID="DentaSoft_Max_Text">
                                        </telerik:RadTextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCPUser"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td align="left">
                                        <asp:Label ID="lblCPPassword" runat="server" Text="Password"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <telerik:RadTextBox ID="txtCPPassword" runat="server" SkinID="DentaSoft_Max_Text"
                                            TextMode="Password">
                                        </telerik:RadTextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtCPPassword"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>

                                    <td align="left">
                                        <asp:Label ID="lblCPRememberME" runat="server" Text="Remember Me!"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:CheckBox ID="chkCPRememberME" runat="server" />
                                    </td>

                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td>
                                        <%--<asp:LinkButton ID="LinkButton1" runat="server" Text="Create Organization"
                                        OnClick="lnkbtnCreateOrganization_OnClick" Visible="false"></asp:LinkButton>--%>
                                    </td>
                                    <td align="right">
                                        <asp:Button ID="btnCPUserLogin" runat="server" Text="Login" CssClass="Button" ValidationGroup="SavingValidation"
                                            BorderStyle="Solid" BorderWidth="1px" OnClick="btnUserLogin_Click" Font-Italic="false"
                                            ForeColor="Black" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td colspan="2">
                                        <telerik:RadCaptcha ID="CPcaptchaLogin" Skin="Vista" runat="server" ValidationGroup="SavingValidation"
                                            CaptchaImage-Height="31" Height="100px" Display="Static">
                                        </telerik:RadCaptcha>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlCPUserCompanyOUSelection" runat="server" Visible="false">
                            <table border="0">
                                <tr>
                                    <td style="height: 100px; width: 420px;">&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td style="width: 300px;">&nbsp;
                                    </td>
                                </tr>
                                <asp:Panel ID="pnlCPCompany" runat="server">
                                    <tr>
                                        <td>&nbsp;
                                        </td>
                                        <td align="left">
                                            <asp:Label ID="lblCPCompany" runat="server" Text="Company"></asp:Label>
                                        </td>
                                        <td align="right">
                                            <telerik:RadComboBox ID="cmbCPCompany" runat="server" SkinID="DentaSoft_Max_Combo"
                                                AutoPostBack="true" OnSelectedIndexChanged="cmbCPCompany_SelectedIndexChanged">
                                                <ItemTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Company")%>' Width="200px"></asp:Label>
                                                            </td>
                                                            <td style="display: none;">
                                                                <asp:Label ID="lblCalendarID" runat="server" Text='<%# Eval("CalendarID")%>' Visible="false"></asp:Label>
                                                                <asp:Label ID="lblCalendar" runat="server" Text='<%# Eval("Calendar")%>' Visible="false"></asp:Label>
                                                                <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                                    Visible="false"></asp:Label>
                                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                </asp:Panel>
                                <asp:Panel ID="pnlCPFinancialYear" runat="server">
                                    <tr>
                                        <td>&nbsp;
                                        </td>
                                        <td align="left">
                                            <asp:Label ID="lblCPFinancialYear" runat="server" Text="Financial year"></asp:Label>
                                        </td>
                                        <td align="right">
                                            <telerik:RadComboBox ID="cmbCPFinancialYear" runat="server" SkinID="DentaSoft_Max_Combo"
                                                AccessibilityMode="true">
                                            </telerik:RadComboBox>
                                            <asp:RequiredFieldValidator ID="rqfvCPFinancialYear" runat="server" ControlToValidate="cmbCPFinancialYear"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </asp:Panel>
                                <asp:Panel ID="pnlCPLanguage" runat="server" Visible="false">
                                    <tr>
                                        <td></td>
                                        <td align="left">
                                            <asp:Label ID="lblCPLanguage" runat="server" Text="Language"></asp:Label>
                                        </td>
                                        <td align="right">
                                            <telerik:RadComboBox ID="cmbCPLanguage" runat="server" SkinID="DentaSoft_Max_Combo">
                                            </telerik:RadComboBox>
                                            <asp:RequiredFieldValidator ID="rqfvCPLanguage" runat="server" ControlToValidate="cmbCPLanguage"
                                                Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </asp:Panel>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                    <td align="right" colspan="2">
                                        <asp:Button ID="btnCPBack" runat="server" Text="Back" CssClass="Button" TabIndex="4"
                                            BorderStyle="Solid" BorderWidth="1px" OnClick="btnBackToLogin_Click" Font-Italic="false"
                                            ForeColor="Black" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btnCPUserRoleTypeLogin" runat="server" Text="Login" CssClass="Button"
                                        ValidationGroup="SavingValidation" BorderStyle="Solid" BorderWidth="1px" OnClick="btnUserRoleTypeLogin_Click"
                                        Font-Italic="false" ForeColor="Black" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlCompanyLogin" runat="server" Visible="false">
            <table align="center" style="width: 100%; height: 750px; background-image: url('Image/Login.JPG'); background-position: center; background-repeat: no-repeat; padding: 5px 5px 5px 5px;"
                border="0">
                <tr>
                    <td style="width: 99%; height: 100%;" align="center" valign="top">
                        <asp:Panel ID="pnlUserSelection" runat="server" Visible="false">
                            <table border="0">
                                <tr>
                                    <td style="height: 200px; width: 550px;">&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td style="width: 300px;">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td align="left" >
                                        <asp:Label ID="lblUserID" runat="server" Text="User" SkinID="RequiredField"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <telerik:RadTextBox ID="txtUser" runat="server" SkinID="DentaSoft_Max_Text" TabIndex="1">
                                        </telerik:RadTextBox>
                                        <asp:RequiredFieldValidator ID="rqfvUser" runat="server" ControlToValidate="txtUser"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation1"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td align="left">
                                        <asp:Label ID="lblPassword" runat="server" Text="Password" SkinID="RequiredField"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <telerik:RadTextBox ID="txtPassword" runat="server" SkinID="DentaSoft_Max_Text" Text="a"
                                            TextMode="Password" TabIndex="2">
                                        </telerik:RadTextBox>
                                        <asp:RequiredFieldValidator ID="rqfvPassword" runat="server" ControlToValidate="txtPassword"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation1"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td align="left">
                                        <asp:Label ID="lblRememberDetail" runat="server" Text="Remember Me!" ></asp:Label>
                                    </td>

                                    <td align="left">
                                        <asp:CheckBox ID="chkRememberME" runat="server" TabIndex="3" />
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                       <asp:LinkButton ID="lnkbtnAdmin_MUser_ForgotPassword" OnClick="lnkbtnAdmin_MUser_ForgotPassword_Click" runat="server" Text="Forgot Password" TabIndex="4"
                                           CssClass="Operation_Button" />
                                    </td>


                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                   
                                    <td></td>
                                    <td>
                                        <asp:LinkButton ID="lnkbtnCreateOrganization" runat="server" Text="Create Organization"
                                            TabIndex="4" OnClick="lnkbtnCreateOrganization_OnClick" Visible="false"></asp:LinkButton>
                                    </td>
                                    <td align="left" style="height: 50px;">
                                        <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="btn_Exit" Style=" width: 100px;margin-right: 37px;"
                                            OnClientClick="ExitApplication();" OnKeyDown="ExitApplication1();"
                                            TabIndex="6" />
                                        <asp:Button ID="btnUserLogin" runat="server" Text="Login" Style="width: 100px;" CssClass="btn_Login" ValidationGroup="SavingValidation1"
                                            TabIndex="5" OnClick="btnUserLogin_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td colspan="2">
                                        <telerik:RadCaptcha ID="captchaLogin" Skin="Vista" runat="server" ValidationGroup="SavingValidation"
                                            TabIndex="7" CaptchaImage-Height="31" Height="100px" Display="Static">
                                        </telerik:RadCaptcha>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlUserRoleTypeSelection" runat="server" Visible="false">
                            <table border="0">
                                <tr>
                                    <td style="height: 200px; width: 550px;">&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td style="width: 300px;">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td align="right">
                                        <asp:Label ID="lblUserRoleType" runat="server" Text="Role Type" SkinID="RequiredField"  ></asp:Label>
                                    </td>
                                    <td align="right">
                                        <telerik:RadComboBox ID="cmbUserRoleType" runat="server" SkinID="DentaSoft_Max_Combo">
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rqfvUserRoleType" runat="server" ControlToValidate="cmbUserRoleType"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td style="height: 15px;"></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td align="center"   style="height: 50px;">
                                        <asp:Button ID="btnBackToLogin" runat="server" Text="Back" CssClass="btn_Exit" Style=" width: 100px;margin-right: 37px;" TabIndex="4"
                                             OnClick="btnBackToLogin_Click" />
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btnRoleTypeLogin" runat="server" Text="Next" Style="width: 100px;" CssClass="btn_Login" ValidationGroup="SavingValidation"
                                          OnClick="btnRoleTypeLogin_Click" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlUserCompanyOUSelection" runat="server" Visible="false">
                            <table border="0">
                                <tr>
                                    <td style="height: 200px; width: 550px;">&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td style="width: 300px;">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td align="right">
                                        <asp:Label ID="lblOrganization" runat="server" Text="Organization" SkinID="RequiredField"></asp:Label>
                                    </td>
                                    <td align="right">
                                        <telerik:RadComboBox ID="cmbOrganization" Enabled="false" runat="server" SkinID="DentaSoft_Max_Combo">
                                        </telerik:RadComboBox>
                                    </td>
                                </tr>
                                <asp:Panel ID="pnlCompany" runat="server">
                                    <tr>
                                        <td>&nbsp;
                                        </td>
                                        <td align="right">
                                            <asp:Label ID="lblCompany" runat="server" Text="Company" SkinID="RequiredField" ></asp:Label>
                                        </td>
                                        <td align="right">
                                            <telerik:RadComboBox ID="cmbCompany" runat="server" SkinID="DentaSoft_Max_Combo"
                                                AutoPostBack="true" OnSelectedIndexChanged="cmbCompany_SelectedIndexChanged">
                                            </telerik:RadComboBox>
                                            <asp:RequiredFieldValidator ID="rqfvCompany" runat="server" ControlToValidate="cmbCompany"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </asp:Panel>
                                <asp:Panel ID="pnlOrganizationUnit" runat="server">
                                    <tr>
                                        <td>&nbsp;
                                        </td>
                                        <td align="right">
                                            <asp:Label ID="lblOrganizationUnit" runat="server" Text="Organization Unit" SkinID="RequiredField" ></asp:Label>
                                        </td>
                                        <td align="right">
                                            <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="DentaSoft_Max_Combo"
                                                AutoPostBack="true" OnSelectedIndexChanged="cmbOrganizationUnit_SelectedIndexChanged">
                                            </telerik:RadComboBox>
                                            <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="cmbOrganizationUnit"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </asp:Panel>
                                <asp:Panel ID="pnlFinancialYear" runat="server">
                                    <tr>
                                        <td>&nbsp;
                                        </td>
                                        <td align="right">
                                            <asp:Label ID="lblFinancialYear" runat="server" Text="Financial year" SkinID="RequiredField" ></asp:Label>
                                        </td>
                                        <td align="right">
                                            <telerik:RadComboBox ID="cmbFinancialYear" runat="server" SkinID="DentaSoft_Max_Combo"
                                                AccessibilityMode="true">
                                            </telerik:RadComboBox>
                                            <asp:RequiredFieldValidator ID="rqfvFinancialYear" runat="server" ControlToValidate="cmbFinancialYear"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </asp:Panel>
                                <asp:Panel ID="pnlLanguage" runat="server">
                                    <tr>
                                        <td></td>
                                        <td align="right">
                                            <asp:Label ID="lblLanguage" runat="server" Text="Language" SkinID="RequiredField" ></asp:Label>
                                        </td>
                                        <td align="right">
                                            <telerik:RadComboBox ID="cmbLanguage" runat="server" SkinID="DentaSoft_Max_Combo">
                                            </telerik:RadComboBox>
                                            <asp:RequiredFieldValidator ID="rqfvLanguage" runat="server" ControlToValidate="cmbLanguage"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </asp:Panel>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                    <td>&nbsp;
                                    </td>
                                    <td align="center"   style="height: 50px;">
                                        <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn_Exit" Style=" width: 100px;margin-right: 37px;" TabIndex="4"
                                              OnClick="btnBack_Click"  
                                              />
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btnUserRoleTypeLogin" runat="server" Text="Next" Style="width: 100px;" CssClass="btn_Login"
                                        ValidationGroup="SavingValidation"   OnClick="btnUserRoleTypeLogin_Click" />                                          
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </asp:Panel>

        <asp:Panel ID="pnlChangePassword" runat="server">
            <telerik:RadToolTip ID="tltpChangePassword" Position="Center" Animation="Resize" runat="server" Modal="true"
                IsClientID="true" ManualClose="true" Skin="Web20" Width="560px" Height="350px"
                ShowEvent="FromCode" ContentScrolling="Auto">
                <table class="PanelTable" border="0" width="100%">
                    <tr>
                        <td>
                            <asp:Label ID="lblPGH" runat="server" SkinID="lblMessage" Style="font-size: large;" Text="Password Guidelines:"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPG1" runat="server" SkinID="lblMessage" Style="font-size: 14px;" Text="1. Password must be minimum 8 characters long"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPG2" runat="server" SkinID="lblMessage" Style="font-size: 14px;" Text="2. Password must contain at least one uppercase character"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPG3" runat="server" SkinID="lblMessage" Style="font-size: 14px;" Text="3. Password must contain a combination of alpha, numeric and special characters"></asp:Label>
                        </td>
                    </tr>
                </table>
                <br />
                <table class="PanelTable" border="0" width="100%">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_2"></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Style="font-size: large;" Text="Please change your password as you are logging in for the first time."></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOldPassword" runat="server" Text="Old Password"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOldPassword" runat="server" SkinID="Pages_Text_Mid" TabIndex="1"
                                MaxLength="20" TextMode="Password">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvOldPassword" runat="server" ControlToValidate="txtOldPassword" Enabled="false" Visible="false"
                                Display="None" SetFocusOnError="True" ValidationGroup="ChangePasswordValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblNewPassword" runat="server" Text="New Password"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNewPassword" runat="server" TextMode="Password" SkinID="Pages_Text_Mid"
                                TabIndex="2" MaxLength="20">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvNewPassword" runat="server" ControlToValidate="txtNewPassword" Enabled="false" Visible="false"
                                Display="None" SetFocusOnError="True" ValidationGroup="ChangePasswordValidation"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revNewPassword" runat="server" ControlToValidate="txtNewPassword"
                                ValidationExpression="^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"
                                ValidationGroup="ChangePasswordValidation"></asp:RegularExpressionValidator>
                        </td>
                        <%-- <td>
                            <asp:RegularExpressionValidator ID="revNewPassword" runat="server" ControlToValidate="txtNewPassword"
                                ValidationExpression="^.{8,}$"
                                ValidationGroup="SavingValidation"></asp:RegularExpressionValidator>
                        </td>--%>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRetypePassword" runat="server" Text="Confirm Password"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtRetypePassword" runat="server" SkinID="Pages_Text_Mid"
                                TabIndex="3" TextMode="Password" MaxLength="20">
                            </telerik:RadTextBox>
                            <asp:CompareValidator ID="comvRetypePassword" runat="server" ControlToCompare="txtNewPassword"
                                ControlToValidate="txtRetypePassword" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Display="None"></asp:CompareValidator>
                            <asp:RequiredFieldValidator ID="rqfvRetypePassword" runat="server" ControlToValidate="txtRetypePassword" Enabled="false" Visible="false"
                                Display="None" SetFocusOnError="True" ValidationGroup="ChangePasswordValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Button ID="btnClose" runat="server" Text="Close" TabIndex="5" CssClass="Button"
                                CausesValidation="false" BorderStyle="Solid" BorderWidth="1px" Font-Italic="false"
                                ForeColor="Black" OnClientClick="CloseForm()" />
                            <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" CssClass="Button"
                                ValidationGroup="ChangePasswordValidation" TabIndex="4" BorderStyle="Solid" BorderWidth="1px"
                                Font-Italic="false" ForeColor="Black" OnClick="btnChangePassword_Click" />
                        </td>
                    </tr>
                </table>
            </telerik:RadToolTip>
        </asp:Panel>

        <asp:Panel ID="pnlMessage" runat="server">
            <table border="0">
                <tr>
                    <td style="width: 300px;"></td>
                    <td align="right" height="100px">
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            ShowSummary="false" ShowMessageBox="true" DisplayMode="List" />

                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="SavingValidation1"
                            ShowSummary="false" ShowMessageBox="true" DisplayMode="List" />


                        <asp:ValidationSummary ID="vSummaryChangePassword" runat="server" ValidationGroup="ChangePasswordValidation"
                            ShowSummary="false" ShowMessageBox="true" DisplayMode="List" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfMsg1" runat="server" />
    </form>
</body>
</html>
