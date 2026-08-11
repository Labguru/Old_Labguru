<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MGroupTCDDetail.aspx.cs" Inherits="DentaSoft.ProductionPlanning.pg_pp_MGroupTCDDetail" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin"%>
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
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="GROUP TCD DETAILS"></asp:Label>
                </td>
                <td class="Screen_Help" align="center" valign="middle">
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif"/>
                </td>
            </tr>
        </table>
        <div>
            <h3><a></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td class="trWidth" align="right">
                            <asp:Label ID="lblGroupTCDcode" runat="server" Text="Group TCD code" SkinID ="RequiredAndUniqueField" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtGroupTCDCode" runat="server"
                                SkinID="Pages_Mid_Text">
                            </telerik:RadTextBox>
                              &nbsp;<asp:ImageButton ID="imgbtnGroupTCDcode" runat="server" 
                                ImageUrl="../Image/Component_Search.png" />
                                 <asp:RequiredFieldValidator ID="rqfvGroupTCDCode" runat="server" ControlToValidate="txtGroupTCDCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                         
                        </td>
                    </tr>
                    <tr>
                        <td  align="right">
                            <asp:Label ID="lblGroupTCDDescription" runat="server" Text="Description" SkinID ="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtGroupTCDDescription" runat="server"
                                SkinID="Pages_Max_Text">
                            </telerik:RadTextBox>
                             <asp:RequiredFieldValidator ID="rqfvGroupTCDDescription" runat="server" ControlToValidate="txtGroupTCDDescription"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                         
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkDeActivate" runat="server" Text="Deactivate" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Map TCD" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                           <telerik:RadGrid ID="grdTCDDetail"
                             runat="server" DataSourceID="SqlDataSource1"
                             AutoGenerateColumns="false"
                             AllowPaging="true"
                             Width="99%"                            
                             SkinID="Pages_Grid"
                             PageSize="10"
                            GridLines="Both" 
                            AllowCustomPaging="true" 
                             >
                              <PagerStyle Mode="NumericPages" Visible="false"/>
                                 <MasterTableView TableLayout="Fixed" Width="99%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
                                    <Columns>
                                      <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif" EditImageUrl="../App_Themes/PagesSkin/Grid/False.bmp"
                                            UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" InsertImageUrl="../App_Themes/PagesSkin/Grid/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../App_Themes/PagesSkin/Grid/False.bmp"
                                            UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode" HeaderStyle-Width="150px" HeaderText="TCD Code" />
                                        <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD" HeaderStyle-Width="250px" HeaderText="TCD" />
                                        <telerik:GridBoundColumn DataField="TCDTaxCategory" UniqueName="TCDTaxCategory"  HeaderStyle-Width="150px" HeaderText="Tax Category" />
                                        <telerik:GridBoundColumn DataField="TCDSubCategory" UniqueName="TCDSubCategory"  HeaderStyle-Width="150px" HeaderText="Sub Category" />
                                        <telerik:GridBoundColumn DataField="TCDType" UniqueName="TCDType"  HeaderStyle-Width="150px" HeaderText="Type" />
                                        <telerik:GridBoundColumn DataField="TCDBasis" UniqueName="TCDBasis"  HeaderStyle-Width="150px" HeaderText="Basis" />
                                        <telerik:GridNumericColumn DataField="Value" UniqueName="Value"  HeaderStyle-Width="150px" HeaderText="Value" />
                                        <telerik:GridBoundColumn DataField="TCDAccountRule" UniqueName="TCDAccountRule"  HeaderStyle-Width="150px" HeaderText="Account Rule" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" ReadOnly="true" HeaderStyle-Width="250px" HeaderText="Created By" />
                                        <telerik:GridBoundColumn DataField="CreationDate" ReadOnly="true" HeaderStyle-Width="250px"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  />
                                        <telerik:GridBoundColumn DataField="ModifyBy" ReadOnly="true" HeaderStyle-Width="250px" HeaderText="Modify By" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderStyle-Width="150px"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  />
                                        <telerik:GridNumericColumn DataField = "GroupTCDDetailID" UniqueName="GroupTCDDetailID" HeaderText="GroupTCDDetailID" HeaderStyle-Width="100px" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField = "GroupTCDID" UniqueName="GroupTCDID" HeaderText="GroupTCDID" HeaderStyle-Width="100px" Visible="false"  />
                                        <telerik:GridNumericColumn DataField = "TCDID" UniqueName="TCDID#" HeaderText="TCDID" HeaderStyle-Width="100px" Visible="false"  />
                                    </Columns>
                               </MasterTableView>
                                 <ClientSettings AllowKeyboardNavigation="true" >
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>  <%--<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="true" FrozenColumnsCount="2"></Scrolling>--%>
                                        <Selecting AllowRowSelect="true"   />
                                        <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                                    </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader4" runat="server" Text="Data History" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td align="right" style="width: 20%">
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                        </td>
                        <td align="right" style="width: 35%">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" valign="top">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" 
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox"
                            DataType="System.Int32">
                        </telerik:RadNumericTextBox>
                        <%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" />
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="40px" CommandName="Print"  />
                        <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button"
                            Width="85px" CommandName="SaveAndPrint" ValidationGroup="SavingValidation"
                             /> 
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" 
                            CommandName="Save" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="Operation_Button"
                            Width="45px" CommandName="Cancel" />
                        <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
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
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:DentaSoftConnectionString %>" 
        SelectCommand="SELECT * FROM [Table_1]"></asp:SqlDataSource>
    </form>
</body>
</html>
