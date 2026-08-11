<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rm_acc_TFinancingDocumentDetail.aspx.cs" 
    Inherits="DentaSoft.Account.pg_rm_acc_TFinancingDocumentDetail" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script> 
        

</head>
<body id="body1" runat="server">
    <form id="frmTFinancingDocument" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[FINANCING DOCUMENT DETAIL] : This activity allows you to record the financing document details. One of the indirect methods by which payments can be received for the invoices raised to a customer is through Hundi or Factoring i.e. by directing a third party a finance institution or a bank to collect the payments due from the customer for the value of the invoices raised to that customer. Here the financing bank remits the payment for the total value of the invoices raised for a particular customer after deducting a certain margin as commission and credits the balance to the organization’s account. The financing bank then collects the payment for the actual value of the invoices from the customers on or before the due date specified for the receipt of payment from the customer."></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Financing Document Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td style="width:155px;"  align = "right">
                                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                            </td>
                            <td style="width:250px;">
                                <telerik:RadComboBox ID="cmbCompany" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td style="width:200px;" align = "right">
                                
                            </td>
                            <td>
                                
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblTransactionType" runat="server" Text="Transaction type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbTransactionType" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type"></asp:Label>
                            </td>
                            <td >
                                <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblTransactionNumber" runat="server" Text="Transaction number" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTransactionNumber" runat="server" SkinID="Finance_Mid_Text" ></telerik:RadTextBox>
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblTransactionDate" runat="server" Text="Transaction Date" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpTransactionDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                        </tr>
                       <tr>
                            <td align = "right">
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Reference entry number"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry Date"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_Mid_DTP">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblPayTerm" runat="server" Text="Pay term"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayTerm" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblPlace" runat="server" Text="Place"></asp:Label>
                            </td>
                            <td >
                                <telerik:RadTextBox ID="txtPlace" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblNoOfDays" runat="server" Text="No. of days"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadTextBox ID="txtNoofDays" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblMarginCap" runat="server" Text="Margin (%)" SkinID="ReadOnlyFieldIndicator"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblMargin" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblCreditBank" runat="server" Text="Credit bank"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCreditBank" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblCreditBankDescriptionCap" runat="server" Text="Bank description" SkinID="ReadOnlyFieldIndicator"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCreditBankDescription" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" valign="top">
                                <asp:Label ID="lblParticulars" runat="server" Text="Particulars"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtParticulars" runat="server" SkinID="Finance_Mid_Remark_Text"></telerik:RadTextBox>  
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Search Criteria" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td style="width:155px;" align = "right">
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td style="width:250px;">
                                <telerik:RadComboBox ID="cmbCustomerCode" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td style="width:200px;" align="right" >
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblInvoiceNumberFrom" runat="server" Text="Invoice no. from"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadTextBox ID="txtInvoiceNumberFrom" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblInvoiceNumberTo" runat="server" Text="Invoice no. to"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadTextBox ID="txtInvoiceNumberTo" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <%--<tr>
                            <td align = "right" >
                                <asp:Label ID="lblFinanceBookSearch" runat="server" Text="Finance book"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbFinanceBookSearch" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadComboBox> 
                            </td>
                        </tr>--%>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblInvoiceDateFrom" runat="server" Text="Invoice date from"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpInvoiceDateFrom" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblInvoiceDateTo" runat="server" Text="Invoice date to"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpInvoiceDateTo" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                
                            </td> 
                            <td>
                                
                            </td>
                            <td align = "right" >
                                
                            </td> 
                            <td align = "right" >
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass = "Button"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Invoice Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid 
                                    ID ="grdInvoiceInformation" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdInvoiceInformation_NeedDataSource"
                                    GridLines="None"
                                    Width="880px"
                                    AllowMultiRowSelection = "true" SkinID="Finance_Grid"
                                    >
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                            <telerik:GridClientSelectColumn HeaderText="Select" UniqueName="Select" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"/>
                                            <telerik:GridBoundColumn DataField = "Company" HeaderText="Company" DataType="System.String" HeaderStyle-Width="500px"/>
                                            <telerik:GridBoundColumn DataField = "CustomerCode" HeaderText="Customer" DataType="System.String" HeaderStyle-Width="500px"/>
                                            <telerik:GridBoundColumn DataField = "InvoiceNumber" HeaderText="Invoice Number" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "InvoiceDate" HeaderText="Invoice Date" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Amount" HeaderText="Amount" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Remark" HeaderText="Remark" DataType="System.String" HeaderStyle-Width="500px"/>
                                            <telerik:GridBoundColumn DataField = "ModifyBy" HeaderText="Modify By" DataType="System.Double" HeaderStyle-Width="500px"/>
                                            <telerik:GridBoundColumn DataField = "ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.Double" HeaderStyle-Width="150px"/>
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
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Data History" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td align="right" style="width:20%" > 
                                <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : " ></asp:Label>
                            </td>
                            <td align = "left">
                                <asp:Label ID="lblCreatedBy" runat="server" ></asp:Label>
                            </td>
                            <td align="right" style="width:35%">
                                <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : " ></asp:Label>
                            </td>
                            <td align = "left">
                                <asp:Label ID="lblCreationDate" runat="server"  ></asp:Label>
                            </td>
                         </tr>
                         <tr>
                            <td align="right">
                                <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : " ></asp:Label>
                            </td>
                            <td align = "left">
                                <asp:Label ID="lblModifyBy" runat="server"  ></asp:Label>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : " ></asp:Label>
                            </td>
                            <td align = "left">
                                <asp:Label ID="lblModificationDate" runat="server"  ></asp:Label>
                            </td>
                         </tr>
                    </table>
                </div>
            </div>
            
	        <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="Finance_Tiny_TextBox_For_RecordCount" DataType="System.Int32">
                                    </telerik:RadNumericTextBox>
                            <asp:Label ID="Label1" Height = "16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height = "16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server" onclick="lnkbtnNext_Click" Text =">" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server" onclick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton> 
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button" Width="55px" CommandName = "Refresh" onclick="btnRefresh_Click"/>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button" Width="50px" CommandName = "Search" onclick="btnSearch_Click"/> <%--OnClientClick="ShowConfirmation()"--%>
                            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button" Width="40px" CommandName = "Print"/>
                            <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button" Width="85px" CommandName = "SaveAndPrint" ValidationGroup="SavingValidation"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button" Width="70px" CommandName="Authorize"/>
                            <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button" Width="87px" CommandName="SaveAndAuthorize"/>
                            <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button" Width="55px" CommandName="Reverse"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px" ValidationGroup="SavingValidation" OnClick ="btnSave_Click" CommandName = "Save"/>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Width="45px" onclick="btnDelete_Click" CommandName="Delete"/>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button" Width="45px" onclick="btnClear_Click" CommandName="Clear"/>
                            <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px" CommandName="Exit" OnClick="btnExit_Click"/> <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                            <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                    </td>
                </tr>
            </table>
            
            <div class="Control_Holder_Head">
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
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
