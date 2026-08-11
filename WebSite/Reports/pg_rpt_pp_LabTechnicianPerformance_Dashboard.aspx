<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_LabTechnicianPerformance_Dashboard.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_LabTechnicianPerformance_Dashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            var time = 0; //-- Timer of 120 seconds i.e. 2 minutes
            var Min = 0;
            var temp = 0;
            var Sec = 0;
            window.onload = function () {
                setInterval(function () {
                    Min = document.getElementById("<%=lblMin.ClientID %>").innerHTML;
                    Sec = document.getElementById("<%=lblSec.ClientID %>").innerHTML;
                    temp = Min;
                    var timer = document.getElementById("<%=lblSec.ClientID %>");
                    time = document.getElementById("<%=lblSec.ClientID %>").innerHTML;
                    time--;
                    timer.innerHTML = time;
                    if (time == 0 && temp == 0) {
                        document.getElementById("<%=lblMin.ClientID %>").innerHTML = 4;
                        document.getElementById("<%=lblSec.ClientID %>").innerHTML = 59;
                        document.getElementById("<%=btnRefresh.ClientID %>").click();
                        return;
                    }
                    if (time == 0) {
                        temp = parseInt(Min) - 1;
                        document.getElementById("<%=lblMin.ClientID %>").innerHTML = temp;
                        document.getElementById("<%=lblSec.ClientID %>").innerHTML = 59;
                    }


                }, 1000)
            };


            function Open_LinkReport_IP(varDepartment, varProcess, varDay, varEmployee, varLocation) {
                var oWnd = radopen("../Reports/pg_rpt_pp_LabTechnicianPerformance_Dashboard_Dets.aspx?Department=" + varDepartment + "&Day=" + varDay + "&Process=" + varProcess + "&Employee=" + varEmployee + "&Location=" + varLocation, "RadWindow1");
                oWnd.Center();
            }


            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            } </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmLabTechnicianPerformence_Dashboard" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="true" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDepartment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTimer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAddToCookies">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdLabTechnician">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpUnitsDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpUnitsDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTimer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTimer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
               <td class="Screen_Information" style="width:900px;">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="LAB TECHNICIAN PERFORMANCE DASHBOARD"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                    <td align="right" >
                        <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label1"
                            runat="server" Text="Screen will Refresh in :- " Font-Bold="true" Style="font-size: medium; color: White;"></asp:Label>&nbsp;
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="lblMin"
                        runat="server" Text="4" Font-Bold="true" Style="font-size: medium; color: White;"></asp:Label>
                        <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label3"
                            runat="server" Text=":" Font-Bold="true" Style="font-size: medium; color: White;"></asp:Label>
                        <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="lblSec"
                            runat="server" Text="59" Font-Bold="true" Style="font-size: medium; color: White;"></asp:Label>
                        <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label2"
                            runat="server" Text="Sec." Font-Bold="true" Style="font-size: medium; color: White;"></asp:Label>
                    </td>
            </tr>
        </table>
        <asp:Panel ID="pnllabtechperformence" runat="server">
            <table class="PanelTable" border="0" id="trFirstRow" runat="server">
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
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDepartment" runat="server" TabIndex="1"
                            AutoPostBack="true" OnSelectedIndexChanged="cmbDepartment_SelectedIndexChanged">
                        </telerik:RadComboBox>
                        <asp:Label ID="lblDept" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:Button ID="btnAddToCookies" runat="server" Text="Fix It"  CssClass="btn_TurGreen" TabIndex="2" OnClick="btnAddToCookies_Click" />
                    </td>
                    <td>
                        <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtEmployeeCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            AutoPostBack="true" TabIndex="3" OnTextChanged="txtEmployeeCode_TextChanged">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnEmployee" OnClick="imgbtnEmployee_Click" runat="server"
                            ImageUrl="~/Image/Component_Search.png" TabIndex="-1" />
                        <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lblLocation" runat="server" Text="Location"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbLocation" runat="server" TabIndex="1"
                            AutoPostBack="true" OnSelectedIndexChanged="cmbLocation_SelectedIndexChanged">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlDetail" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdLabTechnician" runat="server" Visible="true" AllowMultiRowEdit="false"
                            Skin="Simple" AutoGenerateColumns="false" GridLines="Both" OnNeedDataSource="grdLabTechnician_NeedDataSource"
                            OnItemDataBound="grdLabTechnician_ItemDataBound" TabIndex="-1" ItemStyle-BorderStyle="Solid"
                            HeaderStyle-BorderStyle="Solid" ShowFooter="true" Height="530px">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server" Visible="true"
                                        Text="Export to Excel"  />
                                    <asp:Button ID="gridBtnWord" CommandName="ExportToWord" CssClass="Button" Text="Export to Word" Visible="false"
                                        runat="server" />
                                    <asp:Button ID="gridBtnPdf" CssClass="Button" Text="Export to PDF" runat="server" Visible="false"
                                        OnClick="btnPdf_Click" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="EmployeeCode" HeaderStyle-Width="30px" DataType="System.String"
                                        HeaderText="EmployeeCode">
                                        <HeaderTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">
                                                        <asp:Label ID="lblHeaderIDEC" runat="server" Text="Code"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">&nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblCodeEC" runat="server" Text=' <%# Eval("Employee_Code") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Employee" HeaderStyle-Width="30px" DataType="System.String"
                                        HeaderText="Employee">
                                        <HeaderTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">
                                                        <asp:Label ID="lblHeaderID" runat="server" Text="Employee"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">&nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblCode" runat="server" Text=' <%# Eval("Employee_1") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="DateOfJoining" HeaderStyle-Width="30px" DataType="System.DateTime"
                                        HeaderText="Joining Date" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">
                                                        <asp:Label ID="lblHeaderJoiningDate" runat="server" Text="Joining Date"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">&nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblJoiningDate" runat="server" Text=' <%# Eval("DateOfJoining","{0:d}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn UniqueName="ApplicationRefNo" HeaderStyle-Width="30px" DataType="System.String"
                                        HeaderText="Ref. No.">
                                        <HeaderTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">
                                                        <asp:Label ID="lblHeaderApplnRefNo" runat="server" Text="Ref. No."></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; font-weight: bold;">&nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="0">
                                                <tr>
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblApplnRefNo" runat="server" Text=' <%# Eval("ApplicationRefNo") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="100px" DataType="System.String" UniqueName="ATT" Visible="false">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblAttP1" runat="server" Text="Emplyee Attendance"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCMon_1" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCTue_1" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCWed_1" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCThu_1" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCFir_1" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCSat_1" runat="server" Text="Sat" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 5px; text-align: center;">
                                                        <asp:Label ID="lblAttCSun_1" runat="server" Text="Sun" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttMon_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Six") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttTue_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Five") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttWed_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Four") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttThu_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Three") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttFri_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Two") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttSat_1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("Two") %>' ToolTip="Total Working Hrs."
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 1px; text-align: center;">
                                                        <asp:LinkButton ID="lblAttSun_1" runat="server" ForeColor="Red" Font-Bold="true"
                                                            OnClick="lnkbtnAtt_Click" Text=' <%# Eval("One") %>' ToolTip=' <%# Eval("JobINOUTTime") %>'
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataType="System.String" UniqueName="P1">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblP1" runat="server" Text="NA"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCMon_1" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCTue_1" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCWed_1" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCThu_1" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCFir_1" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSat_1" runat="server" Text="Sat" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSun_1" runat="server" Text="Sun" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblMon_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblTue_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblWed_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblThu_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblFri_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSat_1" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSun_1" runat="server" ForeColor="Red" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTMon_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTTue_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTWed_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTThu_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTFir_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSat_1" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSun_1" runat="server" Text="" Style="color: Red; font-size: 10PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataType="System.String" UniqueName="P2">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblP2" runat="server" Text="NA"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCMon_2" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCTue_2" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCWed_2" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCThu_2" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCFir_2" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSat_2" runat="server" Text="Sat" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSun_2" runat="server" Text="Sun" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblMon_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblTue_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblWed_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblThu_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblFri_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSat_2" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSun_2" runat="server" ForeColor="Red" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTMon_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTTue_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTWed_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTThu_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTFir_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSat_2" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSun_2" runat="server" Text="" Style="color: Red; font-size: 10PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataType="System.String" UniqueName="P3">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblP3" runat="server" Text="NA"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCMon_3" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCTue_3" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCWed_3" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCThu_3" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCFir_3" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSat_3" runat="server" Text="Sat" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSun_3" runat="server" Text="Sun" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblMon_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblTue_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblWed_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblThu_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblFri_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSat_3" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSun_3" runat="server" ForeColor="Red" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTMon_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTTue_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTWed_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTThu_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTFir_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSat_3" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSun_3" runat="server" Text="" Style="color: Red; font-size: 10PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderStyle-Width="60px" DataType="System.String" UniqueName="P4">
                                        <HeaderTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="7">
                                                        <asp:Label ID="lblP4" runat="server" Text="NA"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCMon_4" runat="server" Text="Mon" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCTue_4" runat="server" Text="Tue" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCWed_4" runat="server" Text="Wed" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCThu_4" runat="server" Text="Thu" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCFir_4" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSat_4" runat="server" Text="Fri" Style="color: HighlightText; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblCSun_4" runat="server" Text="Sat" Style="color: Red; font-size: 13PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblMon_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblTue_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblWed_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblThu_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblFri_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSat_4" runat="server" ForeColor="Blue" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:LinkButton ID="lblSun_4" runat="server" ForeColor="Red" Font-Bold="true" OnClick="lblAll_Click"
                                                            Style="font-size: 10PX;"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTMon_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTTue_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTWed_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTThu_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTFir_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSat_4" runat="server" Text="" Style="font-size: 10PX;"></asp:Label>
                                                    </td>
                                                    <td style="width: 3px; text-align: center;">
                                                        <asp:Label ID="lblTSun_4" runat="server" Text="" Font-Bold="true" Style="color: Red; font-size: 10PX;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings />
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <telerik:RadToolTip ID="tltpUnitsDetails" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="420px" Height="100px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <telerik:RadGrid ID="grdUnitsDetail" runat="server" AutoGenerateColumns="false" TabIndex="-1"
                AllowMultiRowEdit="true" GridLines="Both">
                <MasterTableView ShowHeader="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                            HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="Day" UniqueName="Day" HeaderText="Day" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true"
                            HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                            HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="NJ" UniqueName="NJ" HeaderText="NJ" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true"
                            HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="NJLess" UniqueName="NJLess" HeaderText="NJ Less"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true"
                            HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="OJ" UniqueName="OJ" HeaderText="OJ" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true"
                            HeaderStyle-Font-Bold="true" />
                        <telerik:GridBoundColumn DataField="Total" UniqueName="Total" HeaderText="Total"
                            HeaderStyle-Font-Bold="true" ReadOnly="true" DataType="System.String" HeaderStyle-Width="60px"
                            HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnRefresh" OnClick="btnRefresh_Click" Style="display: none;" />
    </form>
</body>
</html>
