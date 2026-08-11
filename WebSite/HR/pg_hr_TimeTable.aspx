<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_TimeTable.aspx.cs" Inherits="HR.pg_HR_TimeTable" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>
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
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxPanel ID="ajxmngr" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/HR_Screen_Image.gif" />
                    </td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="This activity allows you to create and maintain the time table details. You specify a unique ID and description for the time table. The time table should be mapped to a leave calendar. You can also specify the weekly off and shift details for the time table."></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/HR_Screen_Help.gif" vspace="-20px" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Time Table Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable" border = "0">
                        <tr>
                            <td align="right" style = "width:200px;">
                                <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                            </td>
                            <td style = "width:270px;">
                                <telerik:RadTextBox ID="txtCode" runat="server" SkinID="HR_Mid_Text"></telerik:RadTextBox> 
                                &nbsp;
                                <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"/>
                            </td>
                            <td align="right" style="width:120px;">
                                <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDescription" runat="server"  SkinID="HR_Max_Text">
                                </telerik:RadTextBox>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblEffectivefrom" runat="server" Text="Effective from"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEffectivefrom" runat="server" SkinID="HR_Mid_DTP">
                                </telerik:RadDatePicker> 
                            </td>
                            <td  align = "right">
                                <asp:Label ID="lblEffectiveto" runat="server" Text="Effective to" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEffectiveto" runat="server" SkinID="HR_Mid_DTP">
                                </telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                             <td align = "right" >
                                <asp:Label ID="lblAttendanceLeaveCalendar" runat="server" Text="Attendance leave calendar"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAttendanceLeaveCalendar" runat="server" SkinID="HR_Mid_Text"></telerik:RadTextBox>
                                &nbsp;
                                <asp:ImageButton ID="imgbtnAttendanceLeaveCalendarCode" runat="server" ImageUrl="../Image/Component_Search.png"/>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblAttendanceLeaveCalendarDescription" runat="server" Text="Description"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAttendanceLeaveCalendarDescription" runat="server" SkinID="HR_Description_Text"></telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCalendarID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right">
                                <asp:Label ID="lblRemark" runat="server" Text="Remark" ></asp:Label>
                            </td>
                            <td  colspan="3">
                                <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="HR_Mid_Remark_Text">
                                </telerik:RadTextBox>&nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Weekly Off Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">                                     
                    <table class="PanelTable">
                        <tr>
                            <td  align = "right" style = "width:200px;">
                                <asp:Label ID="lblLeaveBasis" runat="server" Text="Leave basis"></asp:Label>
                            </td>
                            <td style = "width:270px;">
                                <telerik:RadComboBox ID="cmbLeaveBasis" Runat="server"  SkinID="HR_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td style = "width:120px;" align="right">
                                <asp:Label ID="lblSunday" runat="server" Text="Sunday"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbSunday" Runat="server" SkinID="HR_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblMonday" runat="server" Text="Monday"></asp:Label>
                            </td>
                            <td >
                                <telerik:RadComboBox ID="cmbMonday" Runat="server" SkinID="HR_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblTuesday" runat="server" Text="Tuesday" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbTuesday" runat="server" SkinID="HR_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblWednesday" runat="server" Text="Wednesday"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbWednesday" Runat="server" SkinID="HR_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>                                        
                            <td align="right"  >
                                <asp:Label ID="lblThursday" runat="server" Text="Thursday" ></asp:Label>
                            </td>
                            <td >
                                <telerik:RadComboBox ID="cmbThursday" Runat="server" SkinID="HR_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td align = "right" >
                                <asp:Label ID="lblFriday" runat="server" Text="Friday" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbFriday" runat="server" SkinID="HR_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                            <td align = "right" >
                                <asp:Label ID="lblSaturday" runat="server" Text="Saturday" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbSaturday" runat="server" SkinID="HR_Mid_Combo">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>                                    
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Shift Informtaion" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                        <tr>
                            <td >
                                <telerik:RadGrid SkinID="HR_Grid"  
                                    ID ="grdShiftInformtaion" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdShiftInformtaion_NeedDataSource"
                                    GridLines="Both"
                                    HeaderStyle-HorizontalAlign = "Center"
                                    HeaderStyle-VerticalAlign = "Middle"
                                    AllowMultiRowSelection="true"
                                    onprerender="grdShiftInformtaion_PreRender"
                                    >

                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace">
                                        <Columns >
                                            <telerik:GridClientSelectColumn ItemStyle-HorizontalAlign ="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="30px" />
                                            <telerik:GridBoundColumn DataField = "SequenceNo" HeaderText="Sequence No" DataType="System.Int16" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "ShiftCode" HeaderText="Shift Code" DataType="System.Int16"  HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "ShiftDescription" HeaderText="Shift Description" DataType="System.Double" HeaderStyle-Width="150px"/>
                                            <telerik:GridDropDownColumn ListTextField="Description" DataField = "TimeType" HeaderText="Time Type" DataType="System.Int16" HeaderStyle-Width = "300px" ItemStyle-Width = "300px" DataSourceID="SqlDataSource2" DropDownControlType="DropDownList"/>
                                            <telerik:GridBoundColumn DataField = "StartTime" HeaderText="Start Time" DataType="System.Int16"  HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "EndTime" HeaderText="End Time" DataType="System.Int16" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "TotalTime" HeaderText="Total Time" DataType="System.Double" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField = "BreakTime" HeaderText="Break Time" DataType="System.Double" HeaderStyle-Width="100px"/>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true"/>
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
                    <td align="left" style="width: 147px; table-layout: fixed" valign="middle" align = "center">
                        <asp:LinkButton ID="lnkbtnPrevious" Height = "18px" runat="server" ><</asp:LinkButton>
                        <asp:TextBox ID="txt" runat="server" Width="50px" CssClass="Asp_TextBox"></asp:TextBox>
                        <asp:Label ID="Label2" Height = "16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height = "16px" runat="server" Text = "100000" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnLast" Height = "18px" runat="server" >></asp:LinkButton>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button" Width="55px" />
                        <asp:Button ID="Button1" runat="server" Text="Search" CssClass="Operation_Button" Width="50px" />                                
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button" Width="40px" />
                        <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button" Width="85px" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button" Width="70px" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button" Width="87px" />
                        <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button" Width="55px" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Width="45px" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button" Width="45px" />
                        <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px" />
                    </td>
                </tr>
            </table>
            <div class="Control_Holder_Head">
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderMessage" runat="server" Text="
                    Message" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
                <table class="PanelTable">
                    <tr>
                        <td style="color: Red;">
                            Any Message To communicate With User
                        </td>
                    </tr>
                </table>
            </div>
    </telerik:RadAjaxPanel>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:METACUBEConnectionString %>" 
        SelectCommand="SELECT * FROM [Table_1]"></asp:SqlDataSource>
        
    <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
            ConnectionString="<%$ ConnectionStrings:METACUBEConnectionString %>" SelectCommand="select [TimeTypeid], [description] from [Auto_common_timetype] order by [description]">
        </asp:SqlDataSource>

    </form>
</body>
</html>
