<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_Dentee_Receipt_Sale.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_PP_Dentee_Receipt_Sale"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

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
    <style type="text/css">
        .reToolCell, .reEditorModesCell, .reBottomZone, .reResizeCell, .reRightVerticalSide, .reLeftVerticalSide {
            display: none !important;
        }
        
    </style>
   
</head>

<script type="text/javascript">
    function centerLoadingPanel() {

        centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
    }

    function Open_CustomerDirectInvoice_Page(varImpression) {
        var oWnd = radopen("../Account/pg_rm_acc_TCustomerDirectInvoice.aspx?TransactionNumber=" + varImpression, "RadWindow1");
        oWnd.Center();
    }
    function Open_Voucher_Page(varImpression) {
        var oWnd = radopen("../Finance/pg_fi_acc_TVoucher.aspx?TransactionNumber=" + varImpression, "RadWindow1");
        oWnd.Center();
    }
    

    function gridRequestStart(grid, eventArgs) {
        if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
        ) {
            eventArgs.EnableAjax = false;
        }

        if ((eventArgs.EventTarget.indexOf("gridBtnExcel1") != -1)
        ) {
            eventArgs.EnableAjax = false;
        }
        centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
    }
    
</script>

<body>
    <form id="frmCheckUserAccess" runat="server">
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTSales" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTReceipt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblinConsistantDataSales" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnResetDataSales" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInconsistantDataReceipt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnResetDataReceipt" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                 <telerik:AjaxSetting AjaxControlID="btnResetDataReceipt">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTSales" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTReceipt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblinConsistantDataSales" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInconsistantDataReceipt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                   <telerik:AjaxSetting AjaxControlID="btnResetDataSales">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTSales" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTReceipt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblinConsistantDataSales" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblInconsistantDataReceipt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDenteeTSales">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTSales" UpdatePanelRenderMode="Inline" />
                         <%--<telerik:AjaxUpdatedControl ControlID="grdDenteeTReceipt" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="grdDenteeTReceipt">
                    <UpdatedControls>
                        <%-- <telerik:AjaxUpdatedControl ControlID="grdDenteeTSales" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTReceipt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <%--<telerik:AjaxSetting AjaxControlID="btnAttached">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTSales" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="btnAttachedReceipt">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDenteeTReceipt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="IMPORT SALES & RECEIPT" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlWhatsAppmsgBulk" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblEntryType" runat="server" Text="Import Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbEntryType" runat="server" TabIndex="41">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="1" Text="Sales" Selected="true" />
                                        <telerik:RadComboBoxItem Value="2" Text="Receipt" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server"
                                    SkinID="Pages_DTP" TabIndex="1">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>

                            <td colspan="2" align="right" style="padding-right: 3%;">
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" CssClass="btn_TurGreen"
                                    ValidationGroup="SavingValidationDetail" OnClick="btnGetDetail_Click" CommandName="GetDetail"
                                    TabIndex="39" />
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>

        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="SALES" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlUploadFile" runat="server" Style="display: table-row;">
                    <table>
                        <tr>
                            <td>
                                <asp:HyperLink ID="lnkbtnDownloadFileFormat" runat="server" SkinID="NoSkin" Font-Bold="true"
                                    Text="Download File Format" NavigateUrl="~/Import File/DenteeSales.xlsx">
                                </asp:HyperLink>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:FileUpload ID="fuBtnUpload" runat="server" />
                            </td>
                            <td>
                                <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_Blue" OnClick="btnAttached_Click" ValidationGroup="SavingValidation" />
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                           
                            <td>
                                <asp:Label ID="lblinConsistantDataSales" runat="server" style="color: blue; font: bold"></asp:Label>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;
                            </td>
                             <td>
                                <asp:Button ID="btnResetDataSales" runat="server" Text="Reset" OnClick="btnReset_Click" CssClass="btn_Blue"  Visible="false" />
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click" Visible="false"
                                    Font-Bold="true">
                                </asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>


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
                                <telerik:RadGrid ID="grdUploadErrorDetails" runat="server" AutoGenerateColumns="true" Skin="Simple" OnItemCommand="grdUploadErrorDetails_ItemCommand"
                                    TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="25px">
                                    <ExportSettings>
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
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
            </div>
        </div>





        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label2" runat="server" Text="RECEIPT" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="Panel1" runat="server" Style="display: table-row;">
                    <table>
                        <tr>
                            <td>
                                <asp:HyperLink ID="lnkbtnDownloadFileFormatReceipt" runat="server" SkinID="NoSkin" Font-Bold="true"
                                    Text="Download File Format" NavigateUrl="~/Import File/DenteeReceipt.xlsx">
                                </asp:HyperLink>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:FileUpload ID="fuBtnUploadReceipt" runat="server" />
                            </td>
                            <td>
                                <asp:Button ID="btnAttachedReceipt" runat="server" Text="Attach" CssClass="btn_Blue" OnClick="btnAttachedReceipt_Click" ValidationGroup="SavingValidation" />
                            </td>
                            <td>&nbsp;&nbsp;&nbsp
                            </td>
                          
                            <td>
                                <asp:Label ID="lblInconsistantDataReceipt" runat="server" style="color: blue; font:bold"></asp:Label>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;
                            </td>
                             <td>
                                <asp:Button ID="btnResetDataReceipt" runat="server" Text="Reset" CssClass="btn_Blue" OnClick="btnReset_Click"  Visible="false"/>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnViewErrorDetailsReceipt" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetailsReceipt_Click" Visible="false"
                                    Font-Bold="true">

                                </asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>



        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Entry Details" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="Panel2" runat="server" Style="display: table-row;">
                   <%-- <telerik:RadGrid ID="grdDenteeTSales" runat="server" AutoGenerateColumns="true" Skin="Simple"
                        SkinID="Pages_Grid_Without_Height_Export" OnItemCommand="grdDenteeTSales_ItemCommand"
                        TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="25px" >
                        <ExportSettings>
                            <Excel Format="Html" FileExtension="xls" />
                        </ExportSettings>
                        <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                            HeaderStyle-HorizontalAlign="Center">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel1" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel"/>
                            </CommandItemTemplate>
                        </MasterTableView>
                    </telerik:RadGrid>--%>
                    <telerik:RadGrid ID="grdDenteeTSales" runat="server" Width="100%"
                        Height="500px" SkinID="Pages_Grid_ForExport_AutoColumn" Skin="Simple"
                        TabIndex="-1" HeaderStyle-BorderStyle="Solid" AllowMultiRowEdit="true"
                        AllowSorting="false" AllowCustomPaging="false" PageSize="10"
                        AllowPaging="false" AutoGenerateColumns="false"
                        ShowFooter="false" ExportSettings-ExportOnlyData="true"
                        Allscrole="true" 
                      OnItemCommand="grdDenteeTSales_ItemCommand"
                        OnPageIndexChanged="grdDenteeTSales_PageIndexChanged"
                        OnNeedDataSource="grdDenteeTSales_NeedDataSource">                       
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                            GroupLoadMode="Client" ShowGroupFooter="true">
                           <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel1" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel" OnClick="btnExportSales_Click"/>
                            </CommandItemTemplate>
                            <Columns>

                                <telerik:GridCheckBoxColumn DataField="IsDeleted" HeaderText="Is Deleted" UniqueName="IsDeleted" Visible="false"
                                    DataType="System.Boolean" ItemStyle-Width="100px" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ReadOnly="true" />
                                <telerik:GridTemplateColumn UniqueName="TransactionNumber" DataField="TransactionNumber" HeaderStyle-Width="100px" HeaderText="Transaction Number"
                                    HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnTransactionNumber" runat="server" Text='<%# Eval("TransactionNumber")%>'
                                            OnClick="lnkbtnTransactionNumber_Click" ForeColor="Blue"></asp:LinkButton>
                                        <asp:HiddenField ID="TransactionNumber" runat="server" Value='<%# Eval("TransactionNumber")%>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Transaction Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="false" Visible="true" />
                              <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit" ReadOnly="true"
                                    HeaderText="Organization Unit" HeaderStyle-Width="130px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="ReferenceNumber" UniqueName="ReferenceNumber" ReadOnly="true"
                                    HeaderText="Reference Number" HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                 <telerik:GridBoundColumn DataField="ReferenceDate" UniqueName="ReferenceDate" HeaderText="Reference Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="false" Visible="true" />
                                 <telerik:GridBoundColumn DataField="Status" UniqueName="Status" ReadOnly="true"
                                    HeaderText="Status" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode" ReadOnly="true"
                                    HeaderText="Customer Code" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="SalePerson" UniqueName="SalePerson" ReadOnly="true"
                                    HeaderText="Sale Person" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="RevenueType" UniqueName="RevenueType" ReadOnly="true"
                                    HeaderText="Revenue Type" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" ReadOnly="true"
                                    HeaderText="Patient" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Unit" UniqueName="Unit" ReadOnly="true"
                                    HeaderText="Unit" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" ReadOnly="true"
                                    HeaderText="Rate" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Importby" UniqueName="Importby" ReadOnly="true"
                                    HeaderText="Import by" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                  <telerik:GridBoundColumn DataField="ImportDatetime" UniqueName="ImportDatetime" HeaderText="Import Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="false" Visible="true" />

                            </Columns>
                        </MasterTableView>

                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                    </telerik:RadGrid>

                    <telerik:RadGrid ID="grdDenteeTReceipt" runat="server" Width="100%"
                        Height="500px" SkinID="Pages_Grid_ForExport_AutoColumn"
                        TabIndex="-1" HeaderStyle-BorderStyle="Solid" AllowMultiRowEdit="true"
                        AllowSorting="false" AllowCustomPaging="false" PageSize="10"
                        AllowPaging="false" AutoGenerateColumns="false"
                        ShowFooter="false" ExportSettings-ExportOnlyData="true" Skin="Simple"
                        Allscrole="true"
                        OnItemCommand="grdDenteeTReceipt_ItemCommand"
                        OnPageIndexChanged="grdDenteeTReceipt_PageIndexChanged"
                        OnNeedDataSource="grdDenteeTSales_NeedDataSource">
                     
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                            GroupLoadMode="Client" ShowGroupFooter="true">
                           <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel1" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel" OnClick="btnExportReceipt_Click"/>
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridCheckBoxColumn DataField="IsDeleted" HeaderText="Is Deleted" UniqueName="IsDeleted" Visible="false"
                                    DataType="System.Boolean" ItemStyle-Width="100px" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" ReadOnly="true" />
                                <telerik:GridTemplateColumn UniqueName="VoucherNumber" DataField="VoucherNumber" HeaderStyle-Width="90px" HeaderText="Voucher Number"
                                    HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnVoucherNumber" runat="server" Text='<%# Eval("VoucherNumber")%>'
                                            OnClick="lnkbtnVoucherNumber_Click" ForeColor="Blue"></asp:LinkButton>
                                        <asp:HiddenField ID="VoucherNumber" runat="server" Value='<%# Eval("VoucherNumber")%>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="VoucherDate" UniqueName="VoucherDate" HeaderText="Voucher Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="false" Visible="true" />
                                  <telerik:GridBoundColumn DataField="ReferenceNumber" UniqueName="ReferenceNumber" ReadOnly="true"
                                    HeaderText="Reference Number" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                 <telerik:GridBoundColumn DataField="ReferenceDate" UniqueName="ReferenceDate" HeaderText="Reference Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="false" Visible="true" />
                                 <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit" ReadOnly="true"
                                    HeaderText="Organization Unit" HeaderStyle-Width="130px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                              <telerik:GridBoundColumn DataField="InvoiceNo" UniqueName="InvoiceNo" ReadOnly="true"
                                    HeaderText="Invoice No" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                              <telerik:GridBoundColumn DataField="Status" UniqueName="Status" ReadOnly="true"
                                    HeaderText="Status" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                 <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" ReadOnly="true"
                                    HeaderText="Amount" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                  <telerik:GridBoundColumn DataField="Bank" UniqueName="Bank" ReadOnly="true"
                                    HeaderText="Bank" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                 <telerik:GridBoundColumn DataField="PaymentMode" UniqueName="PaymentMode" ReadOnly="true"
                                    HeaderText="Payment Mode" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                 <telerik:GridBoundColumn DataField="InstrumentNumber" UniqueName="InstrumentNumber" ReadOnly="true"
                                    HeaderText="Instrument Number" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                   <telerik:GridBoundColumn DataField="InstrumentDate" UniqueName="InstrumentDate" HeaderText="Instrument Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="false" Visible="true" />
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" ReadOnly="true"
                                    HeaderText="Remark" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Importby" UniqueName="Importby" ReadOnly="true"
                                    HeaderText="Import By" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                  <telerik:GridBoundColumn DataField="ImportDatetime" UniqueName="ImportDatetime" HeaderText="Import Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="75px" HeaderStyle-Font-Italic="false" Visible="true" />

                            </Columns>
                        </MasterTableView>

                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                    </telerik:RadGrid>
                </asp:Panel>
            </div>
        </div>

        <%--fff--%>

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
                        </td>
                    </tr>
                </table>
            </asp:Panel>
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



