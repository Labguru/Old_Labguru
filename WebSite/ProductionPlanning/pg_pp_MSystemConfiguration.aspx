<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MSystemConfiguration.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MSystemConfiguration" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Confirmation() {
                return confirm("Are you sure you want to process?");
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmSystemconfiguration" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0" OutputCompression="AutoDetect">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCompanyWiseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdTabSysConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdMultipageSysConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdMultipageSysConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCompanyWiseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdTabSysConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdMultipageSysConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCompanyWiseInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdTabSysConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdMultipageSysConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtVSPhaseCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtVSPhaseCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtVSPhase" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfVSPhaseID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnVSPhase">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtVSPhaseCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtVSPhase" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfVSPhaseID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCSPhaseCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCSPhaseCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCSPhase" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCSPhaseID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCSPhase">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCSPhaseCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCSPhase" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCSPhaseID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmailAddress">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmailAddress" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPassword" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProcessCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProcessCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtLocationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLocationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfLocationID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnLocationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLocationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfLocationID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnCoverLetter">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnCoverLetter" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmailID">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmailID" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtEmailAddress">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmailAddress" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtNewEmailID">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNewEmailID" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtEmailIDAligners">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmailIDAligners" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnViewErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpImportErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpImportErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpImportErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SYSTEM CONFIGURATION" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <telerik:RadTabStrip ID="rdTabSysConfig" runat="server" MultiPageID="rdMultipageSysConfig"
                    SelectedIndex="0" SkinID="Pages_RadTabStrip_Mid">
                    <Tabs>
                        <telerik:RadTab Text="Organization" Selected="true" PageViewID="pgvOrganizationInfo">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Company Wise Info" PageViewID="pgvCompanyWiseInfo">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Organization Unit Wise Info" PageViewID="pgvOrganizationUnitWiseInfo">
                        </telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="rdMultipageSysConfig" runat="server" Height="1100px" Width="90%" iSkinID="Pages_MultiPage">
                    <telerik:RadPageView ID="pgvOrganizationInfo" runat="server" Selected="true">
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
                                <td valign="top">
                                    <asp:Label ID="lblSessionTimeOut" runat="server" Text="Session timeout"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtSessionTimeout" EnabledStyle-HorizontalAlign="Right"
                                        SkinID="Pages_Text_Mid" runat="server" MinValue="15" MaxValue="360">
                                    </telerik:RadNumericTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top">
                                    <asp:Label ID="lblFeedbackEmailText" runat="server" Text="Email content for feedback"></asp:Label>
                                </td>
                                <td colspan="5">
                                    <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtFeedbackEmailText" runat="server"
                                        TabIndex="2" Rows="5">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                        </table>
                        <asp:Panel ID="pnlEmailAddressConfiguration" runat="server" Style="display: none">
                            <div class="Control_Holder_Head">
                                <h3 class="trigger">
                                    <a>
                                        <asp:Label ID="Label1" runat="server" Text="Email Address Configuration" SkinID="SectionHeaderLabel"
                                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                                <div class="Control_Holder">
                                </div>
                            </div>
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
                                        <asp:Label ID="lblEmailAddress" runat="server" Text="Email address"></asp:Label>
                                    </td>
                                    <td colspan="2">
                                        <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtEmailAddress" runat="server" TabIndex="5"
                                            AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtEmailAddress_TextChanged">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPassword" runat="server" TabIndex="6"
                                            AutoCompleteType="Disabled">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5">
                                        <asp:Label ID="lblEmailNote" SkinID="No_Skin" runat="server" Text="This email address will be used for customer feedback."
                                            Font-Size="13px" ForeColor="BlueViolet" Font-Names="Tahoma"></asp:Label>
                                    </td>
                                </tr>
                                <%--<tr>
                                    <td>
                                        <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm password"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtConfirmPassword" runat="server"
                                            TextMode="Password" TabIndex="7" AutoCompleteType="Disabled">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>--%>
                            </table>
                        </asp:Panel>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvCompanyWiseInfo" runat="server" Selected="false">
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
                                <td valign="top">
                                    <asp:Label ID="lblReportTextInvoiceMessage" runat="server" Text="Invoice message"></asp:Label>
                                </td>
                                <td colspan="5">
                                    <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtReportTextInvoiceMessage" runat="server"
                                        TabIndex="1" Rows="6">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top">
                                    <asp:Label ID="lblReportTextChallanMessage" runat="server" Text="Challan message"></asp:Label>
                                </td>
                                <td colspan="5">
                                    <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtReportTextChallanMessage" runat="server"
                                        TabIndex="2" Rows="6">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                        </table>
                        <asp:Panel ID="pnlCompanyLinkDetail" runat="server">
                            <div class="Control_Holder_Head">
                                <h3 class="trigger">
                                    <a>
                                        <asp:Label ID="lblHeader_Head2" runat="server" Text="Phase Configuration" SkinID="SectionHeaderLabel"
                                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                                <div class="Control_Holder">
                                </div>
                            </div>
                            <table class="PanelTable" border="0">
                                <tr>
                                    <td class="TD1"></td>
                                    <td class="TD2"></td>
                                    <td class="TD2"></td>
                                    <td class="TD4"></td>
                                    <td class="TD5"></td>
                                    <td class="TD6"></td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:Label ID="lblVSPhaseCode" runat="server" Text="Use this phase for generating voucher searching list"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtVSPhaseCode" runat="server" AutoPostBack="true"
                                            OnTextChanged="txtVSPhaseCode_TextChanged" TabIndex="3" AutoCompleteType="Disabled">
                                        </telerik:RadTextBox>
                                        <asp:ImageButton ID="imgbtnVSPhase" runat="server" ImageUrl="../Image/Component_Search.png"
                                            OnClick="imgbtnVSPhase_Click" TabIndex="-1" />
                                    </td>
                                    <td colspan="2">
                                        <telerik:RadTextBox ID="txtVSPhase" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1"
                                            AutoCompleteType="Disabled">
                                        </telerik:RadTextBox>
                                        <asp:HiddenField ID="hdfVSPhaseID" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:Label ID="lblCSPhase" runat="server" Text="Use this phase for generating customer statement"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCSPhaseCode" runat="server" AutoPostBack="true"
                                            OnTextChanged="txtCSPhaseCode_TextChanged" TabIndex="4" AutoCompleteType="Disabled">
                                        </telerik:RadTextBox>
                                        <asp:ImageButton ID="imgbtnCSPhase" runat="server" ImageUrl="../Image/Component_Search.png"
                                            OnClick="imgbtnCSPhase_Click" TabIndex="-1" />
                                    </td>
                                    <td colspan="2">
                                        <telerik:RadTextBox ID="txtCSPhase" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1"
                                            AutoCompleteType="Disabled">
                                        </telerik:RadTextBox>
                                        <asp:HiddenField ID="hdfCSPhaseID" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlCompanyEmailConfiguration" runat="server" Style="display: none;">
                            <div class="Control_Holder_Head">
                                <h3 class="trigger">
                                    <a>
                                        <asp:Label ID="lblCompanyEmailConfiguration" runat="server" Text="Email Address Configuration"
                                            SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                                <div class="Control_Holder">
                                </div>
                            </div>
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
                                        <asp:Label ID="lblCompanyEmailID" runat="server" Text="Email address"></asp:Label>
                                    </td>
                                    <td colspan="2">
                                        <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCompanyEmailID" runat="server"
                                            TabIndex="5" AutoCompleteType="Disabled">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCompanyPassword" runat="server" Text="Password"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCompanyPassword" runat="server"
                                            TabIndex="6" AutoCompleteType="Disabled">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                    <td>
                                        <asp:CheckBox ID="chkStopSMS" runat="server" Text="Stop SMS Services"></asp:CheckBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvOrganizationUnitWiseInfo" runat="server">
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
                                    <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Organization unit"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                        AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" TabIndex="1"
                                        AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                    <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                                </td>
                                <td>
                                    <asp:Button ID="btnCoverLetter" TabIndex="-1" runat="server" CssClass="Operation_Button"
                                        Width="150px" CommandName="Save" OnClick="btnCoverLetter_Click" Text="Print Cover Letter"></asp:Button>
                                </td>
                                  <td>
                                   
                                       <asp:Button ID="btnExportPL" TabIndex="-1" runat="server" CssClass="Operation_Button"
                                        Width="80px" CommandName="Search" OnClick="btnExportPL_Click" Text="PL"   ImageUrl="../Image/download.jpg"></asp:Button>
                                </td>
                                <td>
                                    <asp:Label ID="lblLocalTeethNoSystem" runat="server" Visible="false" Text="Local teeth no. sys."></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo_Mid" ID="cmbLocalTeethNoSystem" Visible="false"
                                        runat="server">
                                    </telerik:RadComboBox>
                                </td>

                            </tr>
                            <tr>
                                <td valign="top">
                                    <asp:Label ID="lblBillingDetail" runat="server" Text="Billing detail"></asp:Label>
                                </td>
                                <td colspan="5">
                                    <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtBillingDetail" runat="server"
                                        TabIndex="2">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top">
                                    <asp:Label ID="lblCustomerMessage" runat="server" Text="Customer message"></asp:Label>
                                </td>
                                <td colspan="5">
                                    <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtCustomerMessage" runat="server"
                                        TabIndex="3">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblDocumentClassCode" runat="server" Text="Document template"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbDocument" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbDocument_SelectedIndexChanged"
                                        SkinID="Pages_Combo" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                        DropDownWidth="700px" TabIndex="4">
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="width: 100px; text-align: left;">
                                                        <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                    </td>
                                                    <td style="width: 250px; text-align: left;">
                                                        <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td style="width: 100px; text-align: left;">
                                                        <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                    </td>
                                                    <td style="width: 250px; text-align: left;">
                                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblDocumentClass" runat="server" Text="Description"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtDocumentClass" runat="server" SkinID="Pages_Text_ReadOnly">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfDocumentClassID" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblAttribute" runat="server" Text="Attribute"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbAttribute" runat="server" TabIndex="5">
                                    </telerik:RadComboBox>
                                </td>
                            </tr>
                            <%--<tr>
                                <td>
                                    <br />
                                </td>
                            </tr>--%>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="Label14" runat="server" Text="Department InOut Process Details:" Style="font-weight: bold;"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblDepartmentCode" runat="server" Text="Department"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDepartmentCode" runat="server"
                                        AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtDepartmentCode_TextChanged"
                                        TabIndex="6">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnDepartmentCode_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtDepartment" runat="server"
                                        AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                                </td>
                                <td>
                                    <asp:CheckBox ID="ChkIsDeptFix" runat="server" Text="Is Department Fixed" TabIndex="7" />
                                </td>
                                <%-- <td>
                                    <asp:Label ID="Label8" runat="server" Text="Department IN Applicable"></asp:Label>
                                </td>--%>
                                <td>
                                    <asp:CheckBox ID="ChkisDeptApp" runat="server" TabIndex="8" Text="Department IN Applicable" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblProcessCode" runat="server" Text="Process"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtProcessCode" runat="server" AutoCompleteType="Disabled"
                                        AutoPostBack="true" OnTextChanged="txtProcessCode_TextChanged" TabIndex="9">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnProcessCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnProcessCode_Click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtProcess" runat="server" AutoCompleteType="Disabled"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfProcessID" runat="server" />
                                </td>
                                <td>
                                    <asp:CheckBox ID="ChkIsProcessFix" runat="server" Text="Is Process Fixed"  TabIndex="10"/>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkKeyBoard" runat="server" Text="Do Not Allow keyboard Input" TabIndex="11" />
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td colspan="2">
                                    <asp:Label ID="lblConfirmTimer" runat="server" Text="Process will Automatically confirmed in:"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtConfirmSecs" runat="server" MinValue="10" MaxValue="60"
                                        SkinID="Pages_Tiny_TextBox" IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="false"
                                        NumberFormat-DecimalDigits="0" NumberFormat-AllowRounding="false" NumberFormat-GroupSeparator=""
                                        NumberFormat-DecimalSeparator=" ">
                                    </telerik:RadNumericTextBox>
                                    &nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblSeconds" runat="server" Text="Second(s)"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text="Location"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadComboBox SkinID="Pages_Combo_Mid" ID="cmbLocation" runat="server" TabIndex="12">
                                    </telerik:RadComboBox>
                                </td>
                                <td></td>

                                <td style="display: none">
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtLocationCode" runat="server" AutoPostBack="true"
                                        TabIndex="8" OnTextChanged="txtLocationCode_TextChanged">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnLocation" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnLocation_click" TabIndex="-1" />
                                    <asp:HiddenField ID="hdfLocationID" runat="server" />
                                </td>
                                <td colspan="2" style="display: none">
                                    <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtLocation" runat="server"
                                        AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkSkipProcess" runat="server" Text="Skip Process Challan"  TabIndex="13"/>
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllDeptInCheck" runat="server" Text="All Departments In Compulsory" TabIndex="14" />
                                </td>

                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkIssueReceiveAtOnce" runat="server" Text="Process Issue-Receive At Once" TabIndex="15" />
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkCheckMTBTRedo" runat="server" Text="Don't Allow MT/BT Redo"  TabIndex="16"/>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkCheckFOBRate" runat="server" Text="FOB Rate Applicable (Trading)" TabIndex="17" />
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAutoProcessOut" runat="server" Text="Auto Process Out" TabIndex="18" />
                                </td>

                            </tr>
                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="Label15" runat="server" Text="Job Entry Details:" Style="font-weight: bold;"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowPastDateEntry" runat="server" Text="Don't Allow Past Date Entry" TabIndex="19"/>
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkAllowFutureDateEntry" runat="server" Text="Don't Allow Future Date Entry" TabIndex="20" />
                                </td>
                                 <td >
                                    <asp:CheckBox ID="chkAllowCustomerChange" runat="server" Text="Allow Customer Change" TabIndex="21"/>
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox ID="chkUnknownReason" runat="server" Text="Unknown Reason (Redo)" TabIndex="22" />
                                </td>
                            </tr>
                            <tr>
                            <td colspan="2">
                                    <asp:CheckBox ID="chkCommunicationInvolved" runat="server" Text="Communication Involved (Redo & Correction)" TabIndex="23"  />
                                </td>
                               <td>
                                   <asp:CheckBox ID="chkChargeMTBT" runat="server" Text="Charge MTBT Cases" TabIndex="24"  />
                               </td>
                            </tr>

                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="lbl2" runat="server" Style="font-weight: bold;" Text="SMTP Details for Sending Communication Emails:"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:Label ID="Label13" runat="server" Style="font-weight: bold;" Text="Credit and Collection Department Email ID and Phone No:"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:Label ID="Label19" runat="server" Style="font-weight: bold;" Text="SMTP Details for Sending Communication Aligners Emails:"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label ID="Label2" runat="server" Text="Email Address"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtNewEmailID" runat="server"
                                        TabIndex="24" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtNewEmailID_TextChanged">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:Label ID="Label11" runat="server" Text="Email ID"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text" ID="txtEmailID" runat="server"
                                        TabIndex="25" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtEmailID_TextChanged">
                                    </telerik:RadTextBox>
                                </td>

                                <td>
                                    <asp:Label ID="Label20" runat="server" Text="Email Address "></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtEmailIDAligners" runat="server"
                                        TabIndex="26" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtEmailIDAligners_TextChanged">
                                    </telerik:RadTextBox>
                                </td>

                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label4" runat="server" Text="Password"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtNewPassword" runat="server"
                                        TabIndex="27" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:Label ID="Label12" runat="server" Text="Phone No."></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text" ID="txtPhoneNo" runat="server"
                                        TabIndex="28" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                                 <td>
                                    <asp:Label ID="Label21" runat="server" Text="Password"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPasswordAligners" runat="server"
                                        TabIndex="29" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>

                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label5" runat="server" Text="Sender Name"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtSenderName" runat="server"
                                        TabIndex="30" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:CheckBox ID="ChkQRCodeAVailable" runat="server" Text="QR Code AVailable" TabIndex="31"></asp:CheckBox>
                                </td>
                                <td>

                                </td>
                                <td>
                                    <asp:Label ID="Label22" runat="server" Text="Sender Name"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtSenderNameAligners" runat="server"
                                        TabIndex="32" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label6" runat="server" Text="Host Name"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtHost" runat="server"
                                        TabIndex="33" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                                <td  colspan="2"></td>
                                 <td>
                                    <asp:Label ID="Label23" runat="server" Text="Host Name"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtHostAligners" runat="server"
                                        TabIndex="34" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label7" runat="server" Text="Port No"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPort" runat="server"
                                        TabIndex="35" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                                <td colspan="2"></td>
                                 <td>
                                    <asp:Label ID="Label24" runat="server" Text="Port No"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPortAligners" runat="server"
                                        TabIndex="36" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                             <tr>
                                 <td colspan="2">
                                    <asp:CheckBox ID="ChkIsEnableVirtualAccount" runat="server" Text="Enable Virtual Account" TabIndex="31"></asp:CheckBox>
                                </td>
                                 <td>
                                    <asp:Label ID="Label25" runat="server" Text="Bank Account Number"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtBankAccountNumber" runat="server"
                                        TabIndex="36" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                            </tr>
                            <tr>
                                <td valign="top">
                                    <asp:Label ID="Label9" runat="server" Text="Invoice message"></asp:Label>
                                </td>

                                <td colspan="3">
                                    <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="txtOUReportTextInvoiceMessage" Height="220" BackColor="#dbeaf0">
                                    </telerik:RadEditor>
                                    <asp:RequiredFieldValidator ID="rqfvOUReportTextInvoiceMessage" runat="server" ControlToValidate="txtOUReportTextInvoiceMessage"
                                        Display="None" SetFocusOnError="True" Visible="false"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top">
                                    <asp:Label ID="Label10" runat="server" Text="Challan message"></asp:Label>
                                </td>

                                <td colspan="5">
                                    <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="txtOUReportTextChallanMessage" TabIndex="37"
                                        Height="220" BackColor="#dbeaf0">
                                    </telerik:RadEditor>
                                    <asp:RequiredFieldValidator ID="rqfvOUReportTextChallanMessage" runat="server" ControlToValidate="txtOUReportTextChallanMessage"
                                        Display="None" SetFocusOnError="True" Visible="false"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label8" runat="server" Text=""></asp:Label>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkGeneratedCSIIndividually" runat="server" Text="Generated CSI Individually (By Case No)" TabIndex="38"></asp:CheckBox>
                                </td>

                            </tr>

                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="Label16" runat="server" Text="Design Portal:" Style="font-weight: bold;"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label17" runat="server" Text="Design Category"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadComboBox SkinID="Pages_Combo_Mid" ID="cmbDesignCategory" runat="server" TabIndex="39">
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkGlaze" runat="server" Text="Glaze"  TabIndex="40"/>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkRush" runat="server" Text="Rush" TabIndex="41" />
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkAmount" runat="server" Text="Amount" TabIndex="42"/>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>

                        </table>
                        
                    </telerik:RadPageView>
                </telerik:RadMultiPage>
            </div>
        </div>
        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="Label18" runat="server" Text="Excel Import" SkinID="SectionHeaderLabel"
                                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td class="TD4"></td>
                                        <td class="TD4"></td>
                                        <td class="TD4"></td>
                                        <td class="TD4"></td>
                                        <td class="TD4"></td>
                                        <td class="TD4"></td>
                                        <td class="TD4"></td>
                                        <td class="TD4"></td>

                                    </tr>
                                    <tr>

                                        <td>
                                            <asp:HyperLink ID="lnkbtnDownloadFileFormat" runat="server" SkinID="NoSkin" Font-Bold="true"
                                                Text="Download File Format" NavigateUrl="~/Import File/JobEntry_Import.xlsx">
                                            </asp:HyperLink>
                                        </td>
                                        <td colspan="2">
                                            <asp:FileUpload ID="fuBtnUpload" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_TurGreen" OnClick="btnAttached_Click" ValidationGroup="SavingValidation" />
                                        </td>
                                          <td>
                                            <asp:Button ID="btnProcess" runat="server" Text="Process" CssClass="btn_TurGreen" OnClick="btnProcess_Click"  
                                                OnClientClick="if ( ! Confirmation()) return false;" />
                                        </td>
                                        <td colspan="2">
                                            <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click"
                                                Font-Bold="true">

                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
        <telerik:RadToolTip ID="tltpImportErrorDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="500px" 
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblHeader" runat="server" SkinID="lblMessage" Text="File upload error details"></asp:Label>
                        <asp:Label ID="lblCount" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdUploadErrorDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="25px" >
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="60" />
                        <%--<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />--%>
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
                            <asp:ValidationSummary ID="vSummary" runat="server" SkinID="DentaSoft_vSummary" ValidationGroup="SavingValidation" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RegularExpressionValidator ID="revEmailAddress" runat="server" ErrorMessage="*"
                Display="Dynamic" ControlToValidate="txtEmailAddress" SetFocusOnError="True"
                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
        </asp:Panel>
        <%--------------------------------------tool tip-------------------------------------%>
        <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
