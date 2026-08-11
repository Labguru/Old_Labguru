<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MCustomer_Change_Login_Type.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MCustomer_Change_Login" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMCustomerChangeLoginType" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="cmbCompanyCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlheader" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <%----------------------------------ajax ends here----------------------------------------------------%>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="CHANGE COMPANY-FY CALENDAR"
                    SkinID="ScreenInformation" class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <%--tabs start here--%>
    <div class="Control_Holder">
        <asp:Panel ID="pnlheader" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <div class="Control_Holder_Head">
                            <table class="PanelTable" border="0">
                                <tr>
                                    <%--<td class="TD1">
                                    </td>
                                    <td class="TD3">
                                    </td>
                                    <td class="TD2">
                                    </td>
                                    <td class="TD4">
                                    </td>
                                    <td class="TD5">
                                    </td>
                                    <td class="TD1">
                                    </td>--%>
                                    <td class="TD1">
                                    </td>
                                    <td class="TD2">
                                    </td>
                                    <td class="TD3">
                                    </td>
                                    <td class="TD4">
                                    </td>
                                    <td class="TD5">
                                    </td>
                                    <td class="TD6">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadComboBox ID="cmbCompanyCustomer" runat="server" SkinID="Pages_Combo"
                                            DropDownWidth="220px" HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbCompanyCustomer_SelectedIndexChanged">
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
                                        <asp:RequiredFieldValidator ID="rqfvCompanyCustomer" runat="server" ControlToValidate="cmbCompanyCustomer"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFinancialYear" runat="server" Text="Financial year"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadComboBox ID="cmbFinancialYear" runat="server" SkinID="Pages_Combo" AccessibilityMode="true"
                                            DropDownWidth="220px" HighlightTemplatedItems="true">
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rqfvFinancialYear" runat="server" ControlToValidate="cmbFinancialYear"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <%--------------------------------------------------new section------------------------------------%>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <%----------------------------------------------navigation---------------------------------------------%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="Operation_Button" Width="45px"
                        TabIndex="36" OnClick="btnGo_Click" ValidationGroup="SavingValidation" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <%---------------------------------------------pnlMessage------------------------------------------------------%>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <%-------------------------------------------------------tootip --------------------------------------%>
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
        runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
        Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
        <table class="PanelTable">
            <tr>
                <td class="TD1" align="right">
                </td>
                <td class="TD2">
                </td>
                <td class="TD3" align="right">
                </td>
                <td class="TD4">
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td>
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
        </table>
    </telerik:RadToolTip>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Customer Information"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <%-- --------------------------------------------tool tip ends-----------------------------------------------------------------------------------%>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true" DestroyOnClose="true"
        VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
