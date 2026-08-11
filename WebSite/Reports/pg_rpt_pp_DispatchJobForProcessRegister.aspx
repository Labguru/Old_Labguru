<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_DispatchJobForProcessRegister.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_DispatchJobForProcessRegister" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:radscriptblock id="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:radscriptblock>
</head>
<body>
    <form id="frmDispatchJobForProcessRegister" runat="server" defaultbutton="btnrdwinClose">
    <telerik:radscriptmanager id="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:radscriptmanager>
    <telerik:radajaxloadingpanel id="RadAjaxLoadingPanel1" runat="server" issticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:radajaxloadingpanel>
    <telerik:radajaxmanager id="ajxmngr" runat="server" enablepageheadupdate="false"
        onajaxrequest="ajxmngr_AjaxRequest" clientevents-onrequeststart="centerLoadingPanel"
        clientevents-onresponseend="OnResponseEnd" defaultloadingpanelid="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDispatchJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDispatchJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCourierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCourierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCourierDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCourierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDeliveryBoyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReceivingGroupSuppCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingGroupSuppCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReceivingGroupSupp" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReceivingGroupSupp" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReceivingMode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDispatchJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:radajaxmanager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                    Text="DISPATCH JOB FOR PROCESS REGISTER"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlDispatchJob" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:radtextbox skinid="Pages_Text_Mid" id="txtOrganizationUnitCode" runat="server"
                                autopostback="true" ontextchanged="txtOrganizationunitcode_TextChanged" tabindex="1"
                                autocompletetype="Disabled">
                            </telerik:radtextbox>
                            <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:radtextbox id="txtOrganizationUnit" runat="server" skinid="Pages_Text_ReadOnly"
                                tabindex="-1">
                            </telerik:radtextbox>
                            <asp:HiddenField ID="hdfOrganizationUnit" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblReceivingGroupSupp" runat="server" Text="Recv. grp. supp."></asp:Label>
                        </td>
                        <td>
                            <telerik:radtextbox skinid="Pages_Text_Mid" id="txtReceivingGroupSuppCode" runat="server"
                                autopostback="true" tabindex="3" autocompletetype="Disabled" ontextchanged="txtReceivingGroupSuppCode_TextChanged">
                            </telerik:radtextbox>
                            <asp:ImageButton ID="imgbtnReceivingGroupSupp" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnReceivingGroupSupp_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:radtextbox id="txtReceivingGroupSupp" runat="server" skinid="Pages_Text_ReadOnly"
                                tabindex="-1">
                            </telerik:radtextbox>
                            <asp:HiddenField ID="hdfReceivingGroupSupp" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblDispatchMode" runat="server" Text="Dispatch mode"></asp:Label>
                        </td>
                        <td>
                            <telerik:radcombobox skinid="Pages_Combo" id="cmbReceivingMode" runat="server" autopostback="true"
                                onselectedindexchanged="cmbReceivingMode_SelectedIndexChanged" tabindex="2">
                            </telerik:radcombobox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDeliveryBoyCode" runat="server" Text="Delivery person"></asp:Label>
                        </td>
                        <td>
                            <telerik:radtextbox skinid="Pages_Text_Mid" id="txtDeliveryBoyCode" runat="server"
                                enabled="false" autopostback="True" autocompletetype="Disabled" ontextchanged="txtDeliveryBoyCode_TextChanged"
                                tabindex="5">
                            </telerik:radtextbox>
                            <asp:ImageButton ID="imgbtnEmployeeCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnEmployeeCode_Click" Enabled="false" TabIndex="-1" />
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:radtextbox skinid="Pages_Text_ReadOnly" id="txtDeliveryBoyDescription" runat="server"
                                tabindex="-1">
                            </telerik:radtextbox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCourierCode" runat="server" Text="Courier"></asp:Label>
                        </td>
                        <td>
                            <telerik:radtextbox id="txtCourierCode" runat="server" skinid="Pages_Text_Mid" autopostback="true"
                                enabled="false" ontextchanged="txtCourierCode_TextChanged" tabindex="4">
                            </telerik:radtextbox>
                            <asp:ImageButton ID="imgbtnCourierCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnCourierCode_Click" TabIndex="-1" Enabled="false" />
                        </td>
                        <td colspan="2">
                            <telerik:radtextbox id="txtCourierDescription" runat="server" skinid="Pages_Text_ReadOnly"
                                tabindex="-1">
                            </telerik:radtextbox>
                            <asp:HiddenField ID="hdfCourierID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblTrackingNo" runat="server" Text="Tracking no."></asp:Label>
                        </td>
                        <td>
                            <telerik:radtextbox skinid="Pages_Text_Mid" id="txtTrackingNo" runat="server" tabindex="6">
                            </telerik:radtextbox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblGroupby" runat="server" Text="Group by"></asp:Label>
                        </td>
                        <td>
                            <telerik:radcombobox skinid="Pages_Combo" id="cmbGroupBy" runat="server" autopostback="true"
                                onselectedindexchanged="cmbGroupBy_SelectedIndexChanged" tabindex="7">
                            </telerik:radcombobox>
                        </td>
                        <td>
                            <asp:Label ID="lblOrderBy" runat="server" Text="Order by"></asp:Label>
                        </td>
                        <td>
                            <telerik:radcombobox skinid="Pages_Combo" id="cmbOrderBy" runat="server" tabindex="8">
                            </telerik:radcombobox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                Text="Duration" TextAlign="Right" OnCheckedChanged="optDurationOption_CheckedChanged"
                                TabIndex="9" />
                        </td>
                        <td>
                            <telerik:radcombobox skinid="Pages_Combo" id="cmbDuration" runat="server" tabindex="10"
                                onselectedindexchanged="cmbDuration_SelectedIndexChanged" autopostback="true">
                            </telerik:radcombobox>
                        </td>
                        <td>
                            <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                Text="Custom range" TextAlign="Right" OnCheckedChanged="optDurationOption_CheckedChanged"
                                TabIndex="11" />
                        </td>
                        <td>
                            <telerik:raddatepicker id="dtpStartingDate" runat="server" skinid="PAGES_DTP" tabindex="11">
                            </telerik:raddatepicker>
                        </td>
                        <td>
                            <asp:Label ID="lblAND" runat="server" Text="And"></asp:Label>
                        </td>
                        <td>
                            <telerik:raddatepicker id="dtpEndingDate" runat="server" skinid="PAGES_DTP" tabindex="12">
                            </telerik:raddatepicker>
                            <%--  <asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpEndingDate"
                                ControlToCompare="dtpStartingDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Operator="GreaterThan"></asp:CompareValidator>--%>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        ValidationGroup="SavingValidation" OnClick="btnPrint_Click" Width="45px" CommandName="Print"
                        TabIndex="14" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="15" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:radwindowmanager id="rdwinOpen" runat="server" onclientclose="Close_Search_Component_Window"
        onclientshow="ClientShow" initialbehaviors="Maximize" behaviors="None" modal="true"
        destroyonclose="true" visiblestatusbar="false" skin="Vista">
    </telerik:radwindowmanager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <%--<asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
    </asp:Panel>
    </form>
</body>
</html>
