<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_HR_TOTForm_Bulk.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_HR_TOTForm_Bulk" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>
<%--ccc--%>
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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                    (eventArgs.EventTarget.indexOf("btnExportPDF") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Confirmation() {
                debugger;
                return confirm("Are you sure to proceed?");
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
                <telerik:AjaxSetting AjaxControlID="grdOTFormBulk">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdOTFormBulk" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdOTFormBulk" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdOTFormBulk" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMonth" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdOTFormBulk" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdOTFormBulk" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbMonth">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdOTFormBulk" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdOTFormBulk" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnApproveByRM">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtApproveByRM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnApproveByRM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtApproveByRMDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfApproveByRMID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtApproveByRM">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtApproveByRM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtApproveByRMDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfApproveByRMID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnApproveByHR">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtApproveByHR" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnApproveByHR" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtApproveByHRDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfApproveByHRID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtApproveByHR">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtApproveByHR" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtApproveByHRDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfApproveByHRID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="BULK OT FORM" SkinID="ScreenInformation"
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
                                <asp:Label ID="lblDateRange" runat="server" Text="Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="HR_DTP" ID="dtpStartingDate" runat="server" TabIndex="1">
                                </telerik:RadDatePicker>
                            </td>

                            <td>
                                <asp:Label ID="lblOTType" runat="server" Text="O/T Type" SkinID="RequiredField" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo" ID="cmbOTType" runat="server" TabIndex="2" Enabled="false" OnSelectedIndexChanged="cmbOTType_SelectedIndexChanged" AutoPostBack="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                        <telerik:RadComboBoxItem Value="3" Text="Day OT" Selected="true" />
                                        <%--<telerik:RadComboBoxItem Value="6" Text="Second Shift" />
                                        <telerik:RadComboBoxItem Value="1" Text="D/N" />
                                        <telerik:RadComboBoxItem Value="2" Text="D/N/D" />
                                        <telerik:RadComboBoxItem Value="7" Text="Night OT" />
                                        <telerik:RadComboBoxItem Value="4" Text="N/D" />--%>
                                        <%-- <telerik:RadComboBoxItem Value="5" Text="N/D/N" />--%>
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblLocation" runat="server" Text="Location"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo" ID="cmblocation" runat="server" TabIndex="3">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Organization Unit"></asp:Label>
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
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass="Button"
                                    OnClick="btnGetDetails_Click" TabIndex="5" />
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:CheckBox runat="server" Text="Is Approve RM" ID="chkIsApproveByRM" AutoPostBack="true" OnCheckedChanged="chkIsApproveByRM_CheckedChanged" TabIndex="5" />
                            </td>
                            <td></td>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Approve By"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtApproveByRM" runat="server" TabIndex="6" Enabled="false"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtApproveByRM_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnApproveByRM" runat="server" ImageUrl="../Image/Component_Search.png" Enabled="false"
                                    OnClick="imgbtnApproveByRM_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtApproveByRMDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfApproveByRMID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:CheckBox runat="server" Text="Is Approve HR" ID="chkIsApproveByHR" AutoPostBack="true" OnCheckedChanged="chkIsApproveByHR_CheckedChanged" TabIndex="7" />
                            </td>
                            <td></td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Approve By"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtApproveByHR" runat="server" TabIndex="7"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtApproveByHR_TextChanged" Enabled="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnApproveByHR" runat="server" ImageUrl="../Image/Component_Search.png" Enabled="false"
                                    OnClick="imgbtnApproveByHR_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtApproveByHRDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfApproveByHRID" runat="server" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Search Criteria"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlsearchcriteria" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="Label1" runat="server" Text="Duration"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbDuration" TabIndex="8" runat="server" SkinID="HR_Combo" OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="1" Text="Daily" />
                                        <telerik:RadComboBoxItem Value="2" Text="Month" />
                                    </Items>
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lblMonth" runat="server" Text="Month"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="HR_Combo" ID="cmbMonth" runat="server" TabIndex="9"
                                    HighlightTemplatedItems="true" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="cmbMonth_SelectedIndexChanged">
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
                            <td>
                                <asp:Label ID="lblEmployeeCode" runat="server" Text="Employee Code:"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" runat="server" OnTextChanged="txtEmployeeCode_TextChanged"
                                    AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="10">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmployeeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    Style="display: none;" TabIndex="-1" />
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
                            <telerik:RadGrid ID="grdOTFormBulk" runat="server" SkinID="HR_Grid_Without_Height_WithPagging"
                                OnPreRender="grdOTFormBulk_PreRender" OnNeedDataSource="grdOTFormBulk_NeedDataSource"
                                OnItemCreated="grdOTFormBulk_ItemCreated" OnItemDataBound="grdOTFormBulk_ItemDataBound"
                                OnItemCommand="grdOTFormBulk_ItemCommand" Height="400px" EnableAJAX="false"
                                AllowCustomPaging="true" OnPageIndexChanged="grdOTFormBulk_PageIndexChanged"
                                AllowPaging="true" PageSize="12" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">
                                <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Pending OT">
                                    <Excel FileExtension="xls" />
                                </ExportSettings>
                                <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle"
                                    CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found." GridLines="Both"
                                    GroupLoadMode="Client" ShowGroupFooter="true">

                                    <CommandItemTemplate>

                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" runat="server"
                                            Text="Export to Excel" CssClass="Button" Style="color: #864086" />
                                    </CommandItemTemplate>

                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" Checked='<%# bool.Parse(Eval("Select").ToString()) %>' runat="server" OnCheckedChanged="grdOTFormBulk_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" TabIndex="11" OnCheckedChanged="grdOTFormBulk_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn DataField="TransactionNo" UniqueName="TransactionNo" HeaderText="OT No."
                                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="Date" UniqueName="Date" HeaderText="Date"
                                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" PickerType="TimePicker" DataFormatString="{0:dd-MM-yyyy}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" HeaderText="EmployeeID"
                                            DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                            ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode" HeaderText="Emp.Code"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="DepartmentID" UniqueName="DepartmentID" HeaderText="DepartmentID"
                                            DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                            ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="DepartmentCode" UniqueName="DepartmentCode" HeaderText="Dept.Code"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="TotalUnitsNormalTime" UniqueName="TotalUnitsNormalTime" HeaderText="Total Unit (Normal Time)"
                                            HeaderStyle-Width="138px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.Int32">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="TotalUnitsOverTime" UniqueName="TotalUnitsOverTime" HeaderText="Total Unit (Over Time)"
                                            HeaderStyle-Width="138px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.Int32">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeIn" UniqueName="TimeIn" HeaderText="Time In"
                                            HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" PickerType="TimePicker" DataFormatString="{0:dd-MM-yyyy hh:mm:ss }">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeOut" UniqueName="TimeOut" HeaderText="Time Out"
                                            HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataFormatString="{0:dd-MM-yyyy hh:mm:ss }" DataType="System.DateTime" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <%--<telerik:GridDateTimeColumn DataField="ExtraHrs" UniqueName="ExtraHrs" HeaderText="Extra Hrs"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker" Visible="false">
                                        </telerik:GridDateTimeColumn>--%>
                                        <telerik:GridBoundColumn DataField="TotalTime" UniqueName="TotalTime"
                                            HeaderText="Total Hrs" ReadOnly="true" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" DataFormatString="{0:HH:mm}">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="OTHrs" UniqueName="OTHrs" HeaderText="OT Hrs"
                                            ReadOnly="true" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridCheckBoxColumn DataField="IsNightShift" HeaderText="IsNightShift" UniqueName="IsNightShift"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" Visible="false" />

                                        <telerik:GridDateTimeColumn DataField="ExtraHrs" UniqueName="ExtraHrs" HeaderText="Extra Hrs"
                                            ReadOnly="true" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridBoundColumn DataField="Applicable_For" UniqueName="Applicable_For" HeaderText="Applicable_For"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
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


        <%--==========================================================================================================--%>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 600px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            OnClientClick="if ( ! Confirmation()) return false;"
                            TabIndex="12" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="13" />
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
                                SkinID="MetaCube_vSummary" />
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
