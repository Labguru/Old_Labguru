<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_MCustomerCorrespondingAccounting.aspx.cs" Inherits="DentaSoft.SalesDistribution.pg_sd_MCustomerCorrespondingAccounting" Theme="MetaCubeSkin"  StylesheetTheme="SalesDistributionSkin" %>
<%@ Register assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="Telerik"  %>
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
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="ajxmngr" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/SalesDistribution_Screen_Image.gif" />
                    </td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="CUSTOMER CORRESPONDENCE ACCOUNT INFORMATION"></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" vspace="-20px" />
                    </td>
                </tr>
            </table> 
            <br />
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a>General Information</a></h3> 
                <div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td class="trWidth" align = "right">
                                <asp:Label ID="lblCustomerCodeCap" runat="server" Text="Customer code" ></asp:Label>
                            </td>
                            <td style = "width:230px">
                                <asp:Label ID="lblCustomerCode" runat="server" width="222px" CssClass="LabelAsTextBox"></asp:Label>
                            </td>
                         </tr>
                         <tr>
                         <td class="trWidth" align = "right">
                                <asp:Label ID="lblCustomerNameCap" runat="server" Text="Customer name" ></asp:Label>
                            </td>
                         <td>
                                <asp:Label ID="lblCustomerName" runat="server" width="350px" CssClass="LabelAsTextBox"></asp:Label>
                            </td>
                         </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblCompany" runat="server" Text="Company" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCompany" Runat="server" Width="350px"></telerik:RadComboBox> 
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a>Dunning Data</a></h3> 
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td align="right" style="width:200px">
                                <asp:Label ID="lblDunningProcedure" runat="server" Text="Dunning procedure" ></asp:Label>
                            </td>
                            <td style="width:230px">
                                <telerik:RadComboBox ID="cmbDunningProcedure" Runat="server" Width="225px"></telerik:RadComboBox> 
                            </td>
                            <td align="right" style="width:200px">
                            <asp:Label ID="lblDunningLevel" runat="server" Text="Dunning level" ></asp:Label>
                                
                            </td>
                            <td>
                            <telerik:RadComboBox ID="cmbDunningLevel" Runat="server" Width="221px"></telerik:RadComboBox>
                            <%-- place 
                                <asp:CheckBox ID="chkDunningBlock" runat="server" Text="Dunning blocks"/>--%>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lstLastDunned" runat="server" Text="Last dunned" ></asp:Label>
                            </td>
                            <td>
                                <Telerik:RadDatePicker  ID="dtpLastDunned" Runat="server" Width="200px"></Telerik:RadDatePicker> 
                            </td>
                            <td align="right">
                              <%--   <asp:Label ID="lblDunningLevel" runat="server" Text="Dunning level" ></asp:Label> --%>
                            </td>
                            <td>
                            <asp:CheckBox ID="chkDunningBlock" runat="server" Text="Dunning blocks"/>
                               <%-- <telerik:RadComboBox ID="cmbDunningLevel" Runat="server" Width="221px"></telerik:RadComboBox> --%>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblAccountStatement" runat="server" Text="Account statement" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbAccountStatement" Runat="server" Width="225px"></telerik:RadComboBox> 
                            </td>
                        </tr>
                    </table>
                </div>
            </div>  
            
            
            <%--<div class="Control_Holder_Head"> 
                <h3 class="trigger"><a>Data History</a></h3> 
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
            </div> --%>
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
