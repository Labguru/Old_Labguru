<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobInquiry_USA.aspx.cs"
    Inherits="DentaSoft.USA.pg_pp_TJobInquiry_USA"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>
    <script src="../Scripts/Script_New.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <link href="../App_Themes/Buttons.css" rel="stylesheet" />
    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_JobCardPrint(varJobEntryID, varReferenceID, varImpressionNo, varSource, varStepID) {
                var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varImpressionNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID + "&Source=" + varSource + "&StepID=" + varStepID, "RadWindow1");
                oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                oWnd.set_visibleTitlebar(true);
                oWnd.set_visibleStatusbar(false);
            } function Open_JobProgressDetail(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TProgressDetail.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }

            function Open_ScanDocument(varCode, varCallFromJobInquiry) {
                var oWnd = radopen("../LinkForms/pg_pp_TJobEntry_ScanDocuments.aspx?Code=" + varCode + "&CallFromJobInquiry=" + varCallFromJobInquiry, "RadWindow1");
                oWnd.Center();
            } function DiscardConfirmation(BTN) {
                return confirm("Are you sure you want to " + BTN.value + " this Case?");
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmAccount" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="gridRequestStart"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCommentsDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="MyDiv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RescheduleReason" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RescheduleReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPhoneNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCommentsDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="MyDiv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbThirdPartylab" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnDiscard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRescheduleReason" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCommentsDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="MyDiv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RescheduleReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnDiscard">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnDiscard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCommentsDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="MyDiv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RescheduleReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdGLDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCommentsDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="MyDiv" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRescheduleReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RescheduleReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnDiscard" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCommentDetailInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnDiscard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCommentDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RescheduleReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDueDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDueDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="JOB INQUIRY" CssClass="Screen_HeaderInformation"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>


        <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
            <tr>
                <td class="TD1_1"></td>
                <td class="TD1_2"></td>
                <td class="TD1_3"></td>
                <td class="TD1_4"></td>
                <td class="TD1_5"></td>
                <td class="TD1_6"></td>
                <td class="TD1_7"></td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no."></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtImpressionNo" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                        AutoCompleteType="Disabled" TabIndex="1" OnTextChanged="txtImpressionNo_TextChanged">
                    </telerik:RadTextBox>
                    <asp:HiddenField ID="hdfImpressionNo" runat="server" />

                    <asp:ImageButton ID="imgbtnImpressionNo" runat="server" ImageUrl="../Image/Component_Search.png" Visible="false"
                        TabIndex="-1" />
                </td>

                <td>
                    <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                        AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="2">
                    </telerik:RadTextBox>
                    <asp:HiddenField ID="hdfCustomerID" runat="server" />
                    <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                        TabIndex="-1" OnClick="imgbtnCustomerCode_Click" />
                </td>
                <td colspan="2">
                    <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                        AutoCompleteType="Disabled" TabIndex="-1">
                    </telerik:RadTextBox>
                </td>

                <td>
                    <asp:Label ID="lblPatient" runat="server" Text="Patient"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtPatient" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled" TabIndex="3">
                    </telerik:RadTextBox>
                </td>
            </tr>

            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Phone No"></asp:Label>
                </td>
                <td>
                    <telerik:RadNumericTextBox TabIndex="4" ID="txtPhoneNo" runat="server" SkinID="Pages_Text_Mid"
                        NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0" MaxLength="10"
                        EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                    </telerik:RadNumericTextBox>


                </td>
                <td>
                    <asp:Label ID="Label4" runat="server" Text="Start Date"></asp:Label>
                </td>

                <td>
                    <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                        TabIndex="6">
                    </telerik:RadDatePicker>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="End Date"></asp:Label>
                </td>
                <td>

                    <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="7">
                    </telerik:RadDatePicker>
                </td>
                <td>
                    <asp:Label ID="lblThirdPartylab" runat="server" Text="Production Lab"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmbThirdPartylab" SkinID="Pages_Combo" TabIndex="10"
                        runat="server">
                    </telerik:RadComboBox>
                </td>
            </tr>
            <tr>

                <td>
                    <asp:Label ID="Label3" runat="server" Text="Status"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmbStatus" SkinID="Pages_Combo" TabIndex="10"
                        runat="server">
                    </telerik:RadComboBox>
                </td>
                <td colspan="5"></td>
                <td>
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn_TurGreen"
                        CommandName="Search" OnClick="btnSearch_Click" TabIndex="8" />

                </td>
            </tr>
        </table>
        <br />
        <telerik:RadGrid ID="grdGLDetail" runat="server" AutoGenerateColumns="false"
            AlternatingItemStyle-BackColor="WhiteSmoke" GridLines="Both"
            AllowMultiRowEdit="false" Height="300px" OnNeedDataSource="grdGLDetail_NeedDataSource" AllowCustomPaging="false"
            TabIndex="9" ItemStyle-BorderStyle="Solid" OnItemCommand="grdGLDetail_ItemCommand"
            HeaderStyle-BorderStyle="Solid" MasterTableView-GridLines="Both" OnPageIndexChanged="grdGLDetail_PageIndexChanged"
            ShowFooter="true" ClientSettings-Scrolling-SaveScrollPosition="false" AllowMultiRowSelection="false"
            AllowPaging="true" PageSize="13" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true"
            GroupingSettings-CaseSensitive="false" AllowFilteringByColumn="true" AllowSorting="false"
            FilterItemStyle-BorderWidth="90px" FilterItemStyle-Font-Strikeout="true" SkinID="Pages_Grid_Without_Height_Paging">
            <MasterTableView CommandItemDisplay="None" Width="100%" AllowFilteringByColumn="True">
                <CommandItemTemplate>
                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                        Text="Export to Excel" />
                </CommandItemTemplate>
                <Columns>

                    <telerik:GridBoundColumn DataField="CaseNo" UniqueName="CaseNo"
                        HeaderText="Case No" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" FilterDelay="600" ShowFilterIcon="false" />
                    <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate" FilterDelay="600"
                        ReadOnly="true" HeaderText="Case Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.String"
                        HeaderStyle-Width="90px" ShowFilterIcon="false" />
                    <telerik:GridTemplateColumn UniqueName="viewRX" HeaderStyle-Width="90px" HeaderText="RX"
                        DataField="viewRX" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" ShowFilterIcon="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnview" runat="server" Text="RX" OnClick="lnkbtnview_Click" ForeColor="Blue"></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="PateintName" UniqueName="PateintName" HeaderText="Pateint" FilterDelay="600"
                        DataType="System.String" HeaderStyle-Width="150px" ShowFilterIcon="false" />
                    <telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Dr. Name" FilterDelay="600"
                        DataType="System.String" HeaderStyle-Width="150px" ShowFilterIcon="false" />
                    <telerik:GridBoundColumn DataField="Status" UniqueName="Status" ShowFilterIcon="false" FilterDelay="600"
                        HeaderText="Status" DataType="System.String" HeaderStyle-Width="100px" />
                    <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                        HeaderStyle-Width="200px" ShowFilterIcon="false">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="OutgoingCourierAWBNo" UniqueName="OutgoingCourierAWBNo" FilterDelay="600"
                        HeaderText="Tracking Number" DataType="System.String" HeaderStyle-Width="100px" ShowFilterIcon="false" />
                    <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate" ShowFilterIcon="false" FilterDelay="600"
                        ReadOnly="true" HeaderText="Due Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.String" HeaderStyle-Width="100px" />
                    <telerik:GridBoundColumn DataField="JobType" UniqueName="JobType" ShowFilterIcon="false" FilterDelay="600"
                        HeaderText="Job Type" DataType="System.String" HeaderStyle-Width="100px" />
                    <telerik:GridBoundColumn DataField="ProductionLab" UniqueName="ProductionLab" ShowFilterIcon="false" FilterDelay="600"
                        HeaderText="Production Lab" DataType="System.String" HeaderStyle-Width="100px" />
                    <telerik:GridBoundColumn DataField="ReferenceJobEntryNo" UniqueName="ReferenceJobEntryNo" ShowFilterIcon="false" FilterDelay="600"
                        HeaderText="Old Imp no." DataType="System.String" HeaderStyle-Width="100px" />

                    <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                        NumericType="Number" />
                    <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                        NumericType="Number" />
                    <telerik:GridNumericColumn DataField="StepID" UniqueName="StepID" Visible="false"
                        NumericType="Number" />
                    <telerik:GridBoundColumn DataField="EntrySource" UniqueName="EntrySource"
                        DataType="System.String" Visible="false" />

                    <telerik:GridBoundColumn DataField="Status_Discard" UniqueName="Status_Discard"
                        DataType="System.String" Visible="false" />


                    <telerik:GridBoundColumn DataField="IsDiscard" UniqueName="IsDiscard"
                        DataType="System.Boolean" Visible="false" />
                </Columns>
            </MasterTableView>
            <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                    UseStaticHeaders="true" />
                <KeyboardNavigationSettings FocusKey="G" />
            </ClientSettings>
            <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
        </telerik:RadGrid>

        <br />

        <table class="PanelTable" border="0" cellpadding="1" cellspacing="1">
            <tr>
                <td class="TD1_1"></td>
                <td class="TD1_2"></td>
                <td class="TD1_3"></td>
                <td class="TD1_4"></td>
                <td class="TD1_5"></td>
                <td class="TD1_6"></td>
                <td class="TD1_7"></td>
            </tr>

            <tr>
                <td>
                    <asp:Label ID="lblDueDate" runat="server" Text="New Due Date" Visible="false"></asp:Label>
                </td>
                <td>
                    <telerik:RadDateTimePicker SkinID="Pages_DTP_DT_Miid" ID="dtpDueDate" runat="server" Visible="false"
                        TabIndex="7">
                    </telerik:RadDateTimePicker>
                </td>


                <td>
                    <asp:Label ID="lblRescheduleReason" runat="server" Text="Reason For Reschedule" Visible="false"></asp:Label>
                </td>
                <td>
                    <asp:RadioButtonList ID="RescheduleReason" runat="server" RepeatDirection="Horizontal" Visible="false">
                        <asp:ListItem Value="0" Text="H" Selected="False" title="Case was on Hold for Query" bold="true"></asp:ListItem>
                        <asp:ListItem Value="1" Text="C" Selected="False" title="Office Gave Less Turnaround Time" bold="true"></asp:ListItem>
                        <asp:ListItem Value="2" Text="T" Selected="False" title="Shipment Delay in Transit" bold="true"></asp:ListItem>
                        <asp:ListItem Value="3" Text="P" Selected="False" title="Delay in Production" bold="true"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>


        </table>

        <asp:Panel ID="pnlComments" runat="server">

            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblCommentsDetail" runat="server" Text="Comments Information" SkinID="SectionHeaderLabel" Visible="false"
                            CssClass="SectionHeaderLabel"></asp:Label></a>
                </h3>
                <div class="Control_Holder">
                    <telerik:RadGrid ID="grdCommentDetailInfo" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width"
                        OnNeedDataSource="grdCommentDetailInfo_NeedDataSource" OnPreRender="grdCommentDetailInfo_PreRender"
                        OnItemCommand="grdCommentDetailInfo_ItemCommand" OnItemDataBound="grdCommentDetailInfo_ItemDataBound"
                        OnItemCreated="grdCommentDetailInfo_ItemCreated" Height="200px" Visible="false">
                        <MasterTableView CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    TabIndex="9">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblFixedColumnText" Text="Selected Comment: " runat="server" SkinID="No_Skin"></asp:Label>
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                    ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                    EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                </telerik:GridEditCommandColumn>
                                <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                    HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                </telerik:GridButtonColumn>
                                <telerik:GridNumericColumn DataField="CommentID" UniqueName="CommentID" Visible="false"
                                    ReadOnly="true" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                    Visible="false" ReadOnly="true" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="JobEntryNo"
                                    HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridDateTimeColumn DataField="CommentDate" UniqueName="CommentDate#" HeaderText="Comment Date"
                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                    DataFormatString="{0:dd-MM-yyyy}">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="comment" UniqueName="Comment#" HeaderText="Comments"
                                    DataType="System.String" HeaderStyle-Width="600px" HeaderStyle-Font-Bold="true"
                                    Visible="true" ItemStyle-Wrap="true" />

                                <telerik:GridDropDownColumn DataField="AttemptID" UniqueName="AttemptID#" HeaderText="Comment Type"
                                    DataType="System.Byte" HeaderStyle-Width="150px" DataSourceID="dsAttempt" ListTextField="Description"
                                    ListValueField="AttemptID" SortExpression="dsAttempt">
                                </telerik:GridDropDownColumn>

                                <telerik:GridBoundColumn DataField="Comment1" UniqueName="Comment1" HeaderText="Comment1"
                                    Visible="false" HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Product Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    Visible="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime"
                                    HeaderStyle-Width="150px" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </div>
            </div>

        </asp:Panel>


        <div class="Control_Holder_Head" id="MyDiv" runat="server" visible="false">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td style="width: 17%">
                                <asp:LinkButton ID="lnkbtnScanDocument" Enabled="true" runat="server" Text="Impression Documents"
                                    CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>

                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                   <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: black; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                </td>

                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnDiscard" runat="server" Text="Discard" CssClass="Operation_Button" Visible="false"
                            ForeColor="Green" Font-Bold="true" Width="60px" ValidationGroup="SavingValidation"
                            CommandName="Authorize" OnClick="btnDiscard_Click" OnClientClick="if ( ! DiscardConfirmation(btnDiscard)) return false;"
                            TabIndex="10" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px" Visible="false"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="10" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="11" />
                    </asp:Panel>
                </td>
            </tr>
        </table>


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
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:SqlDataSource ID="dsAttempt" runat="server" OnInit="dsAttempt_Init"></asp:SqlDataSource>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" DestroyOnClose="true"
            Modal="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>

    </form>
</body>
</html>
