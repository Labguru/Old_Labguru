<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_MCustomer_BlockingCustomerInformation.aspx.cs" Inherits="DentaSoft.SalesDistribution.pg_sd_MCustomer_BlockingCustomerInformation" Theme="MetaCubeSkin"  StylesheetTheme="SalesDistributionSkin"%>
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
    <form id="frmMCustomer" runat="server" >
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
          
        <telerik:RadAjaxPanel ID="ajxmngr" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/SalesDistribution_Screen_Image.gif" alt=""/>
                    </td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="The Maintain Customer Details screen allows you to create and manage customer records. You can record customer details with a unique code identifying the account. Whether the customer is a prospect or is a customer & supplier, the details are recorded to the database. You can specify basic information like the customer type, customer name, transaction currency, customer account group, and pay term. The customer addresses and contact person details can be captured in the multiline"></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="Control_Holder_Head"> 
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader1" runat="server" Text="Customer Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel">
                        </asp:Label>    
                    </a>
                </h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td  class="trWidth" align = "right" >
                                <asp:Label ID="lblCustomerCodeCap" runat="server" Text="Customer code"></asp:Label>
                            </td> 
                            <td  style = "width:300px;">
                                <asp:Label ID="lblCustomerCode" runat="server" SkinID="Mid_LabelAsTextBox"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblCustomerNameCap" runat="server" Text="Customer name"></asp:Label>
                            </td> 
                            <td  style = "width:300px;">
                                <asp:Label ID="lblCustomerName" runat="server" SkinID="Max_LabelAsTextBox"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbCompany" runat="server" SkinID="Max_Combo" AutoPostBack="true"
                                   EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                   DropDownWidth="500px" >
                                   <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                            </td>
                                            <td style="width: 250px; text-align: left;">
                                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                   </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                               </telerik:RadComboBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader2" runat="server" Text="Posting Block" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel">
                        </asp:Label>
                    </a>
                </h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td  class="trWidth" align = "right" >
                            </td> 
                            <td  style = "width:300px;">
                                <asp:CheckBox ID="chkAllCompanyCode" runat="server" Text="All company code"></asp:CheckBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                            </td> 
                            <td  style = "width:300px;">
                                <asp:CheckBox ID="chkSelectedComanyCode" runat="server" Text="Selected company code"></asp:CheckBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head">
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Sales And Destribution Blocks" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
                <div class="Control_Holder">
                    <table class ="PanelTable" border="0">
                    <tr>
                        <td  class="trWidth" align = "right" >
                        </td> 
                        <td  style = "width:300px;">
                            <asp:CheckBox ID="chkOrderBlock" runat="server" Text="Order block"></asp:CheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td align = "right" >
                        </td> 
                        <td  style = "width:300px;">
                            <asp:CheckBox ID="chkDeliveryBlock" runat="server" Text="Delivery block"></asp:CheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td align = "right" >
                        </td> 
                        <td  style = "width:300px;">
                            <asp:CheckBox ID="chkBillingBlock" runat="server" Text="Billing block"></asp:CheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td  class="trWidth" align = "right" >
                        </td> 
                        <td  style = "width:300px;">
                            <asp:CheckBox ID="chkBlockSalesSupport" runat="server" Text="Block sales support"></asp:CheckBox>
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
                                SkinID="SalesDistribution_Tiny_Text_For_RecordCount" DataType="System.Int32"><NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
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
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel">
                        </asp:Label>
                    </a>
                </h3> 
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
