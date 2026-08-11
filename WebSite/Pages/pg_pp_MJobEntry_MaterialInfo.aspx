<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MJobEntry_MaterialInfo.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MJobEntry_MaterialInfo" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

</head>
<body>
    <form id="form1" runat="server">
    
     <telerik:RadCodeBlock ID="radcode1" runat="server">
    <script language="javascript" type="text/javascript">
        function HandleKeyPress(sender, eventArgs) {
            if (eventArgs.get_domEvent().keyCode == 26) {
                eventArgs.set_cancel(false);
            }
            else if (eventArgs.get_domEvent().keyCode == 27) {
                eventArgs.set_cancel(false);
            }
            else {
                eventArgs.set_cancel(true);
            }
        }
    </script>
    </telerik:RadCodeBlock>
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <%--<div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Job delivery information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">--%>
            <table class="PanelTable" border="0">
                <tr>
                    <td align="right">
                        <asp:Label ID="lblJobDeliveryNo" runat="server" Text="Job delivery no."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Pages_Mid_Description_Text" ID="txtJobDeliveryNo" runat="server">
                        </telerik:RadTextBox>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblJobDate" runat="server" Text="Job date"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Pages_Mid_Description_Text" ID="txtJobDate" runat="server">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblReferenceEntryNo" runat="server" Text="Reference entry no"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Pages_Mid_Description_Text" ID="txtReferenceEntryNo"
                            runat="server">
                        </telerik:RadTextBox>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblEntryDate" runat="server" Text="Entry date"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Pages_Mid_Description_Text" ID="txtEntryDate" runat="server">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="right" style="width: 150px;">
                        <asp:Label ID="lblOutgoingCourierAWBNo" runat="server" Text="Outgoing courier AWB no"></asp:Label>
                    </td>
                    <td style="width: 243px;">
                        <telerik:RadTextBox SkinID="Pages_Mid_Description_Text" ID="txtOutgoingCourierAWBNo"
                            runat="server">
                        </telerik:RadTextBox>
                    </td>
                    <td align="right" style="width: 150px;">
                        <asp:Label ID="lblOutgoingCourierName" runat="server" Text="Outgoing courier name"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Pages_Mid_Description_Text" ID="txtOutgoingCourierName"
                            runat="server">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        <%--</div>
    </div>--%>
    <div class="Control_Holder_Head">
        
        <div class="Control_Holder">
            <table class="PanelTable">
                 <tr>
                
                    <td >
                      <h3 class="trigger"><a><asp:Label ID="Label1" runat="server" Text="Customer Material" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel" Width="150px"></asp:Label></a></h3>  
                    </td>
                    
                    <td >
                       <h3 class="trigger"><a><asp:Label ID="Label2" runat="server" Text="Lab Issued Material" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel" Width="150px"></asp:Label></a></h3>  
                    </td>
                </tr>
            
                <tr>
                
                    <td>
                        <telerik:RadGrid ID="grdCustMaterial" runat="server" AutoGenerateColumns="false"
                            AllowMultiRowSelection="true" OnNeedDataSource="grdCustMaterial_NeedDataSource"
                            GridLines="Both" Width="430px" AllowPaging="true" Height="200px" SkinID="Pages_Grid">
                            <MasterTableView TableLayout="Auto" Width="430px" HeaderStyle-HorizontalAlign="Center"
                                HeaderStyle-VerticalAlign="Middle" EditMode="InPlace">
                                <Columns>
                                    <telerik:GridClientSelectColumn HeaderText="Select" HeaderStyle-Width="30px" UniqueName="Select"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="Material" HeaderText="Material" DataType="System.Int16"
                                        HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="Quantity" HeaderText="Quantity" DataType="System.Int16"
                                        HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="DeliveredQty" HeaderText="Delivered Qty." DataType="System.Int16"
                                        HeaderStyle-Width="100px" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True" />
                                <%--<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="true" FrozenColumnsCount="2"></Scrolling>--%>
                                <Selecting AllowRowSelect="true" />
                                <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                    
                    <td>
                        <telerik:RadGrid ID="grdIssuedMaterial" runat="server" AutoGenerateColumns="false"
                            AllowMultiRowSelection="true" OnNeedDataSource="grdIssuedMaterial_NeedDataSource"
                            GridLines="Both" Width="430px" AllowPaging="true" Height="200px" SkinID="Pages_Grid">
                            <MasterTableView TableLayout="Auto" Width="430px" HeaderStyle-HorizontalAlign="Center"
                                HeaderStyle-VerticalAlign="Middle" EditMode="InPlace">
                                <Columns>
                                    <telerik:GridClientSelectColumn HeaderText="Select" HeaderStyle-Width="30px" UniqueName="Select"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="Material" HeaderText="Material" DataType="System.Int16"
                                        HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="Quantity" HeaderText="Quantity" DataType="System.Int16"
                                        HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="ReceivedQty" HeaderText="Received Qty." DataType="System.Int16"
                                        HeaderStyle-Width="100px" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True" />
                                <%--<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="true" FrozenColumnsCount="2"></Scrolling>--%>
                                <Selecting AllowRowSelect="true" />
                                <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
