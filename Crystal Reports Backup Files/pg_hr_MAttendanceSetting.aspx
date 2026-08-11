<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MAttendanceSetting.aspx.cs" Inherits="DentaSoft.HR.pg_hr_MAttendanceSetting" Theme="MetaCubeSkin" StylesheetTheme="HRSkin"%>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title></title>
<script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/Script.js" type="text/javascript"></script>
     

    <style type="text/css">
        .style1
        {
            color: #000000;
        }
    </style>
</head>
<body id="body1" runat="server">
    <form id="frmMAssignHeadSalaryStructure" runat="server">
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
        <telerik:RadAjaxPanel ID="ajxpnl" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/HR_Screen_Image.gif" />
                    </td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[ATTENDANCE SETTING] : In a company, there may be group of employees for whom the attendance tracking system will be of different types, for example, in a manufacturing unit,  for managers, daily attendance will be tracked whereas for workers it will be based on hours. Thus to make the option easy settings of attendance details with various options is provided. You can create different types of attendance heads and assign them to employees."></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/HR_Screen_Help.gif" vspace="-20px" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Attendance Setting Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable" width = "100%">
                        <tr>
                            <td align = "right" class="trWidth"> 
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td style= "width:270px;">
                                <telerik:RadTextBox ID="txtCode" runat="server"  SkinID="HR_Mid_Text" ></telerik:RadTextBox>
                      
                                 &nbsp; <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"/>
                                
                                <asp:RequiredFieldValidator ID="rqfvCode" runat="server" 
                                    ControlToValidate="txtCode" Display="None" ErrorMessage="*" 
                                    SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                      
                            </td>
                             </tr>
                        <tr>
                            <td align = "right">
                                <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>    
                            </td>
                            <td>
                            <telerik:RadTextBox ID="txtDescription" runat="server"  SkinID="HR_Description_Text"></telerik:RadTextBox>   
                            
                            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" 
                                    ControlToValidate="txtDescription" Display="None"
                                    SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>    
                            
                            </td>
                        </tr>
                    </table>
                </div>
            </div> 
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Assign Heads To Salary Structure Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable" width = "100%">
                        <tr>
                            <td align = "right" style= "width:150px;"  >
                                <asp:Label ID="lblSalaryCalculation" runat="server" Text="Salary calculation" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td style= "width:270px;" >
                                <telerik:RadComboBox ID="cmbSalaryCalculation" runat="server" SkinID="HR_Mid_Combo"  MarkFirstMatch="true" Filter="Contains"  ></telerik:RadComboBox>  
                                  <asp:RequiredFieldValidator ID="rqfvSalaryCalculation" runat="server" 
                                    ControlToValidate="cmbSalaryCalculation" Display="None"
                                    SetFocusOnError="True" ValidationGroup="SavingValidation">
                                 </asp:RequiredFieldValidator>  
                            
                            </td>
                            <td  align = "right" style= "width:200px;" >
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblAttendanceType" runat="server" Text="Attendance type" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbAttendanceType" runat="server" SkinID="HR_Mid_Combo"  MarkFirstMatch="true" Filter="Contains"  ></telerik:RadComboBox>   
                                 <asp:RequiredFieldValidator ID="rqfvAttendanceType" runat="server" 
                                        ControlToValidate="cmbAttendanceType" Display="None"
                                        SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>                              </td>
                            <td  align = "right">
                                <asp:Label ID="lblOverTimeForDayAttendance" runat="server" Text="Over time for day attendance" SkinID="RequiredField"></asp:Label>    
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOverTimeForDayAttendance" runat="server" SkinID="HR_Mid_Combo"  MarkFirstMatch="true" Filter="Contains"  ></telerik:RadComboBox> 
                                   <asp:RequiredFieldValidator ID="rqfvOverTimeForDayAttendance" runat="server" 
                                        ControlToValidate="cmbOverTimeForDayAttendance" Display="None"
                                        SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>  
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblAllotmentType" runat="server" Text="Allotment type" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbAllotmentType" runat="server" SkinID="HR_Mid_Combo"  MarkFirstMatch="true" Filter="Contains"  ></telerik:RadComboBox>    
                                <asp:RequiredFieldValidator ID="rqfvAllotmentType" runat="server" 
                                        ControlToValidate="cmbAllotmentType" Display="None"
                                        SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>  
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblSalaryCalendarDays" runat="server" Text="Salary calendar days" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadComboBox ID="cmbSalaryCalendarDays" runat="server" SkinID="HR_Mid_Combo"  MarkFirstMatch="true" Filter="Contains"  ></telerik:RadComboBox>  
                                  <asp:RequiredFieldValidator ID="rqfvSalaryCalendarDays" runat="server" 
                                        ControlToValidate="cmbSalaryCalendarDays" Display="None"
                                        SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>  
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
                                <asp:Label ID="lblCreationDate" runat="server" ></asp:Label>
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
                                <asp:Label ID="lblModificationDate" runat="server" ></asp:Label>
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
                            <telerik:RadNumericTextBox  ID="txtRecord" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount" DataType="System.Int32">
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
