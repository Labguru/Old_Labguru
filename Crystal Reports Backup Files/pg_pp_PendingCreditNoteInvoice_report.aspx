<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_PendingCreditNoteInvoice_report.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_PendingCreditNoteInvoice_report" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">


            function gridRequestStart(grid, eventArgs) {
                if (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_HSN_Page(varImpression) {
                debugger;
                var oWnd = radopen("../Account/pg_rm_acc_TCustomerCreditNote_HSN.aspx?TransactionNumber=" + varImpression, "RadWindow1");
                oWnd.Center();
            }
        </script>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmCustomerStatement" runat="server" defaultbutton="btnrdwinClose">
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
                <telerik:AjaxSetting AjaxControlID="grdFinanceReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFinanceReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PENDING CREDIT NOTE FOR APPROVAL" SkinID="ScreenInformation"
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
                <asp:Panel ID="PnlSearchCriteria" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" TabIndex="1"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnit_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Pages_Combo" TabIndex="1">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                        <telerik:RadComboBoxItem Value="1" Text="Fresh" Selected="true" />
                                        <telerik:RadComboBoxItem Value="2" Text="Authorize" />
                                        <telerik:RadComboBoxItem Value="7" Text="Cancel" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail" ValidationGroup="SavingValidationGetDetail"
                                    TabIndex="7"  OnClick="btnGetDetail_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <telerik:RadGrid ID="grdFinanceReport" runat="server" Width="100%"
                        Height="500px" SkinID="Pages_Grid_Without_Height_Export"
                        TabIndex="-1" HeaderStyle-BorderStyle="Solid" AllowMultiRowEdit="true"
                        AllowSorting="false" AllowCustomPaging="false" PageSize="10"
                        AllowPaging="true" AutoGenerateColumns="false"
                        ShowFooter="false" ExportSettings-ExportOnlyData="true"
                        OnNeedDataSource="grdFinanceReport_NeedDataSource"
                        OnPreRender="grdFinanceReport_PreRender"
                        OnPageIndexChanged="grdFinanceReport_PageIndexChanged">
                        <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Supplier Pending Invoice" IgnorePaging="true">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                            GroupLoadMode="Client" ShowGroupFooter="true">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel" OnClick="btnExport_Click" />
                            </CommandItemTemplate>
                            <Columns>

                                 <telerik:GridBoundColumn DataField="OU" UniqueName="OU" ReadOnly="true"
                                    HeaderText="OU" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridTemplateColumn UniqueName="IsApproved" HeaderStyle-Width="120px" HeaderText="Action"
                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnApproved" runat="server" OnClick="lnkbtnApproved_Click" Text=""
                                            Visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>'>
                                            <img src="../Image/NotAccept.png" alt="Verify" too="Click to Approve Credit Note" runat="server"
                                                id="dd" visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>' />
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkbtnCancel" runat="server" OnClick="lnkbtnCancel_Click" Text=""
                                            Visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>'>
                                            <img src="../Image/Wrong.jpg" alt="Verify" too="Click to Cancel Credit Note" runat="server"
                                                id="aa" visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>' />
                                        </asp:LinkButton>
                                       <%-- <asp:LinkButton ID="LinkButton1" runat="server" OnClick="lnkbtnCancel_Click" Text=""
                                            Visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>'>
                                            <img src="../Image/Cancel.png" alt="Verify" too="Click to Cancel Credit Note" runat="server"
                                                id="Img1" visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>' />
                                        </asp:LinkButton>
                                         <asp:LinkButton ID="LinkButton2" runat="server" OnClick="lnkbtnCancel_Click" Text=""
                                            Visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>'>
                                            <img src="../Image/Wrong.jpg" alt="Verify" too="Click to Cancel Credit Note" runat="server"
                                                id="Img2" visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>' />
                                        </asp:LinkButton>--%>
                                        <%--<asp:LinkButton ID="LinkButton1" runat="server" OnClick="lnkbtnCancel_Click" Text=""
                                            Visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>'>
                                            <img src="../Image/Cancel.png" alt="Verify" too="Click to Cancel Credit Note" runat="server"
                                                id="Img1" visible='<%# Eval("StatusID").ToString()=="1" ? true : false %>' />
                                        </asp:LinkButton>--%>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <telerik:GridNumericColumn DataField="CustomerCreditNoteID" UniqueName="CustomerCreditNoteID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridTemplateColumn UniqueName="TransactionNumber" DataField="TransactionNumber" HeaderStyle-Width="120px" HeaderText="Note Number"
                                    HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnTransactionNumber" runat="server" Text='<%# Eval("TransactionNumber")%>'
                                            OnClick="lnkbtnTransactionNumber_Click" ForeColor="Blue"></asp:LinkButton>
                                        <asp:HiddenField ID="TransactionNumber" runat="server" Value='<%# Eval("TransactionNumber")%>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Note Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="80px" HeaderStyle-Font-Italic="false" Visible="false" />
                                <telerik:GridBoundColumn DataField="TransactionDate1" UniqueName="TransactionDate1" HeaderText="Note Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="80px" HeaderStyle-Font-Italic="false" DataFormatString="{0:dd-MM-yyyy}" />
                                <telerik:GridNumericColumn DataField="StatusID" UniqueName="StatusID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="Status" UniqueName="Status" ReadOnly="true"
                                    HeaderText="Status" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Category" UniqueName="Category" ReadOnly="true"
                                    HeaderText="Category" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                 <telerik:GridBoundColumn DataField="SubCategory" UniqueName="SubCategory" ReadOnly="true"
                                    HeaderText="SubCategory" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                 <telerik:GridBoundColumn DataField="SecondaryCategory" UniqueName="SecondaryCategory" ReadOnly="true"
                                    HeaderText="SecondaryCategory" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="RefDocType" UniqueName="RefDocType" ReadOnly="true"
                                    HeaderText="Ref.Doc.Type" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                 <telerik:GridBoundColumn DataField="InvoiceNo" UniqueName="InvoiceNo" ReadOnly="true"
                                    HeaderText="InvoiceNo" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="InvoiceDate" UniqueName="InvoiceDate" HeaderText="Invoice Date"
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="80px" HeaderStyle-Font-Italic="false" DataFormatString="{0:dd-MM-yyyy}" />
                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" ReadOnly="true"
                                    HeaderText="Code" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" ReadOnly="true"
                                    HeaderText="Customer" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="City" UniqueName="City" ReadOnly="true"
                                    HeaderText="City" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridNumericColumn DataField="NetSaleValue" UniqueName="NetSaleValue" HeaderText="Net Sale Value" 
                                    ReadOnly="true" HeaderStyle-Width="80px" DataType="System.Decimal" NumericType="Number" DataFormatString="{0:#####0.00}" />

                                <telerik:GridNumericColumn DataField="NetSaleValueINR" UniqueName="NetSaleValueINR" HeaderText="Net Sale Value INR"
                                    ReadOnly="true" HeaderStyle-Width="80px" DataType="System.Decimal" NumericType="Number" DataFormatString="{0:#####0.00}" />
                                <telerik:GridNumericColumn DataField="GSTAmountINR" UniqueName="GSTAmountINR" HeaderText="GST Amount INR"
                                    ReadOnly="true" HeaderStyle-Width="80px" DataType="System.Decimal" NumericType="Number" DataFormatString="{0:#####0.00}" />
                                <telerik:GridNumericColumn DataField="TaxAmountINR" UniqueName="TaxAmountINR" HeaderText="Tax Amount INR"
                                    ReadOnly="true" HeaderStyle-Width="80px" DataType="System.Decimal" NumericType="Number" DataFormatString="{0:#####0.00}" />
                                <telerik:GridNumericColumn DataField="TotalSaleValue" UniqueName="TotalSaleValue" HeaderText="Total Sale Value"
                                    ReadOnly="true" HeaderStyle-Width="80px" DataType="System.Decimal" NumericType="Number" DataFormatString="{0:#####0.00}" />

                                 <telerik:GridNumericColumn DataField="TotalSaleValueINR" UniqueName="TotalSaleValueINR" HeaderText="Total Sale Value INR"
                                    ReadOnly="true" HeaderStyle-Width="80px" DataType="System.Decimal" NumericType="Number" DataFormatString="{0:#####0.00}" />

                                 <telerik:GridBoundColumn DataField="ISOCode" UniqueName="ISOCode" ReadOnly="true"
                                    HeaderText="Currency" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                  <telerik:GridNumericColumn DataField="ExchangeRate" UniqueName="ExchangeRate" HeaderText="Ex. Rate"
                                    ReadOnly="true" HeaderStyle-Width="50px" DataType="System.Decimal" NumericType="Number" DataFormatString="{0:#####0.00}" />

                                <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" ReadOnly="true"
                                    HeaderText="Created By" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date"
                                    DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="false" />
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" ReadOnly="true"
                                    HeaderText="Remark" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                 

                                <telerik:GridBoundColumn DataField="ReferenceDocumentType" UniqueName="ReferenceDocumentType" ReadOnly="true"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID" Visible="false"
                                    NumericType="Number" />

                                <telerik:GridNumericColumn DataField="RefdocAmount" UniqueName="RefdocAmount" 
                                    ReadOnly="true" HeaderStyle-Width="80px" DataType="System.Decimal" NumericType="Number" DataFormatString="{0:#####0.00}" Visible="false"/>

                            </Columns>
                        </MasterTableView>

                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="false" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0" style="display: none;">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Print" TabIndex="11"
                            Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="15" OnClick="btnClear_Click   " />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
