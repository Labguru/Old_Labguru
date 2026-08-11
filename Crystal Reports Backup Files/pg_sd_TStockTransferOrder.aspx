
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_TStockTransferOrder.aspx.cs" Inherits="DentaSoft.SalesDistribution.pg_sd_TStockTransferOrder" Theme="MetaCubeSkin" StylesheetTheme = "SalesDistributionSkin" %>

<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>

     <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server"></telerik:RadScriptBlock>
    
</head>
<body id="body1" runat="server">
    <form id="frmTStockTransferOrder" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="ajxmngr" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/SalesDistribution_Screen_Image.gif" />
                    </td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[STOCK TRANSFER ORDER] : This activity allows you to create stock transfer orders for transferring stocks from one warehouse to another within the same OU or to a warehouse at a different OU, based on requirements. Stock transfer order is raised at a shipping point login OU for shipping stocks to one or more warehouses. The system captures the shipping location and receiving location, the respective warehouses to which the stocks have to be shipped and the quantity of items to be sent. You can also check the availability of the stock before creating the stock transfer order."></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" vspace="-20px" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Stock Transfer Order Detail" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td style = "width:180px;" align = "right" >
                                <asp:Label ID="lblOrderType" runat="server" Text="Order type"></asp:Label>
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbOrderType" runat="server" SkinID="SalesDistribution_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td style = "width:150px;" align = "right" >
                                <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="SalesDistribution_Mid_Combo"></telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblOrderNo" runat="server" Text="Order no"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbOrderNo" runat="server" SkinID="SalesDistribution_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblOrderDate" runat="server" Text="Order date"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker  SkinID="SalesDistribution_Mid_DTP" ID="dtpOrderDate" runat="server"></telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Reference entry number"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox SkinID="SalesDistribution_Mid_Text" ID="txtReferenceEntryNumber" runat="server" ></telerik:RadTextBox> 
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry Date"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadDatePicker  SkinID="SalesDistribution_Mid_DTP" ID="dtpEntryDate" runat="server" ></telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblRefDocType" runat="server" Text="Ref doc type" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbRefDocType" runat="server" SkinID="SalesDistribution_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblRefDocNo" runat="server" Text="Ref doc no" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbRefDocNo" runat="server" SkinID="SalesDistribution_Mid_Combo"></telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right" >
                                <asp:Label ID="lblShippingPoint" runat="server" Text="Shipping point"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbShippingPoint" runat="server" SkinID="SalesDistribution_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td  align = "right" >
                                <asp:Label ID="lblReceivingPoint" runat="server" Text="Receiving point"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbReceivingPoint" runat="server" SkinID="SalesDistribution_Mid_Combo"></telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblParticulars" runat="server" Text="Particulars" ></asp:Label>
                            </td> 
                            <td colspan = "3" >
                                <telerik:RadTextBox SkinID="SalesDistribution_Mid_Remark_Text" ID="txtParticulars" runat="server"></telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Specify Kit Detail" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td style = "width:180px;" align = "right" >
                                <asp:Label ID="lblKit" runat="server" Text="Kit" ></asp:Label>
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbKit" runat="server" SkinID="SalesDistribution_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td style = "width:150px;" align = "right" >
                                <asp:Label ID="lblQuantity" runat="server" Text="Quantity" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtQuantity" runat="server" SkinID="SalesDistribution_Mid_Text"></telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right" >
                                
                            </td> 
                            <td>
                                
                            </td>
                            <td  align = "right" >
                                
                            </td> 
                            <td align="right">
                                <asp:Button ID="Button8" runat="server" Text="Constitients" CssClass = "Button"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Order Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid 
                                    ID ="grdOrderDetails" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="OrderDetails_NeedDataSource"
                                    GridLines="Both"
                                       SkinID="SalesDistribution_Grid"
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
                                            <telerik:GridBoundColumn DataField = "KitCode" HeaderText="Kit Code" DataType="System.short" HeaderStyle-Width="100px"  />
                                            <telerik:GridBoundColumn DataField = "ItemCode" HeaderText="[ Item Code ]" DataType="System.short" HeaderStyle-Width="100px"  />
                                            <telerik:GridBoundColumn DataField = "ItemDescription" HeaderText="Item Description" DataType="System.Double" HeaderStyle-Width="250px" />
                                            <telerik:GridBoundColumn DataField = "UOM" HeaderText="UOM" DataType="System.short" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "RequiredQty" HeaderText="Required Qty" DataType="System.Double" HeaderStyle-Width="100px" />                                            
                                            <telerik:GridBoundColumn DataField = "RequiredDate" HeaderText="Required Date" DataType="System.short" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField = "PendingQty" HeaderText="Pending Qty" DataType="System.String" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField = "ShippingWHCode" HeaderText="Shipping WH Code" DataType="System.Double" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "ReceivingWHCode" HeaderText="Receiving WH Code" DataType="System.short" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "StockAvailabel" HeaderText="Stock Availabel" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Remark" HeaderText="Remark" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "CreatedBy" HeaderText="Created By" DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "ModifyBy" HeaderText="Modify By" DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"/>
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
            <%--<div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderOptionalLink" runat="server" Text="Optional Link" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnPackslip" runat="server">Packslip</asp:LinkButton>    
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAdditionalInformation" runat="server">Additional Information</asp:LinkButton>    
                            </td>
                        </tr>
                    </table>
                 </div>
             </div>--%>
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
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="SalesDistribution_Tiny_TextBox_For_RecordCount" DataType="System.Int32"><NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " /></telerik:RadNumericTextBox>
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
