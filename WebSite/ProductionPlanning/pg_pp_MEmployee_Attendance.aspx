<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MEmployee_Attendance.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MEmployee_Attendance" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>
    <script src="../Scripts/Script_New.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>


    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnExport") != -1) ||
                    (eventArgs.EventTarget.indexOf("btnExportPDF") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function CheckAll() {
                $(document).ready(function () {
                    $('#cmbShowMultipalemployees_i0_chkShowMultipalemployees').click(function (event) {  //on click 
                        if (this.checked) { // check select status
                            $('#cmbShowMultipalemployees_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbShowMultipalemployees_DropDown input').removeAttr("checked");
                        }
                    });



                });
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMEmployeeAttendance" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltTimeOutDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltTimeOutDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdEmployeeAttendance">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltTimeOutDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltAdjustmentDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltAdjustmentDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltAdjustmentDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="grdAdjustmentDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAdjustmentDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdInOutDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInOutDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourstobecompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourscompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblAdjustment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblActualTotalHoursCompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblOTHrsNotVerified" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCFOTHrs" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCFOTHrsNotVerified" UpdatePanelRenderMode="Inline" />                      
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourstobecompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourscompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblAdjustment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblActualTotalHoursCompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblOTHrsNotVerified" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCFOTHrs" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCFOTHrsNotVerified" UpdatePanelRenderMode="Inline" />                      
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcess" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbProcess" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbProcess" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>

                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpFromDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="dtpFromDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpToDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnTotalUnits">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExportPDF">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkShowMultipalemployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbShowMultipalemployees" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbMonth">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="dtpFromDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpToDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td>&nbsp;
                                <asp:Label ID="lblMonth" runat="server" Text="Month" Style="color: White; font-family: Tahoma;"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox SkinID="HR_Combo" ID="cmbMonth" runat="server" TabIndex="1"
                        HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbMonth_SelectedIndexChanged">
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

                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE ATTENDANCE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlheader" runat="server">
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
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server"
                                    SkinID="HR_DTP" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="HR_DTP" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    TabIndex="4" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="HR_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDepartmentCode" runat="server" Text="Department"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDepartmentCode" runat="server"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtDepartmentCode_TextChanged"
                                    TabIndex="5">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnDepartmentCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtDepartment" runat="server"
                                    Width="265px" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblProcess" runat="server" Text="Process"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo" ID="cmbProcess" runat="server" TabIndex="6">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lbllocation" runat="server" Text="Location"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo" Width="100px" DropDownWidth="150px" ID="cmblocation" runat="server" TabIndex="7">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblEmployee" runat="server" Text="Single Employee"></asp:Label>
                                &nbsp;
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" runat="server" OnTextChanged="txtEmployeeCode_TextChanged"
                                    AutoPostBack="true" TabIndex="8" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmployee" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnEmployee_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="HR_Text_ReadOnly"
                                    Width="263px" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkShowMultipalemployee" runat="server" Text="Show  Attendance For Multiple Employees ?" TabIndex="9" AutoPostBack="true"
                                    OnCheckedChanged="chkShowMultipalemployee_CheckedChanged" />
                            </td>

                            <td>
                                <telerik:RadComboBox ID="cmbShowMultipalemployees" SkinID="HR_Combo_Without_Width" Width="265px" runat="server" DropDownWidth="350px" Height="190px" TabIndex="10" HighlightTemplatedItems="true" MarkFirstMatch="true" Enabled="false">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkShowMultipalemployees" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblShowMultipalemployeesID" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <%--  <td colspan="2"></td>--%>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo_Max" ID="cmbType" runat="server" TabIndex="11" DropDownWidth="250px">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="* All" Selected="true" />
                                        <telerik:RadComboBoxItem Value="1" Text="* Show Absent Only" />
                                        <telerik:RadComboBoxItem Value="2" Text="* Show Missing Swipe Only" />
                                        <telerik:RadComboBoxItem Value="3" Text="* Show Improper In/Out Only" />
                                        <telerik:RadComboBoxItem Value="4" Text="* Show Multiple Punches Only" />
                                        <telerik:RadComboBoxItem Value="5" Text="* Show Extra Work (O/T) Only" />
                                        <telerik:RadComboBoxItem Value="6" Text="* Show Incomplete Working Hourse Only" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                               <td colspan="2">
                                <asp:CheckBox ID="chkShowTimeInTimeOut" runat="server" Text="Show TimeIn & TimeOut" TabIndex="12" AutoPostBack="true"
                                    />
                            </td>
                               <td colspan="2">
                                <asp:CheckBox ID="chkShowMoretahnDutyHr" runat="server" Text="Show More Than Duty Hrs" TabIndex="13" AutoPostBack="true"
                                     />
                            </td>
 
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass="btn_Blue"
                                    OnClick="btnGetDetails_Click" TabIndex="14" />

                            </td>
                            <td>
                                <asp:Button ID="btnPrint" TabIndex="15" runat="server" Text="Print (Time Track)" CssClass="btn_Blue"
                                    CommandName="Print" OnClick="btnPrint_Click" />
                            </td>
                        </tr>
                        <tr style="display: none;">
                            <td colspan="2" style="">
                                <asp:CheckBox ID="chkShowAbsentMissingSwipeOnly" runat="server" Text="Show Absent/Missing Swipe Only" TabIndex="9" />
                            </td>

                            <td colspan="2">
                                <asp:CheckBox ID="chkShowInProperInOut" runat="server" Text="Show improper In/Out" TabIndex="10" />
                            </td>

                            <td colspan="2">
                                <asp:CheckBox ID="chkMorePunches" runat="server" Text="Show Multiple Punches" TabIndex="11" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:LinkButton ID="btnExport" runat="server" Text="Export to Excel" TabIndex="15"
                                OnClick="btnExport_Click">
                            </asp:LinkButton>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:LinkButton ID="btnExportPDF" runat="server" Text="Export to PDF" TabIndex="16"
                                OnClick="btnExporttoPDF_Click">
                            </asp:LinkButton>

                        </td>

                    </tr>
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdEmployeeAttendance" runat="server" SkinID="HR_Grid_Without_Height_WithPagging"
                                OnPreRender="grdEmployeeAttendance_PreRender" OnNeedDataSource="grdEmployeeAttendance_NeedDataSource"
                                OnItemCreated="grdEmployeeAttendance_ItemCreated" OnItemDataBound="grdEmployeeAttendance_ItemDataBound"
                                OnItemCommand="grdEmployeeAttendance_ItemCommand" Height="400px" EnableAJAX="false"
                                AllowCustomPaging="true" OnPageIndexChanged="grdEmployeeAttendance_PageIndexChanged"
                                AllowPaging="true" PageSize="50" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">

                                <MasterTableView TableLayout="Fixed" HeaderStyle-HorizontalAlign="Center" CommandItemDisplay="None">

                                    <Columns>

                                        <telerik:GridDateTimeColumn DataField="Date1" UniqueName="Date1" HeaderText="Date"
                                            DataFormatString="{0:dd-MM-yyyy}" Visible="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" ReadOnly="true">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridBoundColumn DataField="Date" UniqueName="Date" DataFormatString="{0:dd-MM-yyyy}"
                                            ReadOnly="true" DataType="System.String" Visible="false" HeaderStyle-Width="150px" HeaderText="Date"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Days" UniqueName="Days" HeaderText="Day"
                                            DataFormatString="{0:dd-MM-yyyy}" Visible="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle"
                                            ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" HeaderText="EmployeeID"
                                            DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                            ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode" HeaderText="EmployeeCode"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" DataType="System.String">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                            HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridDateTimeColumn DataField="TimeIn" UniqueName="TimeIn" HeaderText="Time In"
                                            HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" PickerType="DateTimePicker" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeOut" UniqueName="TimeOut" HeaderText="Time Out"
                                            HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" PickerType="DateTimePicker" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridCheckBoxColumn DataField="Absent" HeaderText="Absent" UniqueName="Absent"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" />


                                        <telerik:GridDateTimeColumn DataField="FirstJobIn" UniqueName="FirstJobIn" HeaderText="First Job In" DataFormatString="{0:dd-MM-yyyy hh:mm:ss }"
                                            ReadOnly="true" HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="LastJobOut" UniqueName="LastJobOut" HeaderText="Last Job Out" DataFormatString="{0:dd-MM-yyyy hh:mm:ss }"
                                            ReadOnly="true" HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridBoundColumn DataField="ShiftCode" UniqueName="ShiftCode" HeaderText="Shift"
                                            HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="Duty_Time" UniqueName="Duty_Time" HeaderText="Duty In Time"
                                            ReadOnly="true" HeaderStyle-Width="85px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="Duty_Hrs" UniqueName="Duty_Hrs" HeaderText="Duty Hrs"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridDateTimeColumn DataField="TotalTime" UniqueName="TotalTime"
                                            HeaderText="Total Hrs" ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}"
                                            PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridTemplateColumn DataField="IdleTime" UniqueName="IdleTime" HeaderText="Idle Time"
                                            HeaderStyle-Width="80px" ReadOnly="true" Visible="true"
                                            DataType="System.DateTime" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnIdleTime" runat="server" Text='<%# Eval("IdleTime","{0:HH:mm:ss}") %>'
                                                    ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnIdleTime_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridDateTimeColumn DataField="ExtraHrs" UniqueName="ExtraHrs" HeaderText="Extra Hrs"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                           <telerik:GridTemplateColumn   UniqueName="Adjustment" HeaderText="Adjustment Hr/Day"
                                            HeaderStyle-Width="80px" ReadOnly="true" Visible="true"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnAdjustment" runat="server" Text='<%# Eval("Adjustment")%>'
                                                    ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnAdjustment_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                       

                                        <telerik:GridDateTimeColumn DataField="ActualWorkingTime" UniqueName="ActualWorkingTime"
                                            HeaderText="Actual Time" ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}"
                                            PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridTemplateColumn UniqueName="TotalUnits" HeaderText="Total Units" HeaderStyle-Width="70px"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnTotalUnits" runat="server" Text='<%# Eval("TotalUnits")%>'
                                                    OnClick="lnkbtnTotalUnits_Click" ForeColor="Blue" ToolTip="Click To view Lab Technician Report"></asp:LinkButton>
                                                <asp:HiddenField ID="hdfAttendanceDate" runat="server" Value='<%# Eval("Date1")%>' />
                                                <asp:HiddenField ID="hdfEmployeeID" runat="server" Value='<%# Eval("EmployeeID")%>' />
                                                <asp:HiddenField ID="hdfEmployee" runat="server" Value='<%# Eval("Employee")%>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridCheckBoxColumn DataField="IsLateMark" HeaderText="Is Late" UniqueName="IsLateMark" Visible="false"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" />

                                        <telerik:GridDateTimeColumn DataField="Late_hrs" UniqueName="Late_hrs" HeaderText="Late Hrs" Visible="false"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridDateTimeColumn DataField="Early_hrs" UniqueName="Early_hrs" HeaderText="Early Hrs" Visible="false"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridDateTimeColumn DataField="OT_Hrs" UniqueName="OT_Hrs" HeaderText="OT Hrs"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="OT_HrsNotVerified" UniqueName="OT_HrsNotVerified" HeaderText="OT Hrs Not Verified"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        
                                         <telerik:GridDateTimeColumn DataField="CFOT_Hrs" UniqueName="CFOT_Hrs" HeaderText="C/F OT Hrs"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="CFOT_HrsNotVerified" UniqueName="CFOT_HrsNotVerified" HeaderText="C/F OT Hrs Not Verified"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>


                                        <telerik:GridBoundColumn DataField="OTStatus" UniqueName="OTStatus" HeaderText="OT Status"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="ActualWorkingLessHrs" UniqueName="ActualWorkingLessHrs" HeaderText="Less Hrs"
                                            ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridBoundColumn DataField="Applicable_For" UniqueName="Applicable_For" HeaderText="Extra Work Applicable"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="85px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" HeaderText="Modification Date" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridCheckBoxColumn DataField="IsHoliday" HeaderText="IsHoliday" UniqueName="IsHoliday"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridBoundColumn DataField="AbsentAdjustmentType" UniqueName="AbsentAdjustmentType" HeaderText="Absent Adj Type"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="85px" HeaderStyle-Font-Italic="true" />
                                        
                                        <telerik:GridBoundColumn DataField="CompOffAdjustment" UniqueName="CompOffAdjustment" HeaderText="Comp Off Adjustment"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="85px" HeaderStyle-Font-Italic="true" />

                                          <telerik:GridCheckBoxColumn DataField="IsLeaveApproved" HeaderText="Is Leave Approved" UniqueName="IsLeaveApproved"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                                            <telerik:GridBoundColumn DataField="LeaveApplicationNo" UniqueName="LeaveApplicationNo" HeaderText="Leave Application No"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />

                                         <telerik:GridCheckBoxColumn DataField="IsPaidLeave" HeaderText="Is Paid Leave" UniqueName="IsPaidLeave"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" />

                                      
                                        

                                    </Columns>
                                </MasterTableView>
                                <ClientSettings AllowKeyboardNavigation="true">
                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                        UseStaticHeaders="true" />
                                    <KeyboardNavigationSettings FocusKey="G" />
                                </ClientSettings>
                                <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>

        <%--=========================================================================================================--%>

        <telerik:RadToolTip ID="tltTimeOutDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="750px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblDetails" runat="server" SkinID="lblMessage" Text="Employee IN-Out Details  : "></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdInOutDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="btnExport" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>

            <telerik:RadToolTip ID="tltAdjustmentDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="750px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblDetails1" runat="server" SkinID="lblMessage" Text="Employee Adjustment Details  : "></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdAdjustmentDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="btnExport" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <%--==========================================================================================================--%>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 1150px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:Label ID="lblRecordCount" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblHourstobecompleted" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblHourscompleted" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblAdjustment" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblActualTotalHoursCompleted" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblOTHrsNotVerified" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                         &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblCFOTHrs" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                         &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblCFOTHrsNotVerified" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>                  
                    </asp:Panel>
                </td>

                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" Visible="false"
                            TabIndex="16" />
                        <asp:Button ID="btnPrint1" TabIndex="17" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" CommandName="Print" OnClick="btnPrint_Click" Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="18" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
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
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="Move, Close"
            DestroyOnClose="true" Modal="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>

    </form>
</body>
</html>
