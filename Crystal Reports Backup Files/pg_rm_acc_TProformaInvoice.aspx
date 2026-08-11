<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rm_acc_TProformaInvoice.aspx.cs"
    Inherits="DentaSoft.Account.pg_rm_acc_TProformaInvoice" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script type="text/javascript" src="/scripts/collapsible_div.js"></script>

    

</head>
<body id="body1" runat="server">
    <form id="frmTPerformaInvoice" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Image">
                    <img src="../Image/Finance_Screen_Image.gif" />
                </td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[PROFORMA INVOICE] : This activity allows you to raise a proforma invoice to a customer. A proforma invoice is raised to a customer before a sales order is confirmed by the customer.  It is a temporary invoice that is raised based on the sales order reference document. The system captures details like the invoice date, numbering type, and invoice type. The taxes, charges, discounts for the items of the invoice can also be specified."></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <br />
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Proforma Invoice Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 150px;" align="right">
                            <asp:Label ID="lblInvoiceType" runat="server" Text="Invoice type"></asp:Label>
                        </td>
                        <td style="width: 200px;">
                            <telerik:RadComboBox ID="cmbInvoiceType" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                        <td style="width: 250px;" align="right">
                            <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblInvoiceNumber" runat="server" Text="Invoice number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtInvoiceNumber" runat="server" SkinID="Finance_Mid_Text">
                            </telerik:RadTextBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblInvoiceDate" runat="server" Text="Invoice date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpInvoiceDate" runat="server" SkinID="Finance_Mid_DTP">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Reference entry number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Mid_Text">
                            </telerik:RadTextBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_Mid_DTP">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblReferenceDocumentType" runat="server" Text="Reference document type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbReferenceDocumentType" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblReferenceDocumentNumber" runat="server" Text="Reference document number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbReferenceDocumentNumber" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblRevisionNumber" runat="server" Text="Revision number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbRevisionNumber" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblExpiryDate" runat="server" Text="Expiry date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpExpiryDate" runat="server" SkinID="Finance_Mid_DTP">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblInvoiceToCustomer" runat="server" Text="Invoice to customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbInvoiceToCustomer" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCustomer" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblCurrency" runat="server" Text="Currency"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblExchangeRateCap" runat="server" Text="Exchange rate" SkinID="ReadOnlyFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblExchangeRate" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblPriceList" runat="server" Text="Price list"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbPriceList" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblPayTerm" runat="server" Text="Pay term"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbPayTerm" runat="server" SkinID="Finance_Mid_Combo">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" valign="middle">
                            <asp:Label ID="lblParticulars" runat="server" Text="Particulars"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtParticulars" runat="server" SkinID="Finance_Mid_Remark_Text">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Item / TCD Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdItemInformation" runat="server" AutoGenerateColumns="false"
                                AllowPaging="true" OnNeedDataSource="grdItemInformation_NeedDataSource" GridLines="None"
                                Width="880px" AllowMultiRowSelection="true" SkinID="Finance_Grid">
                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns>
                                        <telerik:GridClientSelectColumn HeaderText="Select" UniqueName="Select" HeaderStyle-Width="30px"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
                                        <telerik:GridBoundColumn DataField="LineNo" HeaderText="Line Number" DataType="System.String"
                                            HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="ItemTCDCode" HeaderText="Item / TCD Code" DataType="System.String"
                                            HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="UOM" HeaderText="Unit Of Measure" DataType="System.String"
                                            HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="Quantity" HeaderText="Quantity" DataType="System.String"
                                            HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="PriceListCode" HeaderText="Price List" DataType="System.String"
                                            HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="UnitPrice" HeaderText="Unit Price" DataType="System.String"
                                            HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Amount" HeaderText="Amount" DataType="System.String"
                                            HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="ItemTCD" HeaderText="Item / TCD" DataType="System.String"
                                            HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="TCDComputation" HeaderText="TCD Computation"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="TCDOnLineNumber" HeaderText="TCD On Line Number"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Remark" HeaderText="Remark" DataType="System.String"
                                            HeaderStyle-Width="500px" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" DataType="System.Double"
                                            HeaderStyle-Width="500px" />
                                        <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            DataType="System.Double" HeaderStyle-Width="150px" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings EnableRowHoverStyle="true">
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                    <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                </ClientSettings>
                                <PagerStyle AlwaysVisible="true" />
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderOptionalLink" runat="server" Text="Optional Link"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:LinkButton ID="lnkbtnTaxChargeDiscount" runat="server">Tax/Charge/Discount</asp:LinkButton>&nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Data History" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td align="right" style="width: 20%">
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                        </td>
                        <td align="right" style="width: 35%">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox"
                            DataType="System.Int32">
                        </telerik:RadNumericTextBox>
                        <%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="40px" CommandName="Print" />
                        <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button"
                            Width="85px" CommandName="SaveAndPrint" ValidationGroup="SavingValidation" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button"
                            Width="70px" CommandName="Authorize" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndAuthorize" />
                        <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button"
                            Width="55px" CommandName="Reverse" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                        <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px"
                            CommandName="Exit" OnClick="btnExit_Click" />
                        <%--OnClientClick="PromptMsg()"--%></asp:Panel>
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
    </form>
</body>
</html>
