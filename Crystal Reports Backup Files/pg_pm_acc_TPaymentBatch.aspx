<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pm_acc_TPaymentBatch.aspx.cs" Inherits="DentaSoft.Account.pg_pm_acc_TPaymentBatch" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script> 
    
</head>
<body id="body1" runat="server">
    <form id="frmTPaymentBatch" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[Payment Batch] : The “Maintain Payment Batch” screen allows you to make payment requests for multiple invoices/credit notes at a time. The pay batch process results in the generation of multiple payment vouchers with the same document currency. Each pay batch execution creates payment requests that are picked up by “Release Payment” business component for actual payments. 
This activity also allows you to view the details of the credit documents based on which the pay batch is created; namely item invoice, expense invoice, order based invoice and account based credit note and calculate the discount or penalty over the amount due."></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Payment Batch Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td style="width:200px;"  align = "right" >
                                <asp:Label ID="lblCompany" runat="server" Text="Company" ></asp:Label>
                            </td> 
                            <td style="width:300px;" >
                                <telerik:RadComboBox ID="cmbCompany" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td style="width:200px;"  align="right" >
                                
                            </td>
                            <td style="width:300px;" >
                                
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblPayBatchNumberingType" runat="server" Text="Pay batch numbering type" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayBatchNumberingType" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align="right">
                                <asp:Label ID="lblVoucherNumberingType" runat="server" Text="Voucher numbering type" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbVoucherNumberingType" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblPaymentBatchNumber" runat="server" Text="Payment batch number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPaymentBatchNumber" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right">
                                <asp:Label ID="lblRequestedDate" runat="server" Text="Requested date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpRequestedDate" runat="server" SkinID="Finance_Mid_DTP"> </telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblPayType" runat="server" Text="Pay type" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayType" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align="right">
                                <asp:Label ID="lblRemark" runat="server" Text="Remark" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRemark" runat="server" Width="240px"></telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td align="right"><asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass = "Button"/></td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Search Criteria" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblCompanySearch" runat="server" Text="Company"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCompanySearch" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align="right">
                                <asp:Label ID="lblDocumentType" runat="server" Text="Document type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDocumentType" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td style="width:195px;"   align = "right">
                                <asp:Label ID="lblDocumentNumberFrom" runat="server" Text="Document number from"></asp:Label>
                            </td>
                            <td style="width:300px;" >
                                <telerik:RadTextBox ID="txtDocumentNumberFrom" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td style="width:200px;"   align = "right">
                                <asp:Label ID="lblDocumentNumberTo" runat="server" Text="Document number to"></asp:Label>
                            </td>
                            <td style="width:300px;" >
                                <telerik:RadTextBox ID="cmbDocumentNumberTo" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblPayeeCodeFrom" runat="server" Text="Payee code from"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPayeeCodeFrom" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblPayeeCodeTo" runat="server" Text="Payee code to"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPayeeCodeTo" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblAmountFrom" runat="server" Text="Amount from"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAmountFrom" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblAmountTo" runat="server" Text="Amount to"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAmountTo" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblDueDateFrom" runat="server" Text="Due date from"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadDatePicker ID="dtpDueDateFrom" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td  align="right" >
                                <asp:Label ID="lblDueDateTo" runat="server" Text="Due date to"></asp:Label>
                            </td>
                            <td >
                                <telerik:RadDatePicker ID="dtpDueDateTo" runat="server" SkinID="Finance_Mid_DTP"> </telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblPayMode" runat="server" Text="Pay mode"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayMode" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblDocumentCurrency" runat="server" Text="Document currency"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDocumentCurrency" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right" >
                                <asp:Label ID="lblSupplier" runat="server" Text="Supplier"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadComboBox ID="cmbSupplierName" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblSupplierDocumentNumber" runat="server" Text="Supplier document number"></asp:Label>
                            </td>
                            <td  >
                                <telerik:RadTextBox ID="txtSupplierDocumentNumber" runat="server" SkinID="Finance_Mid_Text"> </telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td align="right">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass = "Button"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Search Results" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid 
                                    ID ="grdSearchInformation" 
                                    OnNeedDataSource="grdSearchInformation_NeedDataSource"
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    GridLines="None"
                                    Width="880px"
                                    AllowMultiRowSelection = "true" SkinID="Finance_Grid"
                                    >
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                            <telerik:GridClientSelectColumn HeaderText="Select" UniqueName="Select" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"/>
                                            <telerik:GridBoundColumn DataField = "CreditDocumentNumber" HeaderText="Credit Document Number" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "CreditDocumentCurrency" HeaderText="Credit Document Currency" DataType="System.Boolean" HeaderStyle-Width="200px" />
                                            <telerik:GridBoundColumn DataField = "PresentOutstandingAmount" HeaderText="Present Outstanding Amount" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "TransactionAmount" HeaderText="Transaction Amount" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "DueDate" HeaderText="Due Date" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "PayMode" HeaderText="Pay Mode" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "Discount" HeaderText="Discount" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "Panelty" HeaderText="Panelty" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "TransactionNetAmount" HeaderText="Transaction Net Amount" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "CreditDocumentAmount" HeaderText="Credit Document Amount" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "PayeeCode" HeaderText="Payee Code" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "PayeeName" HeaderText="Payee Name" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "SupplierDocumentNumber" HeaderText="Supplier Document Number" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "DocumentType" HeaderText="Document Type" DataType="System.String" HeaderStyle-Width="200px"/>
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
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Payment Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td style="width:195px;"  align = "right" >
                                <asp:Label ID="lblPaymentDate" runat="server" Text="Payment date" ></asp:Label>
                            </td> 
                            <td style="width:300px;" >
                                <telerik:RadDatePicker ID="dtpPaymentDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td style="width:200px;"  align="right" >
                                <asp:Label ID="lblPayCurrency" runat="server" Text="Pay currency"></asp:Label>
                            </td>
                            <td style="width:300px;" >
                                <telerik:RadComboBox ID="cmbPayCurrency" runat="server" SkinID="Finance_Mid_Combo"> </telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblExchangeRate" runat="server" Text="Exchange rate" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtExchangeRate" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                            </td>
                            <td  align = "right">
                                <%--<asp:Label ID="lblElectronicPayment" runat="server" Text="Electronic payment"></asp:Label>--%>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkElectronicPayment" runat="server" Text="Electronic payment"/>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblPayAmountCap" runat="server" Text="Pay amount" SkinID="ReadOnlyFieldIndicator"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPayAmount" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblBaseAmountCap" runat="server" Text="Base amount" SkinID="ReadOnlyFieldIndicator"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblBaseAmount" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblPaymentRoute" runat="server" Text="Payment route" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPaymentRoute" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align="right">
                                <asp:Label ID="lblPayModePayment" runat="server" Text="Pay mode"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayModePayment" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblBankCashCode" runat="server" Text="Bank / Cash code" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbBankCashCode" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Descripiton"></asp:Label>
                            </td>
                            <td >
                                <asp:Label ID="lblDescription" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td align="right">
                                <asp:Button ID="btnRecomputeDiscountPanelty" runat="server" Text="Recompute Discount / Panelty" CssClass = "Button_Large" Width="340px"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderOptionalLink" runat="server" Text="Optional Link" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnPaymentVoucherDetails" runat="server">Payment Voucher Details</asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnPayByBank" runat="server">Payment Voucher Details</asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnPayByCash" runat="server">Payment Voucher Details</asp:LinkButton>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnViewUnadjustedDebitDocument" runat="server">View Unadjusted Document</asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnMaintainETF" runat="server">Maintain ETF</asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnMaintainACHFile" runat="server">Maintain ACH File (US)</asp:LinkButton>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnAdditionalInformation" runat="server">Additional Information</asp:LinkButton>&nbsp;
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
                            <asp:Button ID="Button1" runat="server" Text="Search" CssClass="Operation_Button" Width="50px" CommandName = "Search" onclick="btnSearch_Click"/> <%--OnClientClick="ShowConfirmation()"--%>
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
