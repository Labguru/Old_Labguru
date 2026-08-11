<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ctrl_MMapCostElementToCostCenter.aspx.cs" Inherits="DentaSoft.Controlling.pg_ctrl_MMapCostElementToCostCenter" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/Scripts/collapsible_div.js"></script> 
</head>
<body id="body1" runat="server">
    <form id="frmMMapCostElementToCostCenter" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class = "Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[MAP COST ELEMENT TO COST CENTER] : The “Map Cost Element to Cost Center” screen allows you to map the cost element to the selected cost center. You can specify the effective dates for the mapping. Only active cost elements can be mapped to an active cost center. You can also view the cost elements that are mapped to the relevant cost centers."></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Cost Center Detail" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class ="PanelTable">
                        <tr >
                            <td style = "width:150px;" align = "right">
                                <asp:Label ID="lblCostCenter" runat="server" Text="Cost center"></asp:Label>
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbCostCenter" runat="server" SkinID="Finance_Mid_Text"></telerik:RadComboBox> 
                            </td>
                            <td style = "width:150px;" align="right" >
                                <asp:Label ID="lblDescription" runat="server" Text="Description" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDescription" runat="server"  SkinID="Finance_Max_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                    </table>    
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Cost Element" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class ="PanelTable">
                        <tr >
                            <td style = "width:150px;" align = "right">
                                <asp:Label ID="lblElementType" runat="server" Text="Element type"></asp:Label>
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadComboBox ID="cmbElementType" runat="server" SkinID="Finance_Mid_Text"></telerik:RadComboBox> 
                            </td>
                            <td style = "width:150px;" align="right" >
                            </td>
                            <td>
                            </td>
                        </tr>
                    </table>    
                </div>
            </div>    
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Search criteria" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class ="PanelTable">
                        <tr >
                            <td style = "width:150px;" align = "right">
                                <asp:Label ID="lblCostElementFrom" runat="server" Text="Cost element from" ></asp:Label>
                            </td> 
                            <td style = "width:250px;">
                                <telerik:RadTextBox ID="txtCostElementFrom" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                            </td>
                            <td align="right" style = "width:150px;"  >
                                <asp:Label ID="lblCostElementTo" runat="server" Text="Cost element to" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCostElementTo" runat="server" SkinID="Finance_Mid_Text">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr >
                            <td align = "right">
                                <asp:Label ID="lblEffectiveFrom" runat="server" Text="Effective from" ></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpEffectiveFrom" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblEffectiveTo" runat="server" Text="Effective to" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEffectiveTo" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Cost Element Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid 
                                    ID ="grdCostElementDetails" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdCostElementDetails_NeedDataSource"
                                    GridLines="Both"
                                    Width="880px"
                                    PageSize = "3" Height="320px"
                                    HeaderStyle-HorizontalAlign = "Center"
                                    HeaderStyle-VerticalAlign = "Middle"
                                    AllowMultiRowSelection="true"
                                    SkinID="Finance_Grid"
                                    > 
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                            <telerik:GridClientSelectColumn ItemStyle-Width = "50px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" />
                                            <telerik:GridBoundColumn DataField = "CostElement" HeaderText="Cost Center" DataType="System.Int16" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.Double" HeaderStyle-Width="150px" />                                            
                                            <telerik:GridBoundColumn DataField = "EffectiveFrom" HeaderText="Effective From" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "EffectiveTo" HeaderText="Effective To" DataType="System.String" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Behaviour" HeaderText="Detail / Grpup" DataType="System.Int16" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField = "Traceability" HeaderText="Traceability" DataType="System.String" HeaderStyle-Width="150px"/>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true"/>
                                        <Selecting AllowRowSelect ="true" UseClientSelectColumnOnly ="true" />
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
