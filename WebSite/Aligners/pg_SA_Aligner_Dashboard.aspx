<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_SA_Aligner_Dashboard.aspx.cs"
    Inherits="DentaSoft.Reports1.pg_SA_Aligner_Dashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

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


        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlQueryRegistration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdQueryRegistrationReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryRegistrationReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgPatientEntry">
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
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DASHBOARD" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobEntryRegister" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>
                                <asp:Label ID="lblPatientEntry" runat="server" Text="Patient ID"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPatientEntryCode" runat="server"
                                    TabIndex="1" AutoPostBack="true" OnTextChanged="txtPatientEntryCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgPatientEntry" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgPatientEntry_Click" />
                                <asp:HiddenField ID="hdfPatientEntryID" runat="server" />
                                <asp:HiddenField ID="hdfPatientReferenceID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtPatient" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly" Enabled="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                <asp:HiddenField ID="hdfReferenceCustomerID" runat="server" />
                                <asp:HiddenField ID="hdfIsGroupCustomer" runat="server" />
                                <asp:HiddenField ID="hdfPreferenceFeedBackID" runat="server" />
                                <asp:HiddenField ID="hdfDoctorID" runat="server" />
                                <asp:HiddenField ID="hdfBranchID" runat="server" />
                                <asp:HiddenField ID="hdfShadeGuide" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblStep" runat="server" Text="Stage" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStep" SkinID="Pages_Combo" TabIndex="3" runat="server">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCaseAction" runat="server" Text="Case Action"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCaseAction" SkinID="Pages_Combo" TabIndex="6" runat="server">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Patient Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPatientType" runat="server" SkinID="Pages_Combo" TabIndex="7"
                                    Visible="true" Width="15%">

                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                        <telerik:RadComboBoxItem Value="1" Text="Local" />
                                        <telerik:RadComboBoxItem Value="2" Text="Outstation Patient" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" TabIndex="7" OnClick="btnGetDetail_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader5" runat="server" Text="Dashboard Information"
                            CssClass="SectionHeaderLabel"></asp:Label>
                    </a>
                </h3>
                <br />
                <br />
                <asp:Label ID="Label1" runat="server" Style="color: rgb(0, 98, 210); font-weight: bold; text-decoration: underline;" Text="*On Selection of Stage 'Review' : On Get Detail this will show the Review Entries which are not yet Converted into Either Virtual Setup or Fabrication."></asp:Label>
                <br />
                <asp:Label ID="Label2" runat="server" Style="color: rgb(0, 98, 210); font-weight: bold; text-decoration: underline;" Text="*On Selection of Stage 'Virtual Setup' : On Get Detail this will show the Virtual Setup Entries which are not yet Converted into  Fabrication."></asp:Label>
                <br />
                <asp:Label ID="Label3" runat="server" Style="color: rgb(0, 98, 210); font-weight: bold; text-decoration: underline;" Text="*On Selection of Stage 'Fabrication' : On Get Detail this will show only Fabrications Entries having mode as 'Phase Delivery' which at least delivered once and will show the Balance Units and Next Phase Reminder Date."></asp:Label>
                <br />
                <br />

                <asp:Panel ID="pnlQueryRegistration" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdQueryRegistrationReport" runat="server"
                                    AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    OnColumnCreated="grdQueryRegistrationReport_ColumnCreated"
                                    SkinID="Pages_Grid_Without_Height_Export" Height="440px"
                                    TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                                    AllowSorting="false" AllowCustomPaging="true"
                                    AllowPaging="true" PageSize="15" OnPreRender="grdQueryRegistrationReport_PreRender"
                                    ShowFooter="false" ExportSettings-ExportOnlyData="true"
                                    OnNeedDataSource="grdQueryRegistrationReport_NeedDataSource"
                                    OnItemCommand="grdQueryRegistrationReport_ItemCommand"
                                    OnPageIndexChanged="grdQueryRegistrationReport_PageIndexChanged" OnItemCreated="grdQueryRegistrationReport_ItemCreated">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" ShowGroupFooter="true">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="btnExport_Click" />
                                        </CommandItemTemplate>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                    <GroupingSettings RetainGroupFootersVisibility="true" />
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
