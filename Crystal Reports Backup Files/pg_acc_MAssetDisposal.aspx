<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_acc_MAssetDisposal.aspx.cs" Inherits="DentaSoft.Account.pg_acc_MAssetDisposal" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script> 
     
</head>
<body id="body1" runat="server">
    <form id="frmMAssetDisposal" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class = "Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[ASSET DISPOSAL] : This activity allows you to create and maintain the asset disposal and retirement details. The asset retirement is done at the asset-tag level. Some asset-tags are disposed of through sale and those asset-tags that cannot be used or sold are written-off as scrap. During asset retirement if the retirement type for the asset-tag is specified as Sale then system automatically generates Invoice for the sale of those asset-tags. On authorization of the retirement number for a particular asset-tag combination, the status of the asset-tag is updated as “Retired”. There is also a provision to reverse the retirement of an asset-tag. On reversal, the accounting entry posted during asset retirement is reversed."></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Asset Disposal Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td SkinID="Finance_Mid_Text" align = "right">
                                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                            </td>
                            <td width="230px">
                                <telerik:RadComboBox ID="cmbCompany" Runat="server" SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                            <td width="150px" align = "right">
                                <asp:Label ID="lblNumberingtype" runat="server" Text="Numbering type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingtype" Runat="server"  SkinID="Finance_Mid_Combo"></telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblAssetDisposalNo" runat="server" Text="Asset disposal no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAssetDisposalNo" Runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right">
                                <asp:Label ID="lblAssetDisposalDate" runat="server" Text="Asset disposal date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpAssetDisposalDate" Runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Reference entry number"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry Date"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblGenerateauthorizedinvoice" runat="server" Text="Generate authorized invoice"></asp:Label>
                            </td>
                            <td >
                                <telerik:RadComboBox ID="cmbGenerateauthorizedinvoice" Runat="server"  SkinID="Finance_Mid_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <asp:Label ID="lblParticulars" runat="server" Text="Particulars"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtParticulars" runat="server" SkinID="Finance_Mid_Remark_Text"></telerik:RadTextBox>  
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Account Mapping Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid 
                                    ID ="grdAssetInformation" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdAssetInformation_NeedDataSource"
                                    GridLines="Both"
                                    Width="880px" SkinID="Finance_Grid"
                                    >
                                    
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                        <Columns >
                                            <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" DataType="System.Boolean" HeaderStyle-Width = "30px" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle" />
                                            <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" DataType="System.Boolean" HeaderStyle-Width = "35px" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle" />
                                            <telerik:GridBoundColumn DataField = "AssetNo" HeaderText="Asset No." DataType="System.Boolean" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "AssetDescription" HeaderText="Asset Description" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "TagNo" HeaderText="Tag No." DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "TagDescription" HeaderText="Tag Description" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "AssetLocationCode" HeaderText="Asset Location" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "AssetClassCode" HeaderText="Asset Class" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "AssetCost" HeaderText="Asset Cost" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "CumulativeDepretiation" HeaderText="Cumulative Depretiation" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "AssetBookValue" HeaderText="Asset Book Value" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "RetirementType" HeaderText="Retirement Type" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "RetirementDate" HeaderText="Retirement Date" DataType="System.String" HeaderStyle-Width="150px" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"/>
                                            <telerik:GridBoundColumn DataField = "Customer" HeaderText="Customer" DataType="System.String" HeaderStyle-Width="250px"/>
                                            <telerik:GridBoundColumn DataField = "SaleValue" HeaderText="Sale Value" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "GainLoss" HeaderText="Gain Loss" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "InvoiceNo" HeaderText="Invoice No." DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Remark" HeaderText="Remark" DataType="System.String" HeaderStyle-Width="500px"/>
                                            <telerik:GridBoundColumn DataField = "ModifyBy" HeaderText="Modify By" DataType="System.Double" HeaderStyle-Width="300px"/>
                                            <telerik:GridBoundColumn DataField = "ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.Double" HeaderStyle-Width="150px"/>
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
                                SkinID="Finance_Tiny_TextBox_For_RecordCount" DataType="System.Int32"></telerik:RadNumericTextBox>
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
