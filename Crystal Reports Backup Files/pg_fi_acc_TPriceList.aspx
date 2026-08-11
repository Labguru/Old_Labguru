<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_TPriceList.aspx.cs" Inherits="DentaSoft.Finance.pg_fi_acc_TPriceList" Theme="DentaSoftSkin" StylesheetTheme = "PagesSkin"%>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script> 
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
</head>
<body>
    <form id="frmTPriceList" runat="server">
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
       
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="PRICE LIST INFORMATION"></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center" valign="middle">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/Pages_Screen_Help.gif" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="Label2" runat="server" Text="Copy From..." SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td align = "right" style = "width:170px;">
                                <asp:Label ID="lblPSCode" runat="server" Text="Price list"></asp:Label>    
                            </td> 
                            <td style = "width:260px;">
                                <telerik:RadTextBox SkinID="Pages_Mid_Text" ID="txtPSCode" runat="server">
                                </telerik:RadTextBox >
                                &nbsp; <asp:ImageButton  ID="ImageButton6" runat="server" ImageUrl="../Image/Component_Search.png"/>
                            </td>
                            <td align = "right" style = "width:120px;">
                                <asp:Label ID="lblPSDescription" runat="server" Text="Description" ></asp:Label>    
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Description_Text" ID="txtPSDescription" runat="server">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                       
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Price List Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                       
                        <tr>
                            <td align = "right" style="width:170px">
                                <asp:Label ID="lblPriceListCode" runat="server" Text="Price list code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td> 
                            <td style="width:260px">
                                <telerik:RadTextBox SkinID="Pages_Mid_Text" ID="txtPriceListCode" runat="server" ></telerik:RadTextBox>
                                &nbsp;
                                <asp:ImageButton ID="imgbtnPriceList" runat="server" ImageUrl="../Image/Component_Search.png"/>
                                <asp:RequiredFieldValidator ID="rqfvPriceListCode" runat="server" 
                                    ControlToValidate="txtPriceListCode" Display="None"
                                    SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                        
                            <td  align = "right" style="width:120px">
                                <asp:Label ID="lblDescription" runat="server" Text="Description"  SkinID="RequiredAndUniqueField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Max_Text" ID="txtDescription" runat="server" ></telerik:RadTextBox>
                                 <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" 
                                    ControlToValidate="txtDescription" Display="None"
                                    SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblPriceListType" runat="server" Text="Price list type" ></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadComboBox ID="cmbPriceListType" runat="server" SkinID="Pages_Mid_Combo" MarkFirstMatch="true" Filter="Contains" DataSourceID="SqlDataSource1" DataTextField="Description" DataValueField="PricelisttypeID"></telerik:RadComboBox>
                                 <asp:RequiredFieldValidator ID="rqfvPriceListType" runat="server" 
                                    ControlToValidate="cmbPriceListType" Display="None"
                                    SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                               
                            </td>
                            
                        </tr>
                       
                    </table>
                </div>
            </div>
           <%-- <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Default Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td  align = "right" style="width: 150px">
                                <asp:Label ID="lblReferencePriceList" runat="server" Text="Reference price list" ></asp:Label>
                            </td> 
                            <td style="width: 248px">
                                <telerik:RadTextBox ID="txtReferencePriceList" runat="server" 
                                    SkinID="Pages_Mid_Text" AutoPostBack="True" ></telerik:RadTextBox>
                                &nbsp;
                                <asp:ImageButton ID="imgbtnAssetClassDefination" runat="server" ImageUrl="../Image/Component_Search.png" />
                                <asp:HiddenField ID="hdfReferencePriceList" runat="server" />
                                 <asp:RequiredFieldValidator ID="rqfvReferencePriceList" runat="server" 
                                    ControlToValidate="txtReferencePriceList" Display="None"
                                    SetFocusOnError="True" ValidationGroup="GetDetailValidation">
                                </asp:RequiredFieldValidator>
                            </td>
                        
                            <td align = "right"style="width: 130px" >
                                <asp:Label ID="lblReferencePriceListDescription" runat="server" Text="Description" ></asp:Label>
                            </td> 
                            <td>
                               <telerik:RadTextBox ID="txtReferencePriceListDescription" runat="server" SkinID="Pages_Description_Text"></telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblPriceFactor" runat="server" Text="Price factor" ></asp:Label>    
                            </td> 
                            <td>
                                <telerik:RadNumericTextBox SkinID="Pages_Mid_TextBox" ID="txtPriceFactor" runat="server"></telerik:RadNumericTextBox>
                                 <asp:RequiredFieldValidator ID="rqfvPriceFactor" runat="server" 
                                    ControlToValidate="txtPriceFactor" Display="None"
                                    SetFocusOnError="True" ValidationGroup="GetDetailValidation">
                                </asp:RequiredFieldValidator>
                            </td>
                       
                            <td align = "right" >
                                <asp:Label ID="lblRoundOf" runat="server" Text="Round of" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbRoundOf" runat="server" SkinID="Pages_Max_Combo"></telerik:RadComboBox>
                                 <asp:RequiredFieldValidator ID="rqfvRoundOf" runat="server" 
                                    ControlToValidate="cmbRoundOf" Display="None"
                                    SetFocusOnError="True" ValidationGroup="GetDetailValidation">
                                </asp:RequiredFieldValidator>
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
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get detail" 
                                    CssClass="Button" onclick="btnGetDetail_Click" ValidationGroup="GetDetailValidation" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>--%>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Item Price Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td >
                            <telerik:RadGrid ID="grdItemInformation"
                                runat="server" 
                                AutoGenerateColumns="false"
                                AllowPaging="true"
                                Width="880px"                            
                                SkinID="Pages_Grid"
                                PageSize="10"
                                OnPreRender="grdItemInformation_PreRender" 
                                GridLines="Both" 
                                OnNeedDataSource="grdItemInformation_NeedDataSource"
                                AllowCustomPaging="true" 
                             ><%--
                                OnPreRender="grdItemInformation_PreRender"
                                OnItemCreated="grdItemInformation_ItemCreated"
                                OnItemDataBound="grdItemInformation_ItemDataBound"
                                OnPageIndexChanged="grdItemInformation_PageIndexChanged"
                                OnItemCommand="grdItemInformation_ItemCommand"--%>
                              <PagerStyle Mode="NumericPages" Visible="false"/>
                                 <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
                                    <Columns>
                                            <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" DataType="System.Boolean" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" />
                                            <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" DataType="System.Boolean" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" />
                                            <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode#" HeaderText="Product Code" DataType="System.String" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="Product"  UniqueName="Product" HeaderText="Product Description" DataType="System.String" HeaderStyle-Width="190px" ItemStyle-Width="190px"/>
                                            <telerik:GridDropDownColumn DataField = "Currency" UniqueName="Currency"  HeaderText="Currency" DataType="System.String" HeaderStyle-Width="150px"  ListTextField="Description" ListValueField="Currency"></telerik:GridDropDownColumn>
                                            <telerik:GridNumericColumn DataField = "Rate" UniqueName="Rate#"  HeaderText="Rate" HeaderStyle-Width="150px" DataType="System.Decimal" NumericType="Number" HeaderStyle-Font-Bold="true"/>
                                            <telerik:GridBoundColumn DataField="EffectiveFrom" HeaderText="Effective From"   HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField="EffectiveTo" HeaderText="Effective To"   HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField = "PriceListDetailID" UniqueName="PriceListDetailID" HeaderStyle-Width="100px" Visible="false"  ReadOnly="true"/>
                                            <telerik:GridBoundColumn DataField = "PriceListID" UniqueName="PriceListID" HeaderText="PriceListID" HeaderStyle-Width="100px" Visible="false" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField = "ProductID" UniqueName="ProductID" HeaderText="ProductID" HeaderStyle-Width="100px" Visible="false"/>
                                            <telerik:GridBoundColumn DataField = "UOMID" UniqueName="UOMID" HeaderText="UOMID" HeaderStyle-Width="100px" Visible="false"/>
                                        </Columns>
                                    </MasterTableView>
                                     <ClientSettings AllowKeyboardNavigation="true" >
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>  <%--<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="true" FrozenColumnsCount="2"></Scrolling>--%>
                                            <Selecting AllowRowSelect="true" />
                                            <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                                        </ClientSettings>
                                </telerik:RadGrid>
                                 <%--<asp:CompareValidator ID="cvRate" runat="server"  Display="None" SetFocusOnError="True"></asp:CompareValidator>--%>
                                 <%--<asp:CompareValidator ID="cvQuantity" runat="server" Display="None" SetFocusOnError="True" ErrorMessage="qty" ControlToCompare="tx"></asp:CompareValidator>--%>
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
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" SkinID="QualityManagement_Navigate_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="Pages_Min_TextBox" DataType="System.Int32"></telerik:RadNumericTextBox>
<%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                            <asp:Label ID="Label1" Height = "16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height = "16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server" onclick="lnkbtnNext_Click" Text =">" SkinID="QualityManagement_Navigate_Button" CommandName="Next"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server" onclick="lnkbtnGo_Click" Text="Go" SkinID="QualityManagement_Navigate_Button" CommandName="GoToRecord"></asp:LinkButton> 
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button" Width="55px" SkinID="QualityManagement_Operation_Button" CommandName = "Refresh" onclick="btnRefresh_Click"/>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button" Width="50px" SkinID="QualityManagement_Operation_Button" CommandName = "Search" onclick="btnSearch_Click"/> <%--OnClientClick="ShowConfirmation()"--%>
                            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button" Width="40px" SkinID="QualityManagement_Operation_Button" CommandName = "Print"/>
                            <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button" Width="85px" SkinID="QualityManagement_Operation_Button" CommandName = "SaveAndPrint" ValidationGroup="SavingValidation"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button" Width="70px" SkinID="QualityManagement_Operation_Button" CommandName="Authorize"/>
                            <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button" Width="87px" SkinID="QualityManagement_Operation_Button" CommandName="SaveAndAuthorize"/>
                            <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button" Width="55px" SkinID="QualityManagement_Operation_Button" CommandName="Reverse"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px" SkinID="QualityManagement_Operation_Button" ValidationGroup="SavingValidation" OnClick ="btnSave_Click" CommandName = "Save"/>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Width="45px" SkinID="QualityManagement_Operation_Button" onclick="btnDelete_Click" CommandName="Delete"/>
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="Operation_Button" Width="45px" SkinID="QualityManagement_Operation_Button" onclick="btnCancel_Click" CommandName="Cancel"/>
                            <%--OnClientClick="PromptMsg()"--%></asp:Panel>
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
                            <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetDetailValidation" />
                        </td>
                    </tr>
                </table>
            </div>
        </telerik:RadAjaxPanel>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:DENTASOFTConnectionString %>" SelectCommand="select [PricelisttypeID], [description] from [dbo].[Auto_pp_pricelisttype] order by [PricelisttypeID]">
            </asp:SqlDataSource>
    </form>
</body>
</html>
