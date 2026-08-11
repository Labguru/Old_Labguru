<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_orderbooking.aspx.cs" Inherits="DentaSoft.SalesDistribution.pg_sd_orderbooking" Theme="MetaCubeSkin" StylesheetTheme ="SalesDistributionSkin"  %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title></title>
   <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    
</head>
<body id="body1" runat="server">
    <form id="frmTSalesQuotation" runat="server">
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="ajxmngr" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img alt ="" src="../Image/SalesDistribution_Screen_Image.gif" />
                    </td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text=" Order booking description are required "></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" vspace="-20px" />
                    </td>
                </tr>
            </table>
            <br />
            <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="SalesDistribution_Tiny_Text_For_RecordCount"
                            DataType="System.Int32" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true"><NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                        </telerik:RadNumericTextBox>
                        <%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_Top" runat="server">
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="40px" CommandName="Print" />
                        <asp:Button ID="btnSaveAndPrint_Top" runat="server" Text="Save & Print" CssClass="Operation_Button"
                            Width="85px" CommandName="SaveAndPrint" ValidationGroup="SavingValidation" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnAuthorize_Top" runat="server" Text="Authorize" CssClass="Operation_Button"
                            Width="70px" CommandName="Authorize"/>
                        <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndAuthorize" />
                        <asp:Button ID="btnReverse_Top" runat="server" Text="Reverse" CssClass="Operation_Button"
                            Width="55px" CommandName="Reverse" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" />
                        <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnCancel_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" onclick="btnClear_Click" CommandName="Clear" />
                        <asp:Button ID="btnExit_Top" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px"
                            CommandName="Exit" OnClick="btnExit_Click" />
                            </asp:Panel>
                </td>
            </tr>
        </table>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Order Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td style = "width:150px;" align = "right" >
                              <asp:Label ID="lblSaleType" runat="server" Text="Sale Type"></asp:Label>
                              
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbSaleType" runat="server" Width="225px">
                                </telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingType" runat="server" Width="225px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblOrderDate" runat="server" Text="Order Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpOrderDate" runat="server" Width="225px">
                                </telerik:RadDatePicker>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblOrderNumber" runat="server" Text="Order number"></asp:Label>
                                
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrderNumber" runat="server" Width="221px">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td align = "left">
                                <telerik:RadComboBox ID="cmbCustomerCode" runat="server" Width = "225px">
                                </telerik:RadComboBox>
                            </td>
                            <td align = "right" >
                            <asp:Label ID="lblSalePerson" runat="server" Text="Sale person" ></asp:Label>
                                
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtContactPerson" runat="server" Width="221px">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                
                            </td>
                            <td align = "left">
                            <asp:CheckBox  ID="chkAdvanceRequired" runat ="server" Text="Advance Required">
                            </asp:CheckBox>
                            </td>
                           <td align = "right">
                                <asp:Label ID="lblOrgnazationunit" runat="server" Text="Orgnazation unit [plant]"></asp:Label>    
                            </td>
                            <td align = "left">
                            <telerik:RadComboBox ID="cmbOrgnazationunit" runat ="server" Width ="225px">
                            </telerik:RadComboBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Pay Term Details" SkinID= "SectionHeaderLabe2" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td style = "width:150px;" align = "right">
                                <asp:Label ID="lblPayTerm" runat="server" Text="Pay term"></asp:Label>
                            </td>
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbPayTerm" runat="server" Width="225px" >
                                </telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right">
                                
                            </td>
                            <td>
                                
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                            <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD"></asp:Label>
                              </td>
                            <td align="left">
                                <telerik:RadComboBox ID="cmbGroupTCD" runat="server" Width="225px">
                                </telerik:RadComboBox>
                              </td>
                            <td align="right">
                                <asp:Label ID="lblPriceList0" runat="server" Text="Price list"></asp:Label>
                            </td>
                            <td align="left">
                                <telerik:RadComboBox ID="cmbPriceList0" runat="server" Width="225px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency"></asp:Label>
                            </td>
                            <td align="left">
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" Width="225px">
                                </telerik:RadComboBox>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblExchangeRate" runat="server" Text="Exchange rate"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtExchangeRate" runat="server" Width="221px">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                &nbsp;</td>
                            <td align="left">
                                &nbsp;</td>
                        </tr>
                    </table>
                </div>
            </div>
             <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Receipt Details- Customer Avance" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td style = "width:150px;" align = "right">
                                <asp:Label ID="lblAdvanceType" runat="server" Text="Advance type"></asp:Label>
                            </td>
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbAdvanceType" runat="server" Width="225px">
                                </telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right">
                                <asp:Label ID="lblAdvancevalue" runat="server" Text="Advance value"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbAdvancevalue" runat="server" Width="225px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblReceiptNumber" runat="server" Text="Receipt number"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadComboBox ID="cmbReceiptNumber" runat="server" Width = "225px">
                                </telerik:RadComboBox>
                            </td>
                            <td  align = "right" >
                                <asp:Label ID="lblReceiptDate" runat="server" Text="Receipt date"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpReceiptDate" runat="server" Width = "190px">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblReceiptRoute" runat="server" Text="Receipt route" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbReceiptRoute" runat="server" Width = "225px">
                                </telerik:RadComboBox>
                            </td>
                             <td align = "right">
                                <asp:Label ID="lblReceiptmode" runat="server" Text="Receipt mode" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbReceiptmode" runat="server" Width = "225px">
                                </telerik:RadComboBox>
                            </td>
                          
                           
                        </tr>
                        <tr>
                          <td align = "right" >
                                <asp:Label ID="lblbankcash" runat="server" Text="Bank / cash" ></asp:Label>
                            </td> 
                             <td>   <telerik:RadComboBox ID="cmbBankCash" runat="server" Width="225px">
                                    </telerik:RadComboBox>
                               </td>
                            <td align = "right" >
                                <asp:Label ID="lblUnadjustedBalance" runat="server" Text="Unadjusted balance" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="cmbUnadjustedBalance" runat="server" CssClass="LabelAsTextBox" Width="221px">
                                </telerik:RadTextBox>
                            </td>
                                                      
                       </tr>
                          <tr>
                              <td align = "right" >
                                <asp:Label ID="lblReceiptamout" runat="server" Text="Receipt amout" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtReceiptamout" runat="server" CssClass="LabelAsTextBox" Width="221px">
                                </telerik:RadTextBox>
                            </td>
                            <td  align = "right" >
                                <asp:Label ID="lblRemarkReceipt" runat="server" Text="Remark" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtAdjustedAmount" runat="server" Width = "221px">
                                </telerik:RadTextBox>
                            </td>
                          
                          </tr>
                        
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Value Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td>
                                <telerik:RadTextBox ID="txtValueDetails" runat="server" 
                                TextMode = "MultiLine" Width = "880px" Height = "50px"> 
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader5" runat="server" Text="Item Price Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid 
                                    ID ="grdPriceDetail" 
                                    runat ="server" 
                                    SkinID="SalesDistribution_Grid"
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="PriceDetail_NeedDataSource"
                                    GridLines="Both"
                                    Width="880px"
                                    PageSize = "3" Height="320px"
                                    HeaderStyle-HorizontalAlign = "Center"
                                    HeaderStyle-VerticalAlign = "Middle"> 
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                            <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" 
                                                DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" >
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" 
                                                DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" >
                                            </telerik:GridCheckBoxColumn>                                           
                                            <telerik:GridBoundColumn DataField = "ItemCode" HeaderText="[ Item Code ]" DataType="System.Double" HeaderStyle-Width="100px" />                                            
                                            <telerik:GridBoundColumn DataField = "ItemDesc" HeaderText="Item Desc" DataType="System.short" HeaderStyle-Width="75px"/>
                                            <telerik:GridBoundColumn DataField = "UOM" HeaderText="UOM" DataType="System.String" HeaderStyle-Width="75px"/>
                                            <telerik:GridBoundColumn DataField = "StandardCost" HeaderText="Standard Cost" DataType="System.Double" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField = "Quantity" HeaderText="Quantity" DataType="System.short" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField = "Rate" HeaderText="Rate" DataType="System.String" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField = "Pricelist" HeaderText="Price List" DataType="System.Double" HeaderStyle-Width="75px"/>                                            
                                            <telerik:GridBoundColumn DataField = "Basicamount" HeaderText="Basic Amount" DataType="System.short" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "Frequency" HeaderText="Frequency" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Unit" HeaderText="Unit" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Shift" HeaderText="Shift" DataType="System.short" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "EffectiveFrom" HeaderText="EffictiveFrom" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "TotalQuantity" HeaderText="Unit" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "BalanceQuantity" HeaderText="Balance Quantity" DataType="System.short" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "Purchaseorganization" HeaderText="Purchase organization [Plant]" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "InstockQuantity" HeaderText="In Stock Quantity" DataType="System.String" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" DataType="System.short" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "GroupTDC" HeaderText="GroupTDC" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Remarks" HeaderText="Remarks" DataType="System.String" HeaderStyle-Width="150px"/>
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
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderOptionalLink" runat="server" Text="Optional Link" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnSpecifyTCDForDocument" runat="server">Specify TCD for Document</asp:LinkButton>    
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAdditionalInformation" runat="server">Additional Information</asp:LinkButton>    
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnSpecifyTCDForItem" runat="server">Specify TCD For Item</asp:LinkButton>    
                            </td>                            
                        </tr>
                    </table>
                 </div>
             </div>
            <div class="Control_Holder_Head">
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Data History" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td align="right" style="width: 20%">
                                <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCreatedBy" runat="server" ></asp:Label>
                            </td>
                            <td align="right" style="width: 35%">
                                <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCreationDate" runat="server" ></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="lblModifyBy" runat="server" ></asp:Label>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="lblModificationDate" runat="server" ></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" AutoPostBack="true" 
                                DataType="System.Int32" OnTextChanged="txtRecord_TextChanged" 
                                SkinID="SalesDistribution_Tiny_Text_For_RecordCount">
                            </telerik:RadNumericTextBox>
<%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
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
