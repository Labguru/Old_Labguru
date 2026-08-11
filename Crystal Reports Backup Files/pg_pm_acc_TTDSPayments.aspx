<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pm_acc_TTDSPayments.aspx.cs" Inherits="DentaSoft.Account.pg_pm_acc_TTDSPayments" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script> 
    
</head>
<body id="body1" runat="server">
    <form id="frmTDSPayment" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
       
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[TDS PAYMENTS] : The “Maintain TDS Payments” activity allows you to select the transactions pertaining to tax deducted at source for which the remittance is to be made.  These payments are made either by check or by cash. You can select a nature of payment for which the search results are displayed in the multiline. You can also specify the payment information details for the selected nature of payment, for which a Voucher No. is auto-generated if the numbering type chosen is not “manual”.
In this screen, you can view the rate at which the TDS% is calculated for a particular transaction and the total TDS amount that is deducted for a particular activity."></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="TDS Payment Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td style="width:150px;" align = "right" >
                                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                            </td> 
                            <td style="width:250px;">
                                <telerik:RadComboBox ID="cmbCompany" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td style="width:200px;" align="right" >
                                <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblTransactionNumber" runat="server" Text="Transaction number" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTransactionNumber" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblTransactionDate" runat="server" Text="Transaction date" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpVoucherDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblReferenceEnteryNumber" runat="server" Text="Reference entry number" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReferenceEnteryNumber" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblPayType" runat="server" Text="Pay type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayType" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                    <%--</table>
                    <table>--%>
                        <tr>
                            <td align = "right" valign="top">
                                <asp:Label ID="lblParticulars" runat="server" Text="Particulars"></asp:Label>
                            </td>
                            <td colspan="8">
                                <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Finance_Mid_Remark_Text" ></telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td align="right">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass = "Button"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Search Criteria" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td style="width:150px;" align="right" >
                                <asp:Label ID="lblCompanySearch" runat="server" Text="Company"></asp:Label>
                            </td>
                            <td style="width:250px;">
                                <telerik:RadComboBox ID="cmbCompanySearch" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td style="width:200px;" align = "right" >
                                <asp:Label ID="lblNatureofPayment" runat="server" Text="Nature of payment" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbNatureofPayment" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblTransactionDateFrom" runat="server" Text="Transaction date from"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpTransactionDateFrom" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblTransactionDateTo" runat="server" Text="Transaction date from"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpTransactionDateTo" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                            <td >
                                
                            </td>
                            <td>
                                
                            </td>
                            <td>
                            </td>
                            <td align="right" >    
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
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdSearchInformation_NeedDataSource"
                                    GridLines="None"
                                    Width="880px"
                                    AllowMultiRowSelection = "true" SkinID="Finance_Grid"
                                    >
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                            <telerik:GridClientSelectColumn HeaderText="Select" UniqueName="Select" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"/>
                                            <telerik:GridBoundColumn DataField = "DocumentNumber" HeaderText="Document Number" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridCheckBoxColumn DataField = "DocumentAmount" HeaderText="Document Amount" DataType="System.Boolean" HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"/>
                                            <telerik:GridBoundColumn DataField = "TDS" HeaderText="TDS %" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "DocumentType" HeaderText="Document Type" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "PayeeCode" HeaderText="Payee Code" DataType="System.String" HeaderStyle-Width="150px"/>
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
                            <td style="width:150px;"  align = "right" >
                                <asp:Label ID="lblPayDate" runat="server" Text="Pay date" ></asp:Label>
                            </td> 
                            <td style="width:250px;" >
                                <telerik:RadDatePicker ID="dtpPayDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td style="width:200px;"  align="right" >
                                <asp:Label ID="lblPayCurrencyCap" runat="server" Text="Pay currency"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPayCurrency" runat="server" CssClass="LabelAsTextBox" Width="232px"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblElectronicPayment" runat="server" Text="Electronic payment"></asp:Label>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkElectronicPayment" runat="server" />
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblPaymentRoute" runat="server" Text="Payment route" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPaymentRoute" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblPayMode" runat="server" Text="Pay mode"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayMode" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblBankCashCode" runat="server" Text="Bank / Cash code" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbBankCashCode" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Descripiton"></asp:Label>
                            </td>
                            <td >
                                <asp:Label ID="lblDescription" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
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
                                <asp:LinkButton ID="lnkbtnPayByBank" runat="server">Payment Voucher Details</asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnPayByCash" runat="server">Payment Voucher Details</asp:LinkButton>&nbsp;
                            </td>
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
