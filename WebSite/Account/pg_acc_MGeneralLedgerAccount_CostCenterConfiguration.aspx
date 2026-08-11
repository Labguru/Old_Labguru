<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_acc_MGeneralLedgerAccount_CostCenterConfiguration.aspx.cs" Inherits="DentaSoft.Account.pg_acc_MGeneralLedgerAccount_CostCenterConfiguration" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
     <script type="text/javascript" src="/scripts/collapsible_div.js"></script> 
     
</head>
<body id="body1" runat="server">
    <form id="frmCostCenterConfiguration" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class = "Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text=" Cost Center Configuration "></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
    
            <div class="Control_Holder_Head"> 
            
            <table class ="PanelTable">
              <tr>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class ="TD4">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                </tr>  
                <tr>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <asp:Label ID="lblGeneralLedgerCode" runat="server" Text="General Ledger"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtGeneralLedgerCode" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="true" ></telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnGeneralLedger" runat="server" ImageUrl="../Image/Component_Search.png" />

                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtGeneralLedgerDescription" runat="server" SkinID="Finance_Text_ReadOnly"></telerik:RadTextBox>
                        <asp:HiddenField ID="hdfGeneralLedgerID" runat="server" />
                    </td>
                
                </tr> 
                <tr>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <asp:Label ID="lblCompany" runat="server" Text="Company"   ></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="true" ></telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnCompany" runat="server" ImageUrl="../Image/Component_Search.png" />

                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCompanyDescription" runat="server" SkinID="Finance_Text_ReadOnly"></telerik:RadTextBox>
                        <asp:HiddenField ID="hdfCompanyID" runat="server" />
                    </td>
                
                </tr> 
                <tr>
                     <td>
                        &nbsp;
                    </td>
                    <td >
                        <asp:Label ID="lblPosting" runat="server" Text="Posting"></asp:Label>
                    </td> 
                    <td >
                        <telerik:RadComboBox ID="cmbPosting" runat="server"  SkinID="Finance_Combo"></telerik:RadComboBox>
                    </td>
               </tr>
            </table>
            <table class ="PanelTable">  
                <tr>
                    <td style="width:250px;"  align = "left">
                        <asp:CheckBox ID="chkCostCenterStructureIsPredefined" runat="server" 
                            text="Cost center structure is pre-defined" AutoPostBack="True" 
                            oncheckedchanged="chkCostCenterStructureIsPredefined_CheckedChanged" />
                    </td> 
                    <td style="width:190px;">
                       
                    </td>      
                    <td style="width:150px;">
                        
                    </td>
                    <td>
                        <asp:CheckBox ID="chkAllowChangeOfDistributionAtVoucherLevel" runat="server" 
                            text="Allow change of distribution at voucher level" Enabled="False" />
                    </td>
                </tr>
                   
            </table>
            <table class="PanelTable">
                    <tr>
                        <td >
                            <telerik:RadGrid 
                                ID ="grdCostCenter" 
                                runat ="server" 
                                AutoGenerateColumns="false" 
                                AllowPaging = "true" 
                                OnNeedDataSource="grdCostCenter_NeedDataSource"
                                GridLines="Both"
                                Width="880px" SkinID="Finance_Grid"
                                PageSize = "3" Height="320px"
                                HeaderStyle-HorizontalAlign = "Center"
                                HeaderStyle-VerticalAlign = "Middle" 
                                 > 
                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" CommandItemDisplay="Top" EditMode="InPlace">
                                    <Columns >
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                         <telerik:GridNumericColumn DataField = "CostCenterID" HeaderText="CostCenterID" 
                                            DataType="System.Int32"  HeaderStyle-Width = "150px" Visible="false">
                                        </telerik:GridNumericColumn>
                                            <telerik:GridBoundColumn DataField = "CostCenterCode" HeaderText="Cost Center Code" 
                                                DataType="System.String"  HeaderStyle-Width = "150px"   >
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" 
                                                DataType="System.String"  HeaderStyle-Width = "150px"   >
                                            </telerik:GridBoundColumn>   
                                        <telerik:GridNumericColumn DataField = "Distribution" HeaderText="Distribution %" 
                                            DataType="System.Int32"  HeaderStyle-Width = "150px"   >
                                        </telerik:GridNumericColumn>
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
               <%-- 
                <table class="PanelTable">
                    <tr>
                        <td >
                            <telerik:RadGrid 
                                ID ="grdValidCostCenter" 
                                runat ="server" 
                                AutoGenerateColumns="false" 
                                AllowPaging = "true" 
                                
                                GridLines="Both"
                                Width="400px" Height="200px" 
                                SkinID="Finance_Grid" PageSize = "3" 
                                HeaderStyle-HorizontalAlign = "Center"
                                HeaderStyle-VerticalAlign = "Middle"> 
                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns >
                                         <telerik:GridCheckBoxColumn DataField = "Select" HeaderText="Select" DataType="System.Boolean" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" />
                                        <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" 
                                            DataType="System.Boolean"  HeaderStyle-Width = "150px"   >
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField = "AllowSubCostCenter" HeaderText="Allow Sub Cost Center" 
                                            DataType="System.Boolean"  HeaderStyle-Width = "150px"   >
                                        </telerik:GridBoundColumn>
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
                
                            <table class="PanelTable">
                    <tr>
                        <td >
                            <telerik:RadGrid 
                                 
                                runat ="server" 
                                AutoGenerateColumns="false" 
                                AllowPaging = "true" 
                                
                                GridLines="Both"
                                Width="880px" SkinID="Finance_Grid"
                                PageSize = "3" Height="320px"
                                HeaderStyle-HorizontalAlign = "Center"
                                HeaderStyle-VerticalAlign = "Middle"> 
                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns >
                                       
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
                </table>--%>
                </div>
                 <table class ="PanelTable">  
                        <tr>
                            <td style="width:300px;"  align = "left">
                              <asp:CheckBox ID="chkCostCenterInformationAbideByFollowingRules" runat="server" 
                                    text="Cost center information abide by following rules" 
                                    AutoPostBack="True" 
                                    oncheckedchanged="chkCostCenterInformationAbideByFollowingRules_CheckedChanged1" />  
                            </td> 
                            <td style="width:190px;">
                               
                            </td>
                        </tr>
                </table>
                <div>
                <telerik:RadTabStrip ID="RadTabStrip1"  runat="server" MultiPageID ="RadMultiPage1" SelectedIndex="0">       
                <Tabs>
                    <telerik:RadTab Text="Allow Sub Cost Center" PageViewID = "pgvViewAllowSubCC" > 
                    </telerik:RadTab>
                    <telerik:RadTab Text="Exclude Only Cost Center" PageViewID = "pgvExcludeOnlyCC"> 
                    </telerik:RadTab>
               </Tabs>                                             
            </telerik:RadTabStrip >  
             <telerik:RadMultiPage ID="RadMultiPage1" runat="server" Width="100%" SelectedIndex="0">
                <telerik:RadPageView ID="pgvViewAllowSubCC" runat="server" Selected="true">
                   
                <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid SkinID="Finance_Grid"  
                                    ID ="grdValidCostCenter" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    OnNeedDataSource="grdValidCostCenter_NeedDataSource"
                                    GridLines="Both"
                                    AllowMultiRowSelection="true">
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle" CommandItemDisplay="Top" EditMode="InPlace">
                                        <Columns >
                                         <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                             <telerik:GridNumericColumn DataField = "CostCenterID" HeaderText="CostCenterID" 
                                            DataType="System.Int32"  HeaderStyle-Width = "150px" Visible="false">
                                        </telerik:GridNumericColumn>
                                            <telerik:GridBoundColumn DataField = "CostCenterCode" HeaderText="Cost Center Code" 
                                                DataType="System.String"  HeaderStyle-Width = "150px"   >
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" 
                                                DataType="System.String"  HeaderStyle-Width = "150px"   >
                                            </telerik:GridBoundColumn>    
                                            <telerik:GridCheckBoxColumn DataField = "AllowSubCostCenter" HeaderText="Allow Sub C.C." 
                                                DataType="System.Boolean"  HeaderStyle-Width = "140px"  ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" >
                                            </telerik:GridCheckBoxColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true">
                                        </Scrolling>
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                         </tr>
                      </table>
                </telerik:RadPageView>
                 <telerik:RadPageView ID="pgvExcludeOnlyCC" runat="server">
                       <table class="PanelTable">
                            <tr>
                                <td>
                                <telerik:RadGrid SkinID="Finance_Grid"  
                                    ID ="grdExcludeCostCenter" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    OnNeedDataSource="grdExcludeCostCenter_NeedDataSource"
                                    GridLines="Both"
                                    AllowMultiRowSelection="true">
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle" CommandItemDisplay="Top" EditMode="InPlace">
                                        <Columns >
                                             <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>    
                                            <telerik:GridNumericColumn DataField = "CostCenterID" HeaderText="CostCenterID" 
                                            DataType="System.Int32"  HeaderStyle-Width = "150px" Visible="false">
                                        </telerik:GridNumericColumn>
                                            <telerik:GridBoundColumn DataField = "CostCenterCode" HeaderText="Cost Center Code" 
                                                DataType="System.String"  HeaderStyle-Width = "150px"   >
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" 
                                                DataType="System.String"  HeaderStyle-Width = "150px"   >
                                            </telerik:GridBoundColumn>   
                                            <telerik:GridCheckBoxColumn DataField = "ExcludeOnlySubCostCenter" HeaderText="Exclude Only Sub C.C." 
                                                DataType="System.Boolean"  HeaderStyle-Width = "140px"  ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" >
                                            </telerik:GridCheckBoxColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true">
                                        </Scrolling>
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                    <PagerStyle AlwaysVisible="true" />
                                </telerik:RadGrid>
                            </td>
                           </tr>
                      </table>  
                
                </telerik:RadPageView>
            </telerik:RadMultiPage>    
        </div>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="Finance_Tiny_TextBox_For_RecordCount" DataType="System.Int32">
</telerik:RadNumericTextBox>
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
