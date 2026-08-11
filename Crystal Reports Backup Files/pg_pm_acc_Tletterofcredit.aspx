<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pm_acc_Tletterofcredit.aspx.cs" Inherits=".DentaSoft.Account.pg_pm_acc_letterofcredit" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script> 
     
</head>
<body id="body1" runat="server">
    <form id="frmTPayByCash" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img  alt = "" src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[LETTER OF CREDIT] : Letter issued by a bank to obtain payment for goods.

When a letter of credit is confirmed, the advising bank guarantees payment only if all stipulations in the letter of credit are conformed to exactly.
"></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Bank Credit Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td style="width:200px;" align = "right" >
                                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                                </td> 
                            <td style="width:300px;">
                                <telerik:RadComboBox ID="cmbCompany" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td style="width:200px;" align="right" >
                                &nbsp;</td>
                            <td style="width:300px;">
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblDocumentType" runat="server" Text="Document type"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbDocumentType" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberType" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblDocumentNumber" runat="server" Text="Document number"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtDocumentNumber" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblApplicationDate" runat="server" Text="Application date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpApplicationDate" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblAmount" runat="server" Text="Amount"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtAmount" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblSupplier" runat="server" Text="Supplier"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbSupplier" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <br />
             <telerik:RadTabStrip 
                ID="RadTabStrip1" 
                runat="server" 
                MultiPageID ="RadMultiPage1" SelectedIndex="0"
                >       
                <Tabs>
                    <telerik:RadTab Text="Bank Credit Details" PageViewID = "RadPageViewBankCreditDetail" > 
                    </telerik:RadTab>
                    <telerik:RadTab Text="Invoice Details" PageViewID = "RadPageViewInvoiceDetail"> 
                    </telerik:RadTab>
                    </Tabs>                                             
            </telerik:RadTabStrip >
            <telerik:RadMultiPage ID="RadMultiPage1" runat="server" Width="100%" 
                SelectedIndex="0">
                <telerik:RadPageView ID="RadPageViewBankCreditDetail" runat="server" Selected="true">
                    <div class="Control_Holder_Head"> 
                        <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Bank Credit Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                        <div class="Control_Holder"> 
                            <table class="PanelTable">
                                <tr>
                                    <td style="width:200px;" align = "right" >
                                        <asp:Label ID="lblBank" runat="server" Text="Bank"></asp:Label>
                                        </td> 
                                    <td style="width:300px;">
                                        <telerik:RadComboBox ID="cmbBank" runat="server" SkinID="Finance_Mid_Combo">
                                        </telerik:RadComboBox>
                                    </td>
                                    <td style="width:200px;" align="right" >
                                        &nbsp;</td>
                                    <td style="width:300px;">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td align = "right" >
                                        <asp:Label ID="lblCurrencyCap" runat="server" Text="Currency"></asp:Label>
                                    </td> 
                                    <td>
                                        <asp:Label ID="lblCurrency" runat="server" CssClass ="LabelAsTextBox" SkinID="Finance_Mid_Text" ></asp:Label>
                                    </td>
                                    <td align="right" >
                                        <asp:Label ID="lblLimitCap" runat="server" Text="Limit"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblLimit" runat="server" CssClass ="LabelAsTextBox" SkinID="Finance_Mid_Text" ></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align = "right" >
                                        <asp:Label ID="lblUsedCap" runat="server" Text="Used"></asp:Label>
                                    </td> 
                                    <td>
                                        <asp:Label ID="lblUsed" runat="server" CssClass ="LabelAsTextBox" SkinID="Finance_Mid_Text" ></asp:Label>
                                    </td>
                                    <td align="right" >
                                        <asp:Label ID="lblBalanceAvaliableCap" runat="server" Text="Balance avaliable (Current)"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBalanceAvaliable" runat="server" CssClass ="LabelAsTextBox" SkinID="Finance_Mid_Text" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                     </div>
                     <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="Label2" runat="server" Text="Other Date Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td style="width:200px;" align = "right" >
                                <asp:Label ID="lblRequestDate" runat="server" Text="Request Date"></asp:Label>
                                </td> 
                            <td style="width:300px;">
                                <telerik:RadDatePicker ID="RadDatePicker2" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                            <td style="width:200px;" align="right" >
                                <asp:Label ID="lblRequestNumber" runat="server" Text="Request number"></asp:Label>
                            </td>
                            <td style="width:300px;">
                                <telerik:RadTextBox ID="txtRequestNumber" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblIssueDate" runat="server" Text="Issue date"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpIssueDate" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblUsancePeriodDays" runat="server" Text="Usance period (Days)"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="dtpUsancePeriodDays" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblLastShipmentDate" runat="server" Text="Last shipment date"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpLastShipmentDate" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblShipmentExtDate" runat="server" Text="Shipment ext date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpShipmentExtDate" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblNegotiationDate" runat="server" Text="Negotiation date"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpNegotiationDate" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblNegotiationExtDate" runat="server" Text="Negotiation ext date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpNegotiationExtDate" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblMaturityDate" runat="server" Text="Maturity date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpMaturityDate" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblParticulars" runat="server" Text="Particulars"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            </telerik:RadPageView>
            <telerik:RadPageView ID="RadPageViewInvoiceDetail" runat ="server">
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSection2" runat="server" Text="Invoice Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td style="width:200px;" align = "right" >
                                <asp:Label ID="lblCompanyInvoice" runat="server" Text="Company"></asp:Label>
                                </td> 
                            <td style="width:300px;">
                                <telerik:RadComboBox ID="cmbCompanyInvoice" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td style="width:200px;" align="right" >
                                <asp:Label ID="lblCurrencyInvoice" runat="server" Text="Currency"></asp:Label>
                            </td>
                            <td style="width:300px;">
                                <telerik:RadComboBox ID="cmbCurrencyInvoice" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblInvoiceDateFrom" runat="server" Text="Invoice date from"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpInvoiceDateFrom" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblInvoiceDateTo" runat="server" Text="Invoice date to"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpInvoiceDateTo" runat="server" Width="210px">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblInvoiceNoFrom" runat="server" Text="Invoice no from"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtInvoiceNoFrom" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblInvoiceNoTo" runat="server" Text="Invoice no to"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="InvoiceNoTo" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                        </tr>
                                                <tr>
                            <td align="right">
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                            <td align="right">
                                &nbsp;</td>
                            <td align="right">
                                <asp:Button ID="btnGetDetails" runat ="server" CssClass ="Button" Text ="Get Details" Width="122px"/><asp:Button />  
                            </td>
                        </tr>

                    </table>
                </div>
            </div>            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblInvoiceDetails" runat="server" Text="Invoice Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid 
                                    ID ="grdInvoiceDetailsInformation" 
                                    OnNeedDataSource="grdInvoiceDetailsInformation_NeedDataSource"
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
                                            <telerik:GridBoundColumn DataField = "Company" HeaderText="Company" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "InvoiceNumber" HeaderText="Invoice Number" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "InvoiceDate" HeaderText="Invoice Date" DataType="System.Boolean" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Amount" HeaderText="Amount" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "DueDate" HeaderText="Due Date" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "SettlementAmount" HeaderText="Settlement Amount" DataType="System.String" HeaderStyle-Width="150px"/>
                                           
                                            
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
            </telerik:RadPageView>
            </telerik:RadMultiPage>
            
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
