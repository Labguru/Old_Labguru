<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MapScanDocuments.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MapScanDocuments" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

</head>
<body>
    <form id="frmMapScandDocuments" runat="server">
   
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="MAP SCAN DOCUMENTS"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div>
<%--            <h3><a></a></h3>--%>
            <div class="Control_Holder">
        <table class="PanelTable" border="0">
            <tr>
                                       <td class="TD1">
                                        </td>
                                        <td class="TD3">
                                        </td>
                                        <td class="TD4" >
                                        </td>
                                        <td class="TD5">
                                        </td>
                                        <td class="TD6">
                                        </td>
                                        <td class="TD1"></td>

            </tr>
            <tr>
                    <td></td>
                    <td>
                        <asp:Label ID="lblStartingDate" runat="server" Text="Starting date" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td >
                        <telerik:RadDatePicker ID="dtpStaringDate" runat="server" SkinID="Pages_DTP">
                        </telerik:RadDatePicker>
                    </td>
                    <td  >
                        <asp:Label ID="lblEndingDate" runat="server" Text="Ending date" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td >
                        <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP">
                        </telerik:RadDatePicker>
                    </td>
            </tr>
            <tr>
                    <td></td>
                    <td  >
                        <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td >
                        <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png" />
                        <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" ControlToValidate="txtCustomerCode"
                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                    </td>
                    <%--<td >
                        <asp:Label ID="lblCustomerDescription" runat="server" Text="Description"></asp:Label>
                    </td>--%>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly">
                        </telerik:RadTextBox>
                        <asp:RequiredFieldValidator ID="rqfvCustomerDescription" runat="server" ControlToValidate="txtCustomerDescription"
                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                    </td>
            </tr>
            <tr>
                    <td></td>
                <td  >
                    <asp:Label ID="lblScanDocumentClassCode" runat="server" Text="Scan doc. class" SkinID="RequiredField"></asp:Label>
                </td>
                <td >
                    <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Pages_Text">
                    </telerik:RadTextBox>
                    <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                    <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                        Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                </td>
                <%--<td  >
                    <asp:Label ID="lblScanDocumentClassDescription" runat="server" Text="Description"></asp:Label>
                </td>--%>
                <td colspan= "2">
                    <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Pages_Text_ReadOnly">
                    </telerik:RadTextBox>
                    <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                        Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                </td>
                <td>
                    <asp:Button ID="Button1" runat="server" Text="Get Details" CssClass="Button" />
                </td>
            </tr>
            <tr>
                <td  >
                   
                </td>
                <td >
                   
                </td>
                <td  >
                    
                </td>
               <%-- <td>
                    <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass="Button" />
                </td>--%>
            </tr>
        </table>
        
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label2" runat="server" Text="Imression Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                                       <td class="TD1">
                                        </td>
                                        <td class="TD4">
                                        </td>
                                        <td class="TD4" >
                                        </td>
                                        <td class="TD4">
                                        </td>
                                        <td class="TD4">
                                        </td>
                                        <td class="TD1"></td>

                    </tr>
                    <tr>
                         <td >
                           
                        </td>
                        <td  >
                            
                        </td>
                        <%--<td>
                            
                        </td>--%>
                        <td colspan="2" >
                            <asp:Button ID="btnMapScanDocuments" runat="server" Text="Map Scan Documents" CssClass="Button_Large" />
                        </td>
                      <%-- <td></td>
                       <td></td>
                       <td></td>--%>
                    </tr>
                </table>
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdScanDocumentInformation" runat="server" 
                                OnPreRender="grdScanDocumentInformation_PreRender" OnNeedDataSource="grdScanDocumentInformation_NeedDataSource"
                                SkinID="Pages_Grid_Without_Height" Height="300px">
                                <%--
                                OnPreRender="grdScanDocumentInformation_PreRender"
                                OnItemCreated="grdScanDocumentInformation_ItemCreated"
                                OnItemDataBound="grdScanDocumentInformation_ItemDataBound"
                                OnPageIndexChanged="grdScanDocumentInformation_PageIndexChanged"
                                OnItemCommand="grdScanDocumentInformation_ItemCommand"--%>
                                <PagerStyle Mode="NumericPages" Visible="false" />
                                <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                    <Columns>
                                        <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                            HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
                                        <telerik:GridBoundColumn DataField="ImpressionCode" UniqueName="ImpressionCode" HeaderText="Impression Code"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="DocumentType" UniqueName="DocumentType" HeaderText="Document Type"
                                            DataType="System.String" HeaderStyle-Width="150px" ItemStyle-Width="150px" />
                                        <telerik:GridCheckBoxColumn DataField="Attachment" HeaderText="Attachment" DataType="System.Boolean"
                                            ItemStyle-Width="75px" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridTemplateColumn DataField="View" UniqueName="View" HeaderText="View"
                                            HeaderStyle-Width="50px">
                                            <EditItemTemplate>
                                                <asp:Button ID="btnView" runat="server" Text="..." CssClass="Button_Small" />
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                            DataType="System.String" HeaderStyle-Width="100px" />
                                        <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true"
                                            DataType="System.DateTime" HeaderStyle-Width="150px" />
                                    </Columns>
                                </MasterTableView>
                                <%--<ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling UseStaticHeaders="false" SaveScrollPosition="true" EnableVirtualScrollPaging="True" AllowScroll="true" />
                                        <Selecting AllowRowSelect="true"/>
                                        <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H"/>
                                        </ClientSettings>--%>
                            </telerik:RadGrid>
                            <%--<asp:CompareValidator ID="cvRate" runat="server"  Display="None" SetFocusOnError="True"></asp:CompareValidator>--%>
                            <%--<asp:CompareValidator ID="cvQuantity" runat="server" Display="None" SetFocusOnError="True" ErrorMessage="qty" ControlToCompare="tx"></asp:CompareValidator>--%>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        </div>
        </div>
        
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32">
                            <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                        </telerik:RadNumericTextBox>
                        <%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td  valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" />
                        <%--<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" />--%>
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save"
                            O />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="Operation_Button"
                            Width="45px" CommandName="Cancel" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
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
    
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
		       <tr>
            		
		            <td class="TD1"></td>
		            <td class="TD2"></td>
		            <td class="TD3"></td>
		            <td class="TD4"></td>
		        </tr>
                <tr>
                    <td >
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td >
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td >
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td >
                        <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td >
                        <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                    </td>
                    <td >
                        <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                    </td>
                    <td >
                        <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                    </td>
                    <td >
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
                        <asp:Label ID="lblUserInformation" runat="server" Text="Map Scan Documents"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>--%>
    
    </form>
</body>
</html>
