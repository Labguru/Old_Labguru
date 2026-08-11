<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TEmployee_VerifyAttendance.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TEmployee_VerifyAttendance" Theme="MetaCubeSkin"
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInOutDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInOutDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                          <telerik:AjaxUpdatedControl ControlID="btnRectify" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="btnVerify" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourstobecompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourscompleted" UpdatePanelRenderMode="Inline" />
                           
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
                         <telerik:AjaxUpdatedControl ControlID="btnRectify" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="btnVerify" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourstobecompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourscompleted" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="btnVerify">
                    <UpdatedControls>
                         <telerik:AjaxUpdatedControl ControlID="btnRectify" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                  <telerik:AjaxSetting AjaxControlID="btnRectify">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnVerify" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeAttendance" UpdatePanelRenderMode="Inline" />
                            <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourstobecompleted" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHourscompleted" UpdatePanelRenderMode="Inline" />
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

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE VERIFY ATTENDANCE" SkinID="ScreenInformation"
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
                                    SkinID="HR_DTP" TabIndex="1">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="HR_DTP" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    TabIndex="3" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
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
                                    TabIndex="4">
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
                                <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                                &nbsp;
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" runat="server" OnTextChanged="txtEmployeeCode_TextChanged"
                                    AutoPostBack="true" TabIndex="5" AutoCompleteType="Disabled">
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

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblVerifyStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo" ID="cmbVerifyStatus" runat="server" TabIndex="12">
                                    <Items>
                                        <telerik:RadComboBoxItem runat="server" Text="Not Verified" Value="0" />
                                        <telerik:RadComboBoxItem runat="server" Text="Verified" Value="1" />
                                        <telerik:RadComboBoxItem runat="server" Text="ALL" Value="10" />
                                    </Items>
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lbllocation" runat="server" Text="Location"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo" Width="100px" DropDownWidth="150px" ID="cmblocation" runat="server" TabIndex="-1">
                                </telerik:RadComboBox>
                            </td>

                            <td colspan="2">
                                <asp:CheckBox ID="chkShowInProperInOut" runat="server" Text="Show improper In/Out" TabIndex="10" />
                            </td>
                            
                             
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass="btn_Blue"
                                    OnClick="btnGetDetails_Click" TabIndex="6" />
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
                            <asp:LinkButton ID="btnExport" runat="server" Text="Export to Excel" TabIndex="7"
                                OnClick="btnExport_Click">
                            </asp:LinkButton>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:LinkButton ID="btnExportPDF" runat="server" Text="Export to PDF" TabIndex="8"
                                OnClick="btnExporttoPDF_Click" Visible="false">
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
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"  >
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" Checked='<%# bool.Parse(Eval("Select").ToString()) %>' runat="server" OnCheckedChanged="grdEmployeeAttendance_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" TabIndex="21" OnCheckedChanged="grdEmployeeAttendance_ToggleSelectedState"
                                                    AutoPostBack="True" Visible="false" />                                                                                               
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridDateTimeColumn DataField="Date" UniqueName="Date" HeaderText="Date"
                                            DataFormatString="{0:dd-MM-yyyy}" Visible="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                            ReadOnly="true">
                                        </telerik:GridDateTimeColumn>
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
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Location" UniqueName="Location" HeaderText="Location"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeIn" UniqueName="TimeIn" HeaderText="Time In"
                                            HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" PickerType="TimePicker" DataFormatString="{0:dd-MM-yyyy hh:mm:ss }">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeOut" UniqueName="TimeOut" HeaderText="Time Out"
                                            HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataFormatString="{0:dd-MM-yyyy hh:mm:ss }" DataType="System.DateTime" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridCheckBoxColumn DataField="Absent" HeaderText="Absent" UniqueName="Absent"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" />


                                        <telerik:GridBoundColumn DataField="ShiftCode" UniqueName="ShiftCode" HeaderText="Shift"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="Duty_Time" UniqueName="Duty_Time" HeaderText="Duty Time"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker" Visible="false">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="Duty_Hrs" UniqueName="Duty_Hrs" HeaderText="Duty Hrs"
                                            ReadOnly="true" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridDateTimeColumn DataField="TotalTime" UniqueName="TotalTime"
                                            HeaderText="Total Hrs" ReadOnly="true" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                                            PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridTemplateColumn DataField="IdleTime" UniqueName="IdleTime" HeaderText="Logs"
                                            HeaderStyle-Width="50px" ReadOnly="true"
                                            DataType="System.DateTime" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnIdleTime" runat="server" Text="..."
                                                    ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnIdleTime_Click"></asp:LinkButton>
                                                 <asp:HiddenField ID="hdfAttendanceDate" runat="server" Value='<%# Eval("Date")%>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridDateTimeColumn DataField="ExtraHrs" UniqueName="ExtraHrs" HeaderText="Extra Hrs"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker" Visible="false">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridDateTimeColumn DataField="ActualWorkingTime" UniqueName="ActualWorkingTime"
                                            HeaderText="Actual Time" ReadOnly="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}"
                                            PickerType="TimePicker" Visible="false">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="OT_Hrs" UniqueName="OT_Hrs" HeaderText="OT Hrs"
                                            ReadOnly="true" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="ActualWorkingLessHrs" UniqueName="ActualWorkingLessHrs" HeaderText="Less Hrs"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker" Visible="false">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridBoundColumn DataField="OTStatus" UniqueName="OTStatus" HeaderText="OT Status"
                                            ReadOnly="true" HeaderStyle-Width="65px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />

                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" Visible="false" />

                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="180px" HeaderStyle-Font-Italic="true" Visible="false" />

                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />

                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />

                                        <telerik:GridNumericColumn DataField="VerifyByID" UniqueName="VerifyByID" HeaderText="VerifyByID"
                                            DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                            ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="VerifyBy" UniqueName="VerifyBy" HeaderText="Verify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="VerificationDate" UniqueName="VerificationDate" HeaderText="Verification Date"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridCheckBoxColumn DataField="IsHoliday" HeaderText="IsHoliday" UniqueName="IsHoliday"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" />

                                        <telerik:GridDateTimeColumn DataField="Date" UniqueName="Date1" HeaderText="Date1"
                                            DataFormatString="{0:dd-MM-yyyy}" Visible="false" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                            ReadOnly="true">
                                        </telerik:GridDateTimeColumn>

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
            IsClientID="true" ManualClose="true" Skin="Web20" Width="800px" Height="300px"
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
                            OnItemCreated="grdInOutDetails_ItemCreated"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings FileName="AutoLog">
                                <Excel Format="Html" FileExtension=".xls"/>
                            </ExportSettings>
                            <MasterTableView TableLayout="Auto" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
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
                <td align="left" style="width: 600px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:Label ID="lblRecordCount" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblHourstobecompleted" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblHourscompleted" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" Visible="false"
                            TabIndex="7" />
                        <asp:Button ID="btnVerify" TabIndex="8" runat="server" Text="Verify" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnVerify_Click" />
                         <asp:Button ID="btnRectify" TabIndex="8" runat="server" Text="Rectify" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnRectify_Click" />
                        <asp:Button ID="btnPrint" TabIndex="9" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" CommandName="Print" OnClick="btnPrint_Click" Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="10" />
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
