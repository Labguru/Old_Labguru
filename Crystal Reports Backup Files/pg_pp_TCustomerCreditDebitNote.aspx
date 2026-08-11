<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TCustomerCreditDebitNote.aspx.cs" Inherits="DentaSoft.ProductionPlanning.pg_pp_TCustomerCreditDebitNote"  Theme="DentaSoftSkin" StylesheetTheme ="PagesSkin"%>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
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
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="CUSTOMER DEBIT CREDIT INFORMATION"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
    <div class="Control_Holder_Head">                 
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr>                            
                            <td>
                                <asp:Label ID="lblNoteType" runat="server" Text="Note type" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNoteType" runat="server" SkinID="Pages_Combo" 
                                    Height="22px"></telerik:RadComboBox> 
                            </td>  
                            <td>
                                <asp:Label ID="lblnumberingingType" runat="server" Text="Numbering type" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadComboBox ID="cmbNumberingtype" runat="server" 
                                    SkinID="Pages_Combo" AutoPostBack="True" ></telerik:RadComboBox> 
                                <asp:RequiredFieldValidator ID="rqfvNumberingtype" runat="server" ControlToValidate="cmbNumberingtype"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>                            
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtNumberingDesc" runat="server" SkinID="Pages_Text_ReadOnly">
                                </telerik:RadTextBox>
                            </td>                            
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblNoterno" runat="server" Text="Note no." SkinID="RequiredAndUniqueField" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNoteno" runat="server" SkinID="Pages_Text">
                                </telerik:RadTextBox>&nbsp;<asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../Image/Component_Search.png" />
                                <asp:RequiredFieldValidator ID="rqfvNoteno" runat="server" runat="server" ControlToValidate="txtNoteno"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                <asp:Label ID="lblNoteDate" runat="server" Text="Note date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpNoteDate" runat="server" SkinID="Pages_DTP"></telerik:RadDatePicker>
                                <asp:RequiredFieldValidator ID="rqfvNoteDate" runat="server" ControlToValidate="dtpNoteDate"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>                        
                            <td>
                                <asp:Label ID="lblPurpose" runat="server" Text="Purpose"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPurpose" runat="server" SkinID="Pages_Combo"></telerik:RadComboBox> 
                            </td>                                                       
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Customer Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable" >
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" 
                                    SkinID="Pages_Text" >
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="ImageCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            </td>
                            <td colspan="2">                                 
                                <telerik:RadTextBox ID="txtCustomerDesc" runat="server" SkinID="Pages_Text_ReadOnly"></telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>                                                 
                            <td>
                                <asp:Label ID="lblCustomerNoteno" runat="server" Text="Customer note no."></asp:Label>
                            </td>
                             <td>
                                <telerik:RadTextBox ID="txtCustomerNoteno" runat="server" SkinID="Pages_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>    
                        <tr>    
                            <td>
                                <asp:Label ID="lblCustomerNoteDate" runat="server" Text="Customer note dt."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpCustomerNoteDate" runat="server" SkinID="Pages_DTP"></telerik:RadDatePicker>                                  
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>                      
                    </table>
                </div>
            </div>                                                
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Payment Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Pages_Combo" Filter = "Contains">
                                </telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                <asp:Label ID="lblExchangeRate" runat="server" Text="Exchange rate"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtExchangerate" runat="server" SkinID="Pages_Text">
                                </telerik:RadNumericTextBox>                                
                            </td>
                            <td>
                                <asp:Label ID="lblBasicAmount" runat="server" Text="Basic amount"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtBasicAmount" runat="server" SkinID="Pages_Text"></telerik:RadNumericTextBox> 
                            </td>
                         </tr>
                         <tr>
                            <td>
                                <asp:Label ID="lblPayTerm" runat="server" Text="Pay term"></asp:Label>
                            </td>
                            <td>                                
                                <telerik:RadTextBox ID="txtPayterm" runat="server" SkinID="Pages_Text"  AutoPostBack="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="ImagePayterm" runat="server" ImageUrl="../Image/Component_Search.png" />                                
                            </td>
                            <td colspan="2">                                                                
                                <telerik:RadTextBox ID="txtPaytermDesc" runat="server" SkinID="Pages_Text_ReadOnly">
                                </telerik:RadTextBox>                                                                                                
                                <asp:HiddenField ID="hdfPaytermID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblTotalAmount" runat="server" Text="Total amount" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtLocalAmount" runat="server" SkinID="Pages_Text_ReadOnly_Mid">
                                </telerik:RadTextBox>
                            </td>
                        </tr>                        
                        <tr>
                            <td valign="top">
                                <asp:Label ID="lblComments" runat="server" Text="Comments"></asp:Label>
                            </td>
                            <td colspan="5">
                                <telerik:RadTextBox ID="txtComments" runat="server" SkinID="Pages_Text_Remark" ></telerik:RadTextBox> 
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Account Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdCustomerAccountInformation" runat="server"                                    
                                    OnNeedDataSource="grdCustomerAccountInformation_NeedDataSource"                                    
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
                                            </telerik:GridButtonColumn><telerik:GridNumericColumn DataField = "TransactionAmount" HeaderText="Transaction Amount" DataType="System.Decimal" HeaderStyle-Width="150px" NumericType="Number"/>
                                            <telerik:GridBoundColumn DataField = "ImpressionCode" HeaderText="Impression Code" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "JobOrderDate" HeaderText="Job Order Date" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridNumericColumn DataField = "OrderAmount" HeaderText="Order Amount" DataType="System.Decimal" HeaderStyle-Width="100px" NumericType="Number"/>
                                            <telerik:GridBoundColumn DataField = "Comments" HeaderText="Comments" DataType="System.String" HeaderStyle-Width="500px"/><%--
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
            
	        <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server"  Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="Pages_Tiny_TextBox_For_RecordCount" DataType="System.Int32"></telerik:RadNumericTextBox>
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
            <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
                    <td class="TD1">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td class="TD2">
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td class="TD3">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td class="TD4">
                        <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
             <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>--%>
        </telerik:RadAjaxPanel>
    </form>
</body>
</html>
