<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MSmsTemplate.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MSmsTemplate" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmSMSTemplate" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SMS TEMPLATE" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="img1" runat="server" />
                    <asp:HyperLink ID="HyperLink1" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%--<div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Sms Template" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> --%>
        <table class="PanelTable" border="0">
            <tr>
                <td class="TD1">
                </td>
                <td class="TD3">
                </td>
                <td class="TD4">
                </td>
                <td class="TD5">
                </td>
                <td class="TD6">
                </td>
                <td class="TD1">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblSmsCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Pages_Text_Mid" TabIndex="1">
                    </telerik:RadTextBox><asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                        TabIndex="-1" />
                    <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                        Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                </td>
                <td colspan="2">
                    <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Pages_Text" TabIndex="2">
                    </telerik:RadTextBox>
                    <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                        Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblSMSEvent" runat="server" Text="SMS event"></asp:Label>
                </td>
                <td colspan="2">
                    <telerik:RadComboBox ID="cmdSmsEvent" runat="server" SkinID="Pages_Combo" DataSourceID="SqlDataSource1"
                        DataTextField="Description" DataValueField="SMSEventID" TabIndex="3">
                    </telerik:RadComboBox>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblSpecialText" runat="server" Text="Special Text"></asp:Label>
                </td>
                <td colspan="2">
                    <telerik:RadComboBox ID="cmbSpecialText" runat="server" SkinID="Pages_Combo" TabIndex="4">
                    </telerik:RadComboBox>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td valign="top">
                    <asp:Label ID="lblSMS" runat="server" Text="SMS Text"></asp:Label>
                </td>
                <td colspan="3">
                    <telerik:RadTextBox ID="txtsms" runat="server" SkinID="Pages_Text_Remark" TabIndex="5">
                    </telerik:RadTextBox>
                </td>
            </tr>
        </table>
        <%--</div>
            </div>--%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" TabIndex="12"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="13">
                            <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                        </telerik:RadNumericTextBox>
                        <%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" TabIndex="14"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="15"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="6" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="7" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="8" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="9" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="10" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="11" />
                    </asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
        </div>
    </telerik:RadAjaxPanel>
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
        runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
        Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
        <table class="PanelTable">
            <tr>
                <td style="width: 20%">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td style="width: 35%">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text="SMS TEMPLATE"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>--%>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:DENTASOFTConnectionString %>"
        SelectCommand="select [SMSEventID], [description] from [dbo].[Auto_Smsevent] order by [SMSEventID]">
    </asp:SqlDataSource>
    </form>
</body>
</html>
