<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TAdjustmentVoucher.aspx.cs" Inherits="DentaSoft.ProductionPlanning.pg_pp_TAdjustmentVoucher" Theme="DentaSoftSkin" StylesheetTheme ="PagesSkin"%>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script> 
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="ADJUSTMENT VOUCHER INFORMATION"></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center" valign="middle">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/Pages_Screen_Help.gif"/>
                    </td>
                </tr>
            </table>
    <div class="Control_Holder_Head"> 
                <h3 ><a></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td align="right" style="width:150px;">
                                <asp:Label ID="lblnumberingingType" runat="server" Text="Numbering type" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td style="width:250px;">
                                <telerik:RadComboBox ID="cmbNumberingtype" runat="server" 
                                    SkinID="Pages_Mid_Combo" AutoPostBack="True" ></telerik:RadComboBox> 
                                <asp:RequiredFieldValidator ID="rqfvNumberingtype" runat="server" ControlToValidate="cmbNumberingtype"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right" style="width:150px;"> 
                                <asp:Label ID="lblNumberingDesc" runat="server" Text="Description" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNumberingDesc" runat="server" SkinID="Pages_Description_Text">
                                </telerik:RadTextBox>
                            </td>                            
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblVoucherno" runat="server" Text="Adj voucher no." SkinID="RequiredAndUniqueField" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtVoucherno" runat="server" SkinID="Pages_Mid_Text">
                                </telerik:RadTextBox>&nbsp;<asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../Image/Component_Search.png" />
                                <asp:RequiredFieldValidator ID="rqfvVoucherno" runat="server" ControlToValidate="txtVoucherno"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblVoucherDate" runat="server" Text="Adj voucher date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpVoucherDate" runat="server" SkinID="Pages_Mid_DTP"></telerik:RadDatePicker>
                                <asp:RequiredFieldValidator ID="rqfvVoucherDate" runat="server" ControlToValidate="dtpVoucherDate"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" 
                                    SkinID="Pages_Mid_Text" >
                                </telerik:RadTextBox>&nbsp;
                                <asp:ImageButton ID="ImageCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                                       </td>
                            <td align="right">                                
                                <asp:Label ID="lblCustomerDescription" runat="server" Text="Description"></asp:Label>                                
                            </td>
                            <td>                                                                
                                <telerik:RadTextBox ID="txtCustomerDesc" runat="server" SkinID="Pages_Description_Text"></telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td style="width:150px;" align = "right" >
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td style="width:250px;">
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Pages_Mid_Combo" Filter = "Contains">
                                </telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                            <tr>
                            <td align = "right" valign="top">
                                <asp:Label ID="lblComments" runat="server" Text="Comments"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtComments" runat="server" Width="700px" 
                                    TextMode="MultiLine"></telerik:RadTextBox> 
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
     
     
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Credit Document Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdCreditDocumentInformation" runat="server"
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdCreditDocumentInformation_NeedDataSource"
                                    GridLines="None"
                                    Width="880px"
                                    AllowMultiRowSelection = "true" SkinID="Pages_Grid"
                                    >
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Edit" HeaderStyle-Width="50px" UniqueName="Edit"
                                                EditImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" ButtonType="ImageButton"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif"
                                                CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Del." ButtonType="ImageButton"
                                                HeaderStyle-Width="20px" ImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif" UniqueName="Delete"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridBoundColumn DataField = "DocumentNo" HeaderText="Document No" DataType="System.Int32" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "DocumentDate" HeaderText="Document Date" DataType="System.String" HeaderStyle-Width="125px"/>
                                            <telerik:GridNumericColumn DataField = "DocumentAmount" HeaderText="Document Amount" DataType="System.Decimal" HeaderStyle-Width="125px" NumericType="Number"/>
                                            <telerik:GridNumericColumn DataField = "UnadjustedAmount" HeaderText="Unadjusted Amount" DataType="System.Decimal" HeaderStyle-Width="125px" NumericType="Number"/>
                                            <telerik:GridNumericColumn DataField = "CurrentAdjustment" HeaderText="Current Adjustment" DataType="System.Decimal" HeaderStyle-Width="125px" NumericType="Number"/>
                                            <telerik:GridBoundColumn DataField = "Currency" HeaderText="Currency" DataType="System.String" HeaderStyle-Width="125px"/>
                                            <telerik:GridNumericColumn DataField = "ExchangeRate" HeaderText="Exchange Rate" DataType="System.Decimal" HeaderStyle-Width="100px" NumericType="Number"/>
                                            <telerik:GridBoundColumn DataField = "DocumentType" HeaderText="Document Type" DataType="System.String" HeaderStyle-Width="200px"/><%--
                                            <telerik:GridBoundColumn DataField = "ReferenceDocumentNo" HeaderText="Reference Document No" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "ReferenceDocumentDate" HeaderText="Reference Document Date" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "ReferenceDocumentAmount" HeaderText="Reference Document Amount" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "ReferenceDocumentType" HeaderText="Reference Document Type" DataType="System.String" HeaderStyle-Width="200px"/>--%>
                                            <telerik:GridBoundColumn DataField = "CreatedBy" HeaderText="Created By" DataType="System.Double" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.Double" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "ModifyBy" HeaderText="Modify By" DataType="System.Double" HeaderStyle-Width="250px"/>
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
            
                     <table class ="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdDebitDocumentInformation" runat="server"
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdDebitDocumentInformation_NeedDataSource"
                                    GridLines="None"
                                    Width="880px"
                                    AllowMultiRowSelection = "true" SkinID="Pages_Grid"
                                    >
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Edit" HeaderStyle-Width="30px" UniqueName="Edit"
                                                EditImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" ButtonType="ImageButton"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif"
                                                CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Del." ButtonType="ImageButton"
                                                HeaderStyle-Width="20px" ImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif" UniqueName="Delete"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridBoundColumn DataField = "DocumentNo" HeaderText="Document No" DataType="System.Int32" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "DocumentDate" HeaderText="Document Date" DataType="System.String" HeaderStyle-Width="125px"/>
                                             <telerik:GridBoundColumn DataField = "TermNo" HeaderText="Term No" DataType="System.Int32" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "DueDate" HeaderText="Due Date" DataType="System.String" HeaderStyle-Width="125px"/>
                                            <telerik:GridBoundColumn DataField = "Currency" HeaderText="Currency" DataType="System.String" HeaderStyle-Width="125px"/>
                                            <telerik:GridNumericColumn DataField = "ExchangeRate" HeaderText="Exchange Rate" DataType="System.Decimal" HeaderStyle-Width="100px" NumericType="Number"/>
                                            <telerik:GridNumericColumn DataField = "UnadjustedAmount" HeaderText="Unadjusted Amount" DataType="System.Decimal" HeaderStyle-Width="125px" NumericType="Number"/>
                                            <telerik:GridNumericColumn DataField = "CurrentAdjustment" HeaderText="Current Adjustment" DataType="System.Decimal" HeaderStyle-Width="125px" NumericType="Number"/>
                                            <telerik:GridNumericColumn DataField = "Discounts" HeaderText="Discounts" DataType="System.Decimal" HeaderStyle-Width="125px" NumericType="Number"/>
                                            <telerik:GridNumericColumn DataField = "Charges" HeaderText="Charges" DataType="System.Decimal" HeaderStyle-Width="125px" NumericType="Number"/>
                                            <telerik:GridBoundColumn DataField = "DRDOCOU " HeaderText="DR Doc OU" DataType="System.String" HeaderStyle-Width="200px"/><%--
                                            <telerik:GridBoundColumn DataField = "DocumentType" HeaderText="Document Type" DataType="System.String" HeaderStyle-Width="200px"/><%--
                                            <telerik:GridBoundColumn DataField = "ReferenceDocumentNo" HeaderText="Reference Document No" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "ReferenceDocumentDate" HeaderText="Reference Document Date" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "ReferenceDocumentAmount" HeaderText="Reference Document Amount" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "ReferenceDocumentType" HeaderText="Reference Document Type" DataType="System.String" HeaderStyle-Width="200px"/>--%>
                                            <telerik:GridBoundColumn DataField = "CreatedBy" HeaderText="Created By" DataType="System.Double" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.Double" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "ModifyBy" HeaderText="Modify By" DataType="System.Double" HeaderStyle-Width="250px"/>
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
               <h3 class="trigger"><a><asp:Label ID="Label10" runat="server" Text="Adjustment Summary In Credit Document Currency" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td align="right" style="width:150px;"> 
                                <asp:Label ID="lblDebitDocumentAdjusted" runat="server" Text="Debit Document Adjusted" ></asp:Label>
                            </td>
                            <td style="width:250px;">
                                <telerik:RadTextBox ID="txtDebitDocumentAdjusted" runat="server" SkinID="Pages_Mid_Description_Text">
                                </telerik:RadTextBox>
                            </td>   
                            <td align="right" style="width:190px;"> 
                                <asp:Label ID="lblCreditDocumentAdjusted" runat="server" Text="Credit Document Adjusted" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCreditDocumentAdjusted" runat="server" SkinID="Pages_Mid_Description_Text">
                                </telerik:RadTextBox>
                            </td>                            
                        </tr>
                        <tr>
                            <td align="right" > 
                                <asp:Label ID="lblDiscountAllowed" runat="server" Text="Discount Allowed" ></asp:Label>
                            </td>
                            <td 
                                <telerik:RadTextBox ID="txtDiscountAllowed" runat="server" SkinID="Pages_Mid_Description_Text">
                                </telerik:RadTextBox>
                            </td>   
                            <td align="right" > 
                                <asp:Label ID="lblChargesAllowed" runat="server" Text="Charges Allowed" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtChargesAllowed" runat="server" SkinID="Pages_Mid_Description_Text">
                                </telerik:RadTextBox>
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
                    <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server"  Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="Pages_Tiny_TextBox" DataType="System.Int32"></telerik:RadNumericTextBox>
<%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                            <asp:Label ID="Label1" Height = "16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height = "16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server"  Text =">" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server"  Text="Go" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton> 
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button" Width="55px" CommandName = "Refresh" />
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button" Width="50px" CommandName = "Search" /> <%--OnClientClick="ShowConfirmation()"--%>
                            <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button" Width="70px" CommandName="Authorize"/>
                            <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button" Width="87px" CommandName="SaveAndAuthorize"/>
                            <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button" Width="55px" CommandName="Reverse"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px" ValidationGroup="SavingValidation"  CommandName = "Save"/>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Width="45px"  CommandName="Delete"/>
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="Operation_Button" Width="45px"  CommandName="Cancel"/>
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
                        </td>
                    </tr>
                </table>
            </div>
            
        </telerik:RadAjaxPanel>
    </form>
</body>
</html>
