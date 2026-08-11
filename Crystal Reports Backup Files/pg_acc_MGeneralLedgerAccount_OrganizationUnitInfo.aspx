<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_acc_MGeneralLedgerAccount_OrganizationUnitInfo.aspx.cs" Inherits="DentaSoft.Account.pg_acc_MGeneralLedgerAccount_OrganizationUnitInfo" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
     
</head>
<body id="body1" runat="server">
    <form id="form1" runat="server">
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="General Ledger Account : Organization Unit Wise Information"></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="Control_Holder_Head"> 
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Organization Unit Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
            <div class="Control_Holder">
            <table class ="PanelTable">
                <tr>
                    <td class="trWidth" align = "right">
                        <asp:Label ID="lblCodeCap" runat="server" Text="Code"></asp:Label>
                    </td> 
                    <td>
                        <asp:Label ID="lblCode" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                    </td>
                </tr>
                 <tr>
                    <td align="right" >
                        <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblDescription" runat="server" SkinID="Finance_ReadOnly_Max_Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" >
                        <asp:Label ID="lblOrganizationUnit" runat="server" Text="Organization unit" ></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server"  SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                    </td>
                </tr>
                
            </table>
        </div>
         </div>
            <div class="Control_Holder_Head"> 
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Control Data" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
            <div class="Control_Holder">
            <table class ="PanelTable">
                 <tr>
                    <td style="width:190px" align = "right">
                       <asp:Label ID="lblAuthorizationGroup" runat="server" Text="Authorization group"></asp:Label>
                    </td> 
                    <td style="width:250px">
                        <telerik:RadComboBox ID="cmbAuthorizationGroup" runat="server"  SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                    </td>
                    <td style="width:150px" align="right" >
                        <asp:Label ID="lblAccountCurrency" runat="server" Text="Account currency"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox  ID="cmbAccountCurrency" runat="server"  SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                    </td>
                </tr>
                 <tr>
                    <td align="right" >

                    </td>
                    <td>
                        <asp:CheckBox ID="chkBlockForPosting" runat="server" Text="Block for posting"></asp:CheckBox>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkOnlyBalanceInLocalCurrency" runat="server" Text="Only balance in local currency"></asp:CheckBox>
                    </td>
                </tr>
                
            </table>
        </div>
         </div>         
            <div class="Control_Holder_Head"> 
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Interest Calculate " SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
            <div class="Control_Holder">
            <table class ="PanelTable">
                 <tr>
                    <td style="width:190px" align = "right">
                        <asp:Label ID="lblInterestCalculateFrequency" runat="server" Text="Interest calc. frequency"></asp:Label>
                    </td> 
                    <td style="width:250px">
                        <telerik:RadTextBox ID="txtInterestCalculateFrequency" runat="server"  SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                    </td>
                    <td style="width:150px" align="right" >
                        <asp:Label ID="lblInterestIndicator" runat="server" Text="Interest indicator"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox  ID="cmbInterestIndicator" runat="server"  SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td align="right" >
                        <asp:Label ID="lblKeyDateofLastInterestCalculate" runat="server" Text="Key date of last interest calc."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker  ID="dtpKeyDateofLastInterestCalculate" runat="server"  SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                    </td>
                    <td align="right" >
                        <asp:Label ID="lblDateofLastInterestRun" runat="server" Text="Date of last interest run"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker  ID="dtpDateofLastInterestRun" runat="server"  SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                    </td>
                </tr>
            </table>
        </div>
         </div> 
          <div class="Control_Holder_Head"> 
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader5" runat="server" Text="Opening Balance" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
            <div class="Control_Holder">
            <table class="PanelTable">
                    <tr>
                        <td >
                            <telerik:RadGrid 
                                ID ="grdOpeningBalance" 
                                runat ="server" 
                                AutoGenerateColumns="false" 
                                AllowPaging = "true" 
                                OnNeedDataSource="grdOpeningBalance_NeedDataSource"
                                GridLines="Both"
                                Width="880px" SkinID="Finance_Grid"
                                PageSize = "3" Height="320px"
                                HeaderStyle-HorizontalAlign = "Center"
                                HeaderStyle-VerticalAlign = "Middle"> 
                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns >
                                        <telerik:GridBoundColumn  DataField = "Currency" HeaderText="Currency" 
                                            DataType="System.Boolean"  HeaderStyle-Width = "150px"   >
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField = "Balance" HeaderText="Balance" 
                                            DataType="System.Boolean"  HeaderStyle-Width = "150px"   >
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField = "DRCR" HeaderText="DR/CR" 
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
            </div>
         </div>       
            <div class="Control_Holder_Head"> 
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Cost Center Setup  " SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
            <div class="Control_Holder">
            <table class ="PanelTable">
                <tr>
                    <td class="trWidth" align = "right">
                        <asp:Label ID="lblPosting" runat="server" Text="Posting"></asp:Label>
                    </td> 
                    <td >
                        <telerik:RadComboBox ID="cmbPosting" runat="server"  SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                    </td>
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
                    <td><asp:CheckBox ID="chkAllowChangeOfDistributionAtVoucherLevel" runat="server" 
                            text="Allow change of distribution at voucher level" Enabled="False" /></td>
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
                                HeaderStyle-VerticalAlign = "Middle"> 
                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns >
                                        <telerik:GridBoundColumn  DataField = "CostCenter" HeaderText="Cost Center" 
                                            DataType="System.Boolean"  HeaderStyle-Width = "150px"   >
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField = "Distribution" HeaderText="Distribution %" 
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
              <%-- NEW --%>
                <table class="PanelTable" width="880px">
                        <tr>
                            <td style="width:330px">
                                <telerik:RadGrid SkinID="Finance_Grid"  
                                    ID ="grdValidCostCenter" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    OnNeedDataSource="grdValidCostCenter_NeedDataSource"
                                    GridLines="Both"
                                    Width="400px" Height="200px" AllowMultiRowSelection="true">
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                        <Columns >
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" 
                                                DataType="System.Boolean"  HeaderStyle-Width = "175px"   >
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
                            <td style="width:430px">
                                <telerik:RadGrid SkinID="Finance_Grid"  
                                    ID ="grdExcludeCostCenter" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    OnNeedDataSource="grdExcludeCostCenter_NeedDataSource"
                                    GridLines="Both"
                                    Width="400px"
                                    Height="200px" AllowMultiRowSelection="true">
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                        <Columns >
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" 
                                                DataType="System.Boolean"  HeaderStyle-Width = "175px"   >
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
                        <asp:Label ID="lblCreationDate" runat="server" Text="15/03/2010"></asp:Label>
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
                        <asp:Label ID="lblModificationDate" runat="server" Text="15/03/2010"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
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
