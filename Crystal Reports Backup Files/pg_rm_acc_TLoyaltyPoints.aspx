<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rm_acc_TLoyaltyPoints.aspx.cs" Inherits="DentaSoft.Account.pg_rm_acc_TLoyaltyPoints" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script>
        
 
</head>
<body id="body1" runat="server">
    <form id="frmTLoyaltyPoints" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[LOYALTY POINT] : This activity allows you to view, redeem and add loyalty points for a customer.  Loyalty points are accumulated for a customer based on the sale transaction value of the invoices raised through the “Customer Direct Invoice” activity. The loyalty point is accumulated for a customer if a TCD of type loyalty is used during the customer direct invoice transaction.
There is also a provision to manually add loyalty points for a customer. The system captures the number of points, the reference document against which you want to add the loyalty points and the reason code for awarding the points to the customer."></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Search Criteria" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td style="width:200px;" align = "right" >
                                <asp:Label ID="lblCustomerFrom" runat="server" Text="Customer from"></asp:Label>
                            </td>   
                            <td style="width:300px;">
                                <telerik:RadComboBox ID="cmbCustomerFrom" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td style="width:200px;" align = "right">
                                    <asp:Label ID="lblCustomerTo" runat="server" Text="Customer to"></asp:Label>
                            </td>
                            <td style="width:300px;">
                                <telerik:RadComboBox ID="cmbCustomerTo" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>                            
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblMinimumLoyalityValue" runat="server" Text="Minimum loyality value"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtMinimumLoyalityValue" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblMaximumLoyalityValue" runat="server" Text="Maximum loyality value" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtMaximumLoyalityValue" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblMembershipIDFrom" runat="server" Text="Membership ID from" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtMembershipIDFrom" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblMembershipIDTo" runat="server" Text="Membership ID to" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtMembershipIDTo" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lbldateFrom" runat="server" Text="Date from" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpDateFrom" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblDateTo" runat="server" Text="Date to" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpDateTo" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblLoyalityUnits" runat="server" Text="Loyality units" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbLoyalityUnits" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td align = "right" >
                                
                            </td> 
                            <td align = "right">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass = "Button"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Loyalty Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid 
                                    ID ="grdLoyaltyInformation" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdLoyaltyInformation_NeedDataSource"
                                    GridLines="None"
                                    Width="880px"
                                    AllowMultiRowSelection = "true" SkinID="Finance_Grid"
                                    >
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                            <telerik:GridClientSelectColumn HeaderText="Select" UniqueName="Select" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"/>
                                            <telerik:GridBoundColumn DataField = "Date" HeaderText="Date" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "CustomerCode" HeaderText="Customer Code" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "CustomerName" HeaderText="Customer Name" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "MembershipID" HeaderText="Membership ID" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "TotalEarned" HeaderText="Total Earned" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "TotalRedeemed" HeaderText="Total Redeemed" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "Balance" HeaderText="Balance" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "Value" HeaderText="Value" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "Units" HeaderText="Units" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "RefDocumentNumber" HeaderText="Reference Document Number" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "ReasonCode" HeaderText="Reason" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "Remark" HeaderText="Remark" DataType="System.String" HeaderStyle-Width="250px"/>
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
