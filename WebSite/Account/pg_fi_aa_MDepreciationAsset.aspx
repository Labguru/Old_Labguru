<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_aa_MDepreciationAsset.aspx.cs" Inherits="DentaSoft.Account.pg_fi_aa_MDepreciationAsset" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
     
</head>
<body id="body1" runat="server">
    <form id="frmMDepreciationAsset" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class = "Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[DEPRECIATION ASSET] : This activity allows you to run the depreciation process for various financial periods across various depreciation books for an asset class.
You have to specify the basis, asset class code and depreciation category before running the depreciation process in the “Maintain Depreciation Setup” activity.  Depreciation is calculated for each of the asset tag for the specified financial year and period as per the depreciation rule set for the depreciation category.
This activity also allows you to confirm or reverse a process run. The depreciation postings are done only on confirmation of the process run. A depreciation process run which is in the “Confirmed” status can be reversed. On reversal, the original account postings done during depreciation processing is reversed. You can also delete the process run details that are in the “Processed” status."></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
               
            <br />
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Depreciation Asset Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type"></asp:Label>
                            </td> 
                            <td style = "width:300px;">
                                <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                            </td> 
                            <td  style = "width:300px;">
                                <telerik:RadComboBox ID="cmbCompany" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblProcessRunNo" runat="server" Text="Process run no" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtProcessRunNo" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                            </td>
                            <td  align = "right" >
                                <asp:Label ID="lblProcessDate" runat="server" Text="Process date"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpProcessDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblDepreciationBookCode" runat="server" Text="Depreciation book"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbDepreciationBookCode" runat="server" SkinID="Finance_Min_Combo"></telerik:RadComboBox>
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblPostingCostCenter" runat="server" Text="Posting cost center" ></asp:Label>
                            </td>
                            <td align = "left">
                                <telerik:RadComboBox ID="cmbPostingCostCenter" runat="server" SkinID="Finance_Min_Combo"></telerik:RadComboBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Financial Calendar Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblFinancialYearCode" runat="server" Text="Financial year" ></asp:Label>
                            </td> 
                            <td style = "width:300px;">
                                <telerik:RadComboBox ID="cmbFinancialYear" runat="server" SkinID="Finance_Min_Combo"></telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblFinancialPeriodUpto" runat="server" Text="Financial period upto"></asp:Label>
                            </td> 
                            <td style = "width:300px;">
                                <telerik:RadComboBox ID="cmbFinancialPeriodUpto" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblProcessUpToDate" runat="server" Text="Process upto date"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpProcessUpToDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                            </td>
                            <td align = "right">
                            </td>
                            <td align = "left">
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Asset Selection" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblBasic" runat="server" Text="Basic"></asp:Label>
                            </td> 
                            <td style = "width:300px;">
                                <telerik:RadComboBox ID="cmbBasic" runat="server" SkinID="Finance_Min_Combo"></telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblAssetClassCode" runat="server" Text="Asset class" ></asp:Label>
                            </td> 
                            <td  style = "width:300px;">
                                <telerik:RadComboBox ID="cmbAssetClassCode" runat="server" SkinID="Finance_Min_Combo"></telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblOption" runat="server" Text="Option"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbOption" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td  align = "right" >
                                <asp:Label ID="lblDepreciationCategory" runat="server" Text="Depreciation category"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbDepreciationCategory" runat="server" SkinID="Finance_Min_Combo"></telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                
                            </td> 
                            <td>
                            </td>
                            <td align = "right">
                                
                            </td>
                            <td align = "right">
                                <asp:Button ID="btnViewDetails" runat="server" Text="Get Details" CssClass = "Button"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Depreciation Process Detail" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid 
                                    ID ="grdDepreciationProcessDetail" 
                                    OnNeedDataSource="DepreciationProcessDetail_NeedDataSource"
                                    runat ="server" 
                                    runat ="server" 
                                    AllowPaging = "true" 
                                    AutoGenerateColumns="false" 
                                    GridLines="None"
                                    Width="880px" SkinID="Finance_Grid"
                                    PageSize = "10"
                                    > 
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                        <Columns >
                                            <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" DataType="System.Boolean" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" />
                                            <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" DataType="System.Boolean" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" />
                                            <telerik:GridBoundColumn DataField = "AssetNo" HeaderText="Asset No" DataType="System.Int16" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "AssetDescription" HeaderText="Asset description" DataType="System.Int16" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "TagNo" HeaderText="Tag No." DataType="System.Double" HeaderStyle-Width="200px"/>                                            
                                            <telerik:GridBoundColumn DataField = "TagDescription" HeaderText="Tag Description" DataType="System.Int16" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "YearCode" HeaderText="Year Code" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "YearStartDate" HeaderText="Year Start Date" DataType="System.Double" HeaderStyle-Width="200px"/>                                            
                                            <telerik:GridBoundColumn DataField = "YearEndDate" HeaderText="Year End Date" DataType="System.Int16" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "PeriodCode" HeaderText="Period" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "PeriodStartDate" HeaderText="Period Start Date" DataType="System.Double" HeaderStyle-Width="200px"/>                                            
                                            <telerik:GridBoundColumn DataField = "PeriodEndDate" HeaderText="Period End Date" DataType="System.Int16" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "DepnCategory" HeaderText="Depriciation Category" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "DepnCharge" HeaderText="Depriciation Charge" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "SuspensionDepn" HeaderText="Suspension Depriciation" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "DepnRuleNo" HeaderText="Depriciation Rule No" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "SuspensionTotal" HeaderText="Suspension Total" DataType="System.String" HeaderStyle-Width="200px"/>
                                            <telerik:GridBoundColumn DataField = "DepreciationTotal" HeaderText="Depreciation Total" DataType="System.String" HeaderStyle-Width="200px"/>
                                        </Columns>
                                    </MasterTableView>
                                    
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true"/>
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
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="Finance_Tiny_TextBox" DataType="System.Int32"></telerik:RadNumericTextBox>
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
