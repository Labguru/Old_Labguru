<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pm_acc_MTaxChargeDiscount.aspx.cs" Inherits="DentaSoft.Account.pg_pm_acc_MTaxChargrDiscount" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script> 
     
</head>
<body id="body1" runat="server">
    <form id="frmMTaxChargeDiscount" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[TAX CHARGE DISCOUNT] : "></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <div class="Control_Holder_Head">
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Account Group Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
            	<div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td style="width:200px" align = "right" >
                                <asp:Label ID="lblInvoiceNumberCap" runat="server" Text="Invoice number" ></asp:Label>
                            </td> 
                            <td style="width:300px">
                                <asp:Label ID="lblInvoiceNumber" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                            <td style="width:200px" align = "right" >
                                <asp:Label ID="lblTCDComputation" runat="server" Text="TCD computation"></asp:Label>
                            </td> 
                            <td style="width:300px">
                                <telerik:RadComboBox ID="cmbTCDComputation" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblLineNumber" runat="server" Text="Line number"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbLineNumber" runat="server" SkinID="Finance_Min_Combo">
                                </telerik:RadComboBox> 
                            </td>
                            <td align="right">
                                <asp:Label ID="lblLineAmountCap" runat="server" Text="Line amount" ></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblLineAmount" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblItemAccountCodeCap" runat="server" Text="Item account code" ></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblItemAccountCode" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblItemDescriptionCap" runat="server" Text="Item description" ></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblItemDescription" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head">
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="T / C / D Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
            	<div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid 
                                    ID ="grdTCDInformtaion" 
                                    OnNeedDataSource="grdTCDInformtaion_NeedDataSource"
                                    runat ="server" 
                                    AllowPaging = "true" 
                                    AutoGenerateColumns="false" 
                                    GridLines="None"
                                    Width="880px" SkinID="Finance_Grid"
                                    PageSize = "10"
                                    AllowMultiRowSelection="true"
                                    >

                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                            <telerik:GridClientSelectColumn ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="30px" />
                                            <telerik:GridBoundColumn DataField = "TCD" HeaderText="T/C/D" DataType="System.Boolean" HeaderStyle-Width = "150px"  />
                                            <telerik:GridBoundColumn DataField = "TCDCode" HeaderText="T/C/D Code" DataType="System.Boolean" HeaderStyle-Width = "150px" />
                                            <telerik:GridBoundColumn DataField = "TCDRate" HeaderText="TCDRate" DataType="System.Int16" HeaderStyle-Width = "150px"/>
                                            <telerik:GridBoundColumn DataField = "TaxableAmount" HeaderText="Taxable Amount" DataType="System.Int16" HeaderStyle-Width = "150px"/>
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" DataType="System.Int16" HeaderStyle-Width = "150px"/>
                                            <telerik:GridBoundColumn DataField = "TCDDescription" HeaderText="T/C/D Description" DataType="System.Double" HeaderStyle-Width = "150px"/>
                                            <telerik:GridBoundColumn DataField = "Remark" HeaderText="Remark" DataType="System.Double" HeaderStyle-Width = "150px"/>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly ="true" />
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
