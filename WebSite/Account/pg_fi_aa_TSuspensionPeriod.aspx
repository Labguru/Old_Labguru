<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_aa_TSuspensionPeriod.aspx.cs" Inherits="DentaSoft.Account.pg_fi_aa_TSuspensionPeriod" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
     <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
      
</head>
<body id="body1" runat="server">
    <form id="frmTSuspensionPeriod" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            <table class = "inner_table_forscreeninformation">
                <tr>
                    <td class = "Screen_image" >
                        <img alt = "" src="../Image/Finance_Forest.gif" /> 
                    </td>
                    <td  class ="Screen_definition" align ="left">
                        <asp:Label ID="lblScreenInformation" runat="server" Text="[SUSPENSION PERIOD] : " ></asp:Label>
                    </td>
                    <td class ="help" align ="center">
                        <asp:HyperLink ID="HyperLink1" runat="server" Text="Help"></asp:HyperLink>                                
                        <img alt = "" src="../Image/Finance_helpcentral_icon_30x301.png" />  
                    </td>
                </tr>
            </table>    
            <br />
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Suspension Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td style = "width:150px;" align = "right" >
                                <asp:Label ID="lblSuspensionNo" runat="server" Text="Suspension no" ></asp:Label>
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbSuspensionNo" runat="server" SkinID="Finance_Min_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right"  >
                                <asp:Label ID="lblDescription" runat="server" Text="Description" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblSuspStartdate" runat="server" Text="Susp start date" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpSuspStartdate" runat="server" SkinID="Finance_Mid_DTP">
                                </telerik:RadDatePicker>
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblSuspEndDate" runat="server" Text="Susp end date" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpSuspEndDate" runat="server" SkinID="Finance_Mid_DTP">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblDepreciationBookCode1" runat="server" Text="Depreciation book code"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="cmbDepreciationBookCode1" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Asset Selection" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
		                    <td style = "width:150px;" align = "right" >
                                <asp:Label ID="lblastSuspensionNo" runat="server" Text="Suspension no"></asp:Label>
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbSrSuspensionNo" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblSrDescription" runat="server" Text="Description"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtSrDescription" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblAssetNo" runat="server" Text="Asset no"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbAssetNo" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>&nbsp;
                                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl ="~/Image/search.png"  />
                            </td>
                            <td  align = "right" >
                                <asp:Label ID="lblDepreciationBookCode" runat="server" Text="Depreciation book code"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbDepreciationBookCode" runat="server" SkinID="Finance_Min_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblTagNo" runat="server" Text="Tag no" ></asp:Label>
                            </td>
                            <td align = "left">
                                <telerik:RadComboBox ID="cmbTagNo" runat="server" SkinID="Finance_Min_Combo">
                                </telerik:RadComboBox>&nbsp;
                                <asp:ImageButton ID="imgbtnSearch" runat="server" ImageUrl ="~/Image/search.png"  />
                            </td>
		                    <td align = "right" >
                                <asp:Label ID="lblAssetClassCode" runat="server" Text="Asset class code"></asp:Label>
                            </td> 
                            <td>
                               <telerik:RadComboBox ID="cmbAssetClassCode" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblSrSuspStartDate" runat="server" Text="Susp start date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpSrSuspStartDate" runat="server" SkinID="Finance_Mid_DTP">
                                </telerik:RadDatePicker>
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblSrSuspEndDate" runat="server" Text="Susp end date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpSrSuspEndDate" runat="server" SkinID="Finance_Mid_DTP">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
		                    <td align = "right" >
                                <asp:Label ID="lblFinanceBook" runat="server" Text="Finance book"></asp:Label>
                            </td> 
                            <td >
                                <telerik:RadComboBox ID="cmbFinanceBook" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblAssetLocationCode" runat="server" Text="Asset location code"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbAssetLocationCode" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>&nbsp;
                                <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl ="~/Image/search.png"  />
                            </td>
                        </tr>
                    </table>    
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Asset Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid 
                                    ID ="grdAssetInformation" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="AssetInformation_NeedDataSource"
                                    GridLines="Both"
                                    Width="880px" SkinID="Finance_Grid"
                                    PageSize = "3" Height="320px"
                                    HeaderStyle-HorizontalAlign = "Center"
                                    HeaderStyle-VerticalAlign = "Middle"> 
                                    <MasterTableView Width="100%">
                                        <Columns >
                                            <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" 
                                                DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" >
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" 
                                                DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" >
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridBoundColumn DataField = "AssetNo" HeaderText="Asset No" DataType="System.Int16" />
                                            <telerik:GridBoundColumn DataField = "TagNo" HeaderText="Tag No" DataType="System.Int16" />
                                            <telerik:GridBoundColumn DataField = "DepnCategory" HeaderText="Depn Category" DataType="System.Int16" />
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" DataType="System.Double"/>
                                            <telerik:GridBoundColumn DataField = "AssetLocation" HeaderText="Asset Location" DataType="System.Double"/>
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
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Search Criteria" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable" style = "width:99%;">
                        <tr>
                            <td style = "width:150px;" align = "right" >
                                <asp:Label ID="lblSrSuspensionNo" runat="server" Text="Suspension no"></asp:Label>
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmnSrSuspensionNo" runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                            </td>
                            <td style = "width:200px;" align = "right" >
                                <asp:Label ID="lblSrAssetclasscode" runat="server" Text="Asset class code"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbSrAssetclasscode" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblSrFinanceBook" runat="server" Text="Finance book"></asp:Label>
                            </td> 
                            <td>
                               <telerik:RadComboBox ID="cmbSrFinanceBook" runat="server" SkinID="Finance_Min_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td  align = "right" >
                                <asp:Label ID="lblSrDepreciationBookCode" runat="server" Text="Depreciation book code"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbSrDepreciationBookCode" runat="server" SkinID="Finance_Min_Combo"></telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblsrAssetNo" runat="server" Text="Asset no"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbSrAssetNo" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>&nbsp;
                                <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl ="~/Image/search.png"  />
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblSrTagNo" runat="server" Text="Tag no" ></asp:Label>
                            </td>
                            <td align = "left">
                                <telerik:RadComboBox ID="cmbSrTagNo" runat="server" SkinID="Finance_Min_Combo"></telerik:RadComboBox>&nbsp;
                                <asp:ImageButton ID="ImageButton4" runat="server" ImageUrl ="~/Image/search.png"  />
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblSrAssetLocationCode" runat="server" Text="Asset location code"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbSrAssetLocationCode" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox>&nbsp;
                                <asp:ImageButton ID="ImageButton5" runat="server" ImageUrl ="~/Image/search.png"  />
                            </td>
                        </tr>
                    </table>    
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader5" runat="server" Text="Asset Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid 
                                    ID ="grdAssetDetails" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdAssetDetails_NeedDataSource"
                                    GridLines="Both"
                                    Width="880px" SkinID="Finance_Grid"
                                    HeaderStyle-HorizontalAlign = "Center"
                                    HeaderStyle-VerticalAlign = "Middle">

                                    <MasterTableView Width="100%">
                                        <Columns >
                                            <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle"/>
                                            <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle"/>
                                            <telerik:GridBoundColumn DataField = "SuspensionNo" HeaderText="Suspension No" DataType="System.Int16" />
                                            <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.Int16" />
                                            <telerik:GridBoundColumn DataField = "AssetNo" HeaderText="Asset No" DataType="System.Int16" />
                                            <telerik:GridBoundColumn DataField = "TagNo" HeaderText="Tag No" DataType="System.Int16" />
                                            <telerik:GridBoundColumn DataField = "SuspensionStartDate" HeaderText="Suspension Start Date" DataType="System.Double"/>
                                            <telerik:GridBoundColumn DataField = "SuspensionEndDate" HeaderText="Suspension End Date" DataType="System.Double"/>
                                            <telerik:GridBoundColumn DataField = "DepnCategory" HeaderText="Depn Category" DataType="System.Double"/>
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" DataType="System.Double"/>
                                            <telerik:GridBoundColumn DataField = "AssetLocation" HeaderText="Asset Location" DataType="System.Double"/>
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
