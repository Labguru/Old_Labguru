<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Hr_TProcess_Attendance.aspx.cs"
    Inherits="DentaSoft.HR.pg_Hr_TProcess_Attendance" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>
    <script src="../Scripts/Script_New.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script type="text/javascript" src="https://ajax.microsoft.com/ajax/jQuery/jquery-1.4.2.min.js"></script>
    <style type="text/css">
        #myProgress {
            position: relative;
            width: 100%;
            height: 30px;
            background-color: #ddd;
        }

        #myProgressBar {
            position: absolute;
            height: 100%;
            background-color: #864086;
        }
    </style>



    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            //$(function () {
            //    debugger;
            var StartingWidth = 0;
            //setInterval(SetProgressBar, 1000); ///5 min
            var OneSecond = 1000;
            function SetProgressBar() {
                debugger;
                StartingWidth = StartingWidth + 10;
                if (StartingWidth <= 100)
                    $('#myProgressBar').width(StartingWidth + '%');

            }



            // });
            function StartIt() {
                // setInterval(SetProgressBar, OneSecond); ///5 min
                debugger;
                alert("g");
                if (StartingWidth <= 100) {
                    for (var i = 10; i <= 100; i = i + 10) {
                        $('#myProgressBar').width(i + '%');

                    }
                }
            }
            function StopIt() {
                StartingWidth = 100;
                $('#myProgressBar').width(100 + '%');
                // clearInterval(OneSecond); ///5 min
            }
            function ClearIt() {
                $('#myProgressBar').width(0 + '%');
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessAtteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnltxtboxes" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessAtteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnltxtboxes" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessAtteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnltxtboxes" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProcessAttendance">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnltxtboxes" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessAtteInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnEarning">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendanceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnDeduction">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendanceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProcessAttendanceDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessAttendanceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessAtteInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PROCESS ATTENDANCE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>

        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobEntryRegister" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDepartmentCode" runat="server"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtDepartmentCode_TextChanged"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnDepartmentCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDepartment" runat="server" SkinID="HR_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployee" runat="server"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtEmployee_TextChanged"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmployee" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnEmployee_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployeeDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMonth" runat="server" Text="Month" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo" ID="cmbMonth" runat="server" TabIndex="3"
                                    HighlightTemplatedItems="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSelectMonth" runat="server" AutoPostBack="false" Text='<%# Eval("Name")%>' Visible="false" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Month")%>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblYear" runat="server" Text='<%# Eval("Year")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td colspan="6">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="4" />
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Button"
                                    OnClick="btnClear_Click" CommandName="Clear" TabIndex="5" /></td>
                        </tr>
                    </table>

                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head">

            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Attendance Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="pnltxtboxes" runat="server">
                <table class="PanelTable" border="0">

                    <tr>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                        <td class="TD_New1"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblMonth1" runat="server" Text="Month"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtMonth1" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblYear" runat="server" Text="Year"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtYear" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDaysMonth" runat="server" Text="Month Days"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDaysMonth" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblWorkingDaysMonth" runat="server" Text="Working Days"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtWorkingDaysMonth" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblNoOfSundaysMonth" runat="server" Text="Sundays"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNoOfSundaysMonth" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblNoOfHolidaysMonth" runat="server" Text="Holidays"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNoOfHolidaysMonth" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <div class="Control_Holder">
                <asp:Panel ID="pnlProcessAtteInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>

                            <td>
                                <telerik:RadGrid ID="grdProcessAttendance" runat="server" ClientSettings-Scrolling-SaveScrollPosition="false"
                                    AllowMultiRowEdit="false" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    SkinID="HR_Grid_Without_Height_New" Height="400px" OnPageIndexChanged="grdProcessAttendance_PageIndexChanged"
                                    TabIndex="-1" HeaderStyle-BorderStyle="Solid" OnNeedDataSource="grdProcessAttendance_NeedDataSource"
                                    OnPreRender="grdProcessAttendance_PreRender"
                                    AllowCustomPaging="false"
                                    AllowPaging="true" PageSize="10" AutoGenerateColumns="false"
                                    ShowFooter="true" ExportSettings-ExportOnlyData="true">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Process Attendance" IgnorePaging="true">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" AllowFilteringByColumn="false" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" ShowGroupFooter="true">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                                runat="server" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderText="Select" Visible="false"
                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" DataType="System.Boolean">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelectAll" runat="server"
                                                        Checked='<%# Convert.ToBoolean(Eval("AttendanceProcessed")) %>' />
                                                </ItemTemplate>
                                                <HeaderTemplate>
                                                    <asp:Label Text="Select" runat="server" Style="color: white"></asp:Label>
                                                </HeaderTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" DataType="System.String"
                                                HeaderStyle-Width="80px" />
                                            <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                                HeaderStyle-Width="125px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Gender" UniqueName="Gender" HeaderText="Gender"
                                                HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />
                                            <%--HeaderImageUrl="../Image/Male.png"  HeaderImageUrl="../Image/Handicaped.png"--%>
                                            <telerik:GridBoundColumn DataField="Is Handicaped" UniqueName="Is Handicaped" HeaderText="Handicaped"
                                                HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Year" UniqueName="Year" HeaderText="Year" Visible="false"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Shift" UniqueName="Shift" HeaderText="Shift"
                                                HeaderStyle-Width="90px" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="SalaryOnBasis" UniqueName="SalaryOnBasis" HeaderText="Basis of Salary"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="PresentDays_Month" UniqueName="PresentDays_Month" HeaderText="Present Days"
                                                HeaderStyle-Width="110px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="AbsentDays_Month" UniqueName="AbsentDays_Month" HeaderText="Absent Days"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="Salary_Month" UniqueName="Salary_Month" HeaderText="Monthly Salary" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />
                                            <telerik:GridTemplateColumn UniqueName="Earning" HeaderText="Earning" HeaderStyle-Width="80px"
                                                ItemStyle-HorizontalAlign="Center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnEarning" runat="server" Text='<%# Eval("Earning", "{0:n}")%>'
                                                        OnClick="lnkbtnEarning_Click" ForeColor="Blue"></asp:LinkButton>
                                                    <asp:Label ID="lblEarning" runat="server" Text='<%# Eval("Earning", "{0:n}") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="Deduction" HeaderText="Deduction" HeaderStyle-Width="80px"
                                                ItemStyle-HorizontalAlign="Center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnDeduction" runat="server" Text='<%# Eval("Deduction", "{0:n}")%>'
                                                        OnClick="lnkbtnDeduction_Click" ForeColor="Blue"></asp:LinkButton>
                                                    <asp:Label ID="lblDeduction" runat="server" Text='<%# Eval("Deduction", "{0:n}") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="NetSalary_Month" UniqueName="NetSalary_Month" HeaderText="Net Salary"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />
                                            <telerik:GridBoundColumn DataField="EarlyDays_Month" UniqueName="EarlyDays_Month" HeaderText="Early Days"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="NightShiftDays_Month" UniqueName="NightShiftDays_Month" HeaderText="NightShift Days"
                                                HeaderStyle-Width="120px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="HoursToBeCompleted_Day" UniqueName="HoursToBeCompleted_Day" HeaderText="Hours To Be Completed/Day"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />
                                            <telerik:GridBoundColumn DataField="HoursToBeCompleted_Month" UniqueName="HoursToBeCompleted_Month" HeaderText="Hours To Be Completed/Month"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="HoursCompleted_Month" UniqueName="HoursCompleted_Month" HeaderText="Hours Completed" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="130px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />

                                            <telerik:GridBoundColumn DataField="CarryFarwardHrfromLastMonth" UniqueName="CarryFarwardHrfromLastMonth" HeaderText="Carry Farward Hr from Last Month" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="130px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="OTHours_Month" UniqueName="OTHours_Month" HeaderText="OT Hours" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ShortHours_Month" UniqueName="ShortHours_Month" HeaderText="Short Hours" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="TotalHours_ForSalary" UniqueName="TotalHours_ForSalary" HeaderText="Total Hours For Salary" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="120px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="SandwichPatternSundays_Month" UniqueName="SandwichPatternSundays_Month" HeaderText="Sandwich Pattern Sundays Month"
                                                HeaderStyle-Width="170px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ProportionateAbsentSundays_Month" UniqueName="ProportionateAbsentSundays_Month" HeaderText="Proportionate Absent Sundays Month"
                                                HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ProportionateAbsentHolidays_Month" UniqueName="ProportionateAbsentHolidays_Month" HeaderText="Proportionate Absent Holidays Month"
                                                HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="HoursTobeCarryForwarded_Month" UniqueName="HoursTobeCarryForwarded_Month" HeaderText="Hours To be Carry Forwarded To Next Month" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="170px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="OTDays_Month" UniqueName="OTDays_Month" HeaderText="OT Days"
                                                HeaderStyle-Width="90px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ConsiderAbsentDaysforSalary" UniqueName="ConsiderAbsentDaysforSalary" HeaderText="Consider Absent Days for Salary" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="130px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ConsiderPresentDaysforSalary" UniqueName="ConsiderPresentDaysforSalary" HeaderText="Consider Present Days for Salary" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="130px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="LeaveSalaryAmount_Year" UniqueName="LeaveSalaryAmount_Year" HeaderText="LeaveSalaryAmount_Year" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="140px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Bonus_Year" UniqueName="Bonus_Year" HeaderText="Bonus_Year" Visible="false" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <%--<telerik:GridBoundColumn DataField="Created By" UniqueName="Created By" HeaderText="Created By"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"
                                                Visible="true" HeaderText="Creation Date" ReadOnly="true" DataType="System.DateTime"
                                                HeaderStyle-Width="130px" />--%>
                                            <telerik:GridBoundColumn DataField="AttProcessBy" UniqueName="AttProcessBy" HeaderText="Attendance Process By" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="AttendanceProcessDate" UniqueName="AttendanceProcessDate" HeaderText="Attendance Process Date"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" />
                                            <telerik:GridBoundColumn DataField="SalProcessBy" UniqueName="SalProcessBy" HeaderText="Salary Process By" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="SalaryProcessDate" UniqueName="SalaryProcessDate" HeaderText="Salary Process Date"
                                                HeaderStyle-Width="110px" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" />
                                            <telerik:GridBoundColumn DataField="ProcessNumber" UniqueName="ProcessNumber" HeaderText="Salary Process Number"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                    <GroupingSettings RetainGroupFootersVisibility="true" />
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <telerik:RadToolTip ID="tltpQueryDetails" Position="TopCenter" Animation="Resize" runat="server"
                    IsClientID="true" ManualClose="true" Skin="Web20" Width="400px" Height="400px"
                    ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                    <asp:Label ID="lblPaymentInformationDetail" runat="server" Text="Employee Information" Style="font-weight: bold; color: blue;"></asp:Label>
                    <telerik:RadGrid ID="grdProcessAttendanceDetail" runat="server" AutoGenerateColumns="false" ShowFooter="true" SkinID="HR_Grid_Without_Height_NoAddRow"
                        TabIndex="-1" AllowMultiRowEdit="true">
                        <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="EmployeeInformation">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                    runat="server" />
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridBoundColumn DataField="SalaryHead" UniqueName="SalaryHead" HeaderText="Description"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate" DataFormatString="{0:#####0.00}" FooterText="Total:" Aggregate="Sum"
                                    ReadOnly="true" DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" DataFormatString="{0:#####0.00}"
                                    ReadOnly="true" DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" FooterText="Total:" Aggregate="Sum" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadToolTip>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnSave_Click" TabIndex="16" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head" style="display: none;">

            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%--   <table class="PanelTable" border="0">

            <tr>
                <td class="TD_New1"></td>
                <td class="TD_New1"></td>
                <td class="TD_New1"></td>
                <td class="TD_New1"></td>
                <td class="TD_New1"></td>
                <td class="TD_New1"></td>
                <td class="TD_New1"></td>
                <td class="TD_New1"></td>
            </tr>
            <tr>
                <td></td>

                <td colspan="6">
                    <div id="myProgress">
                        <div id="myProgressBar"></div>
                    </div>
                </td>
                <td></td>
            </tr>
        </table>--%>
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />

    </form>
</body>
</html>
