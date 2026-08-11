<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_TBankCashDetail.aspx.cs" Inherits="DentaSoft.Account.pg_fi_acc_TBankCashDetail" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
       
</head>
<body id="body1" runat="server">
    <form id="frmTBankCashDetail" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[BANK CASH DETAIL] : "></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <telerik:RadTabStrip 
                ID="RadTabStrip1" 
                runat="server" 
                MultiPageID ="RadMultiPage1"
                >       
                <Tabs>
                    <telerik:RadTab Text="Bank Details Definition" PageViewID = "RadPageViewBankDetail" > 
                    </telerik:RadTab>
                    <telerik:RadTab Text="Cash Details Definition" PageViewID = "RadPageViewCashDetail"> 
                    </telerik:RadTab>
                    </Tabs>                                             
            </telerik:RadTabStrip >
            <telerik:RadMultiPage ID="RadMultiPage1" runat="server" Width="100%">
                <telerik:RadPageView ID="RadPageViewBankDetail" runat="server" Selected="true">
                    
                    <div class="Control_Holder_Head"> 
                        <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Back / Cash Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                        <div class="Control_Holder">
                                <table class ="PanelTable">
                                    <tr>
                                        <td class="trWidth" align = "right" >
                                            <asp:Label ID="lblbankReference" runat="server" Text="Bank reference"></asp:Label>
                                        </td> 
                                        <td>
                                            <telerik:RadComboBox ID="cmbbankReference" runat="server" SkinID="Finance_Max_Combo">
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align = "right" >
                                            <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                                        </td> 
                                        <td>
                                            <telerik:RadTextBox 
                                                ID="txtCode" runat="server"  SkinID="Finance_Mid_Text">
                                            </telerik:RadTextBox> 
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align = "right" >
                                            <asp:Label ID="lblBankName" runat="server" Text="Bank name"></asp:Label>
                                        </td> 
                                        <td>
                                            <telerik:RadTextBox 
                                                ID="txtBankName" runat="server"  SkinID="Finance_Mid_Text">
                                            </telerik:RadTextBox> 
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align = "right" >
                                            <asp:Label ID="lblBankClearingNo" runat="server" Text="Bank clearing no."></asp:Label>
                                        </td> 
                                        <td>
                                            <telerik:RadTextBox 
                                                ID="txtBankClearingNo" runat="server"  SkinID="Finance_Mid_Text">
                                            </telerik:RadTextBox> 
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        
                        <div class="Control_Holder_Head"> 
                            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Address & Contact Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                            <div class="Control_Holder">
                                <table class ="PanelTable" border = "0">
                                    <tr>
                                        <td align = "right" style = "width:14%;" >
                                            <asp:Label ID="lblAddressclass" runat="server" Text="Address class"></asp:Label>
                                        </td> 
                                        <td style = "width:25%">
                                            <telerik:RadComboBox ID="cmbAddressclass" runat="server" SkinID="Finance_Mid_Combo">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td style = "width:14%;" align = "right" >
                                            <asp:Label ID="lblContactclass" runat="server" Text="Contact class"></asp:Label>
                                        </td> 
                                        <td style = "width:25%">
                                            <telerik:RadComboBox ID="cmbContactclass" runat="server" SkinID="Finance_Mid_Combo">
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                </table>
                                
                                <table class="PanelTable">
                                    <tr>
                                        <td >
                                            <telerik:RadGrid 
                                                ID ="grdAddressInformation" 
                                                OnNeedDataSource="grdAddressInformation_NeedDataSource"
                                                runat ="server" 
                                                AutoGenerateColumns="false" 
                                                GridLines="None"
                                                Width="400px" Height="200px">
                                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                                    <Columns >
                                                        <telerik:GridBoundColumn DataField = "InformationType" HeaderText="Information Type" DataType="System.Int16" HeaderStyle-Width="50px" />
                                                        <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.Int16" HeaderStyle-Width="100px" />
                                                    </Columns>
                                                </MasterTableView>
                                                <ClientSettings>
                                                    <Scrolling AllowScroll="true" UseStaticHeaders="true">
                                                    </Scrolling>
                                                </ClientSettings>
                                            </telerik:RadGrid>
                                        </td>
                                        <td >
                                            <telerik:RadGrid 
                                                ID ="grdContactInformation" 
                                                OnNeedDataSource="grdContactInformation_NeedDataSource"
                                                runat ="server" 
                                                AutoGenerateColumns="false" 
                                                GridLines="None"
                                                Width="400px"
                                                Height="200px">
                                                
                                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                                    <Columns >
                                                        <telerik:GridBoundColumn DataField = "InformationType" HeaderText="Information Type" DataType="System.Int16" HeaderStyle-Width="50px" />
                                                        <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.Int16" HeaderStyle-Width="100px" />
                                                    </Columns>
                                                </MasterTableView>
                                                
                                                <ClientSettings>
                                                    <Scrolling AllowScroll="true" UseStaticHeaders="true"/>
                                                </ClientSettings>
                                                
                                                <PagerStyle AlwaysVisible="true" />
                                            </telerik:RadGrid>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        
                        <div class="Control_Holder_Head"> 
                            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Bank Book Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                            <div class="Control_Holder">
                                <table class="PanelTable">
                                    <tr>
                                        <td >
                                            <telerik:RadGrid 
                                                ID ="grdBankBookInformation" 
                                                OnNeedDataSource="grdBankBookInformation_NeedDataSource"
                                                runat ="server" 
                                                AllowPaging = "true" 
                                                AutoGenerateColumns="false" 
                                                GridLines="None"
                                                Width="880px" SkinID="Finance_Grid"
                                                PageSize = "10"
                                                OnPreRender="grdBankBookInformation_PreRender">
                                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle" EditMode="InPlace">
                                                    <Columns >
                                                        <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" DataType="System.Boolean" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle"/>
                                                        <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" DataType="System.Boolean" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle"/>
                                                        <telerik:GridBoundColumn DataField = "Company" HeaderText="Company" DataType="System.Double" HeaderStyle-Width = "200px"/>
                                                        <telerik:GridBoundColumn DataField = "BankCode" HeaderText="Bank Code" DataType="System.Int16" HeaderStyle-Width = "200px"/>
                                                        <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.Int16" HeaderStyle-Width = "200px"/>
                                                        <telerik:GridBoundColumn DataField = "BankAccountNo" HeaderText="Bank Account No" DataType="System.Int16" HeaderStyle-Width = "200px"/>
                                                        <telerik:GridDropDownColumn ListTextField="description" DataField = "AccountType" HeaderText="Account Type" DataType="System.Int16" HeaderStyle-Width = "200px" DataSourceID="SqlDataSource1" DropDownControlType="DropDownList"/>
                                                        <telerik:GridBoundColumn DataField = "Currency" HeaderText="Currency" DataType="System.Double" HeaderStyle-Width = "200px"/>
                                                        <telerik:GridBoundColumn DataField = "CreaditLimit" HeaderText="Creadit Limit" DataType="System.Double" HeaderStyle-Width = "200px"/>
                                                    </Columns>
                                                </MasterTableView>
                                                <ClientSettings>
                                                    <Scrolling AllowScroll="true" UseStaticHeaders="true">
                                                    </Scrolling>
                                                </ClientSettings>
                                                <PagerStyle AlwaysVisible="true" />
                                            </telerik:RadGrid>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </telerik:RadPageView>
                    
                    <telerik:RadPageView ID="RadPageViewCashDetail" runat="server">
                        <div class="Control_Holder_Head"> 
                            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Search Criteria" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                            <div class="Control_Holder">
                                <table class ="PanelTable">
                                    <tr>
                                        <td style="width:15%" align = "right" >
                                            <asp:Label ID="lblCashCodeFrom" runat="server" Text="Cash Code From"></asp:Label>
                                        </td> 
                                        <td>
                                            <telerik:RadTextBox ID="txtBankName1" runat="server"  SkinID="Finance_Mid_Text">
                                            </telerik:RadTextBox> 
                                        </td> 
                                        <td style="width:15%" align = "right" >
                                            <asp:Label ID="lblCashCodeTo" runat="server" Text="Cash Code To"></asp:Label>
                                        </td> 
                                        <td>
                                            <telerik:RadTextBox ID="txtCashCodeTo" runat="server"  SkinID="Finance_Mid_Text">
                                            </telerik:RadTextBox> 
                                        </td> 
                                     </tr>
                                     <tr>
                                        <td style="width:15%" align = "right" >
                                            <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                                        </td> 
                                        <td>
                                            <telerik:RadTextBox ID="txtDescription" runat="server"  SkinID="Finance_Mid_Text">
                                            </telerik:RadTextBox> 
                                        </td>
                                        <td align = "right" >
                                            <asp:Label ID="lblCurrency" runat="server" Text="Currency"></asp:Label>
                                        </td> 
                                        <td>
                                            <telerik:RadComboBox ID="cmbCurrency" runat="server"  SkinID="Finance_Mid_Combo" Filter = "Contains">
                                            </telerik:RadComboBox>
                                        </td>
                                     </tr>
                                 </table>
                            </div>
                        </div>
                        
                        <div class="Control_Holder_Head"> 
                            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader5" runat="server" Text="Cash Book Detail Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                            <div class="Control_Holder">
                                <table class ="PanelTable">
                                    <tr>
                                        <td>
                                            <telerik:RadGrid 
                                            ID ="grdCashBookDetail" 
                                            OnNeedDataSource="grdCashBookDetail_NeedDataSource"
                                            runat ="server" 
                                            AllowPaging = "true" 
                                            AutoGenerateColumns="false" 
                                            GridLines="None"
                                            Width="880px" SkinID="Finance_Grid"
                                            PageSize = "10"
                                            >
                                            <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                                <Columns >
                                                    <telerik:GridClientSelectColumn HeaderText="Select" UniqueName="Select" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign= "Center" ItemStyle-VerticalAlign = "Middle"/>
                                                    <telerik:GridBoundColumn DataField = "CashCode" HeaderText="Cash Code" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                    <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                    <telerik:GridBoundColumn DataField = "Currency" HeaderText="Currency" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                    <telerik:GridBoundColumn DataField = "FinanceBook" HeaderText="Finance Book" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                    <telerik:GridBoundColumn DataField = "Remark" HeaderText="Remark" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                    <telerik:GridBoundColumn DataField = "AccountBalance" HeaderText="Account Balance" DataType="System.String" HeaderStyle-Width = "200px"/>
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
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:METACUBEConnectionString %>" SelectCommand="select [accounttypeid], [description] 
		from [auto_fi_acc_bankcashdetail_accounttype]
		order by [description]">
        </asp:SqlDataSource>
    </form>
</body>
</html>
