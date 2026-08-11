<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_MInterestIndicator.aspx.cs" Inherits="DentaSoft.Account.pg_fi_acc_MInterestIndicator" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script> 
    <script type="text/javascript" src="/scripts/Script.js"></script>
     
</head>
<body id="body1" runat="server">
    <form id="frmInterestindicator" runat="server">
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="INTEREST INDICATOR"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image"/>
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>            
                <div class="Control_Holder">
                    <table class ="PanelTable" border="0">
                        <tr>
                            <td class="TD2">
                                &nbsp;
                            </td> 
                            <td class="TD3">
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                                
                            </td>                         
                            <td class="TD4">
                                <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Finance_Text_Mid" AutoCompleteType="Disabled"> </telerik:RadTextBox>  
                                <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"/>
                                <asp:RequiredFieldValidator ID="rqfvCode" runat="server" 
                                    ControlToValidate="txtCode" Display="None" ErrorMessage="*" 
                                    SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>                                                            
                            </td> 
                            <td class="TD6">
                                &nbsp;
                            </td>
                            <td class="TD5">
                                &nbsp;
                            </td>
                         </tr>
                         
                         <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>    
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Finance_Text_Mid" AutoCompleteType="Disabled"> </telerik:RadTextBox>                                                    
                                <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" 
                                    ControlToValidate="txtDescription" Display="None"
                                    SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>                                
                            </td>
                            <td>
                                &nbsp;
                            </td>
                         </tr>                
                         <tr>
                             <td>
                                    &nbsp;
                             </td>
                             <td>
                                <asp:Label ID="lblPenaltyOn" runat="server" Text="Penalty On" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td colspan="2">
                                <telerik:RadComboBox ID="cmbPenaltyOn" runat="server" SkinID="Finance_Combo"></telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfvPenaltyOn" runat="server" 
                                    ControlToValidate="cmbPenaltyOn" Display="None" SetFocusOnError="True" 
                                    ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                            </td> 
                            <td>
                                &nbsp;
                            </td>
                           </tr>
                           <tr>   
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblPenaltyType" runat="server" Text="Penalty Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadComboBox ID="cmbPenaltyType" runat="server" 
                                    SkinID="Finance_Combo" AutoPostBack="True" ></telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfvPenaltyType" runat="server" 
                                    ControlToValidate="cmbPenaltyType" Display="None" SetFocusOnError="True" 
                                    ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                            </td>         
                            <td>
                                &nbsp;
                            </td>                   
                         </tr>
                         <tr>
                            <td>
                                &nbsp;
                            </td>
                             <td>
                                <asp:Label ID="lblApplicability" runat="server" Text="Applicability" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbApplicability" runat="server"
                                    SkinID="Finance_Combo"></telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfvApplicability" runat="server" 
                                    ControlToValidate="cmbApplicability" Display="None" SetFocusOnError="True" 
                                    ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                                &nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblBy" runat="server" Text="By"></asp:Label>
                            </td>
                             <td>
                                <telerik:RadTextBox ID="txtDays" runat="server" SkinID="Finance_Text_For_SmallInt" AutoCompleteType="Disabled"></telerik:RadTextBox>                                
                                &nbsp;<asp:Label ID="lblDays" runat="server" Text="Days"></asp:Label> 
                            </td>
                            <td>
                                   
                                <asp:RequiredFieldValidator ID="rqfvDays" runat="server" 
                                    ControlToValidate="txtDays" Display="None" SetFocusOnError="True" 
                                    ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                            </td>                            
                           </tr>
                           <tr>
                            <td>
                                &nbsp;
                            </td>
                             <td>
                                <asp:Label ID="lblCalculateFrom" runat="server" Text="Calculate From" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td colspan="2">
                                <telerik:RadComboBox ID="cmbCalculateFrom" runat="server" 
                                    SkinID="Finance_Combo" AutoPostBack="True"></telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfvCalculateFrom" runat="server" 
                                    ControlToValidate="cmbCalculateFrom" Display="None" SetFocusOnError="True" 
                                    ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                            </td>
                            <td>
                                &nbsp;
                            </td>                            
                         </tr>
                        <tr> 
                            <td>
                                &nbsp;
                            </td>                                                      
                            <td valign="top">
                                <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtRemark" AutoCompleteType="Disabled" runat="server" Height="50px" SkinID="Finance_Text_Mid" MultiLine="true"></telerik:RadTextBox>
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Interest Indicator Detail" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid
		                        ID ="grdInterestIndicator" 
		                        runat ="server" 
		                        SkinID="Finance_Grid" 		                        
		                        OnPreRender="grdInterestIndicator_PreRender" 		                        
		                        OnNeedDataSource="grdInterestIndicator_NeedDataSource"
		                        OnItemDataBound="grdInterestIndicator_ItemDataBound"
		                        OnItemCommand="grdInterestIndicator_ItemCommand"		                        
		>		
		<MasterTableView TableLayout="Fixed" Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
			<Columns>
				<telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
				<telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
				<telerik:GridNumericColumn DataField = "InterestIndicatorDetailID" UniqueName="InterestIndicatorDetailID" Visible="false" NumericType = "Number"/>
				<telerik:GridNumericColumn DataField = "InterestIndicatorID" UniqueName="InterestIndicatorID" Visible="false" ReadOnly="true" NumericType = "Number"/>
				<telerik:GridDropDownColumn DataField = "CurrencyID" UniqueName = "CurrencyID" HeaderText="Currency"  HeaderStyle-Width="200px" DataType="System.Int32" ListTextField="Description" ListValueField="CurrencyID" DataSourceID="dsCurrencyID"></telerik:GridDropDownColumn>
				<telerik:GridNumericColumn DataField = "AmountFrom" UniqueName = "AmountFrom" HeaderText="Amount From" DataType="System.Decimal" HeaderStyle-Width="150px"/>
				<telerik:GridNumericColumn DataField = "Rate" UniqueName = "Rate" HeaderText="Rate" DataType="System.Decimal" HeaderStyle-Width="150px"/>
				<telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
				<telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
				<telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
				<telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
			</Columns>
		</MasterTableView>
		<ClientSettings AllowKeyboardNavigation="true" >
		<Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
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
                            <asp:ImageButton ID="imgbtnLanguageSetting" runat="server" ImageUrl="../Image/language.bmp"
                            OnClientClick="Open_Language_Setting_Window();" />
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button" Width="55px" CommandName = "Refresh" onclick="btnRefresh_Click"/>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button" Width="50px" CommandName = "Search" onclick="btnSearch_Click"/> <%--OnClientClick="ShowConfirmation()"--%>
                            <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button" Width="55px" CommandName="Reverse"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px" ValidationGroup="SavingValidation" OnClick ="btnSave_Click" CommandName = "Save"/>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Width="45px" onclick="btnDelete_Click" CommandName="Delete"/>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button" Width="45px" onclick="btnClear_Click" CommandName="Clear"/>
                            <%--OnClientClick="PromptMsg()"--%></asp:Panel>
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
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" ShowMessageBox="true" ShowSummary="false"/>
                        </td>
                    </tr>
                </table>
            </div>
            <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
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
                    <td align="right">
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
        </telerik:RadToolTip>
            
                <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        </telerik:RadAjaxPanel>
        <asp:SqlDataSource ID="dsCurrencyID" runat="server" OnInit= "dsCurrencyID_Init"></asp:SqlDataSource>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" skinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
    </form>
</body>
</html>
