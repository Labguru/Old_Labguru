<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_LabguruRequirements.aspx.cs"
    Inherits="DentaSoft.LabGuruRequirements.pg_pp_LabguruRequirements" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd ">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%--<meta http-equiv="refresh" content="300" />--%>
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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_ScanRx(varRequirementID) {
                var oWnd = radopen("../LinkForms/pg_pp_LabguruRequirements_Remark.aspx?RequirementID=" + varRequirementID, "RadWindow1");
                oWnd.Center();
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

                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabguruRequirement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAdance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--  <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfAuthorizeByID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAuthorizeByCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAuthorizeBy" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobCaseformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLabguruRequirement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdLabguruRequirement">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabguruRequirement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabguruRequirement" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />--%>
                        <%--<telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />--%>
                        <%--<telerik:AjaxUpdatedControl ControlID="grdLabguruRequirement" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabguruRequirement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLabguruRequirement" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="Labguru Requirements" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeAdance" runat="server">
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
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>

                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="5">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDeveloper" runat="server" Text="Developer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDeveloper" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="6">
                                </telerik:RadComboBox>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReleaseNo" runat="server" Text="ReleaseNo"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReleaseNo" runat="server" SkinID="Pages_Text_Mid" TabIndex="2">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblRequirementType" runat="server" Text="Requirement Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbRequirementType" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="5">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblModule" runat="server" Text="Module"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbModule" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="5">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblAssignedBy" runat="server" Text="Assigned By"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbAssignedBy" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="5">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTestingStatus" runat="server" Text="Testing Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbTestingStatus" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="6">
                                </telerik:RadComboBox>
                            </td>
                            <td align="right" colspan="7">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="7" />
                            </td>
                            <td align="right" valign="middle">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <%--<asp:Label ID="Label1" runat="server" Text="EMPLOYEE ADVANCE INFORMATION" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>--%></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeAdvance" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdLabguruRequirement" runat="server" OnNeedDataSource="grdLabguruRequirement_NeedDataSource"
                                    OnPreRender="grdLabguruRequirement_PreRender" SkinID="Pages_Grid_Without_Height"
                                    OnItemCommand="grdLabguruRequirement_ItemCommand" OnItemDataBound="grdLabguruRequirement_ItemDataBound"
                                    OnItemCreated="grdLabguruRequirement_ItemCreated" Height="400px" GridLines="Both" BorderStyle="Solid" MasterTableView-GridLines="Both" AllowMultiRowEdit="true">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="LabGuru_Requirement">
                                        <Excel FileExtension="xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <%--<asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                                Text="Export to Excel" OnClick="btnExport_Click" />--%>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                                runat="server" />
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdLabguruRequirement)" TabIndex="8">
                                            </asp:LinkButton>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="46px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                                EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" Visible="false">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridTemplateColumn UniqueName="TemplateColumn" HeaderText="Sr.No." HeaderStyle-Width="40px">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSerialNo" runat="server" Width="40px" />
                                                </ItemTemplate>
                                                <HeaderStyle Width="40px" />
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridDateTimeColumn DataField="Date" UniqueName="Date#"
                                                HeaderText="Date" HeaderStyle-Width="100px" DataType="System.String"
                                                 DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Bold="true" />

                                            <telerik:GridDropDownColumn DataField="RequirementType" UniqueName="RequirementType#"
                                                HeaderText="Requirement Type" HeaderStyle-Width="118px" DataType="System.Int32"
                                                ListTextField="Description" ListValueField="RequirementTypeID" DataSourceID="dsRequirementType"
                                                HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>

                                            <telerik:GridNumericColumn DataField="RequirementID" HeaderText="RequirementID" DataType="System.Int32"
                                                HeaderStyle-Width="250px" UniqueName="RequirementID" Visible="false" HeaderStyle-Font-Bold="true" />

                                            <telerik:GridBoundColumn DataField="Requirement" HeaderText="Requirement" DataType="System.String"
                                                HeaderStyle-Width="250px" UniqueName="Requirement#" HeaderStyle-Font-Bold="true" />

                                            <telerik:GridDropDownColumn DataField="Module" UniqueName="Module#"
                                                HeaderText="Module" HeaderStyle-Width="110px" DataType="System.String"
                                                ListTextField="Description" ListValueField="SoftwareComponentID" DataSourceID="dsModule"
                                                HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>

                                            <telerik:GridDropDownColumn DataField="Assignedby" UniqueName="Assignedby#"
                                                HeaderText="Assigned By" HeaderStyle-Width="110px" DataType="System.String"
                                                ListTextField="Description" ListValueField="AssignedbyID" DataSourceID="dsAssignedby"
                                                HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>

                                            <telerik:GridDropDownColumn DataField="Status" UniqueName="Status#"
                                                HeaderText="Status" HeaderStyle-Width="100px" DataType="System.String"
                                                ListTextField="Description" ListValueField="StatusID" DataSourceID="dsStatus"
                                                HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>

                                            <telerik:GridDropDownColumn DataField="Developer" UniqueName="Developer"
                                                HeaderText="Developer" HeaderStyle-Width="107px" DataType="System.String"
                                                ListTextField="Description" ListValueField="DeveloperID" DataSourceID="dsDeveloper"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>

                                            <telerik:GridDateTimeColumn DataField="WorkStartDate" UniqueName="WorkStartDate"
                                                HeaderText="Work Start Date" HeaderStyle-Width="170px" DataType="System.String"
                                                HeaderStyle-Font-Bold="false" PickerType="DateTimePicker" />

                                            <telerik:GridDateTimeColumn DataField="WorkDoneDate" UniqueName="WorkDoneDate"
                                                HeaderText="Work Done Date" HeaderStyle-Width="170px" DataType="System.String"
                                                HeaderStyle-Font-Bold="false" PickerType="DateTimePicker" />

                                            <telerik:GridDateTimeColumn DataField="TargetDate" UniqueName="TargetDate"
                                                HeaderText="Target Date" HeaderStyle-Width="170px" DataType="System.String"
                                                HeaderStyle-Font-Bold="false" PickerType="DateTimePicker" />

                                            <telerik:GridTemplateColumn UniqueName="IsTargetAchieved" HeaderStyle-Width="30px" HeaderText="..."
                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Image ID="TargetUnits" runat="server" Height="25px" Width="25px"
                                                        ImageUrl='<%# Eval("IsTargetAchieved").ToString() == "1" ? "../Image/ThumsUp.jpg" : Eval("IsTargetAchieved").ToString() == "2" ? "../Image/ThumsDown.jpg" : ""%>'
                                                        Visible='<%# Eval("IsTargetAchieved").ToString() == "3" ?false: true %>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="Days" HeaderText="Aging (In Days)" DataType="System.Int32"
                                                HeaderStyle-Width="102px" UniqueName="Days" HeaderStyle-Font-Bold="true" ReadOnly="true" />

                                            <%--<telerik:GridBoundColumn DataField="Hours" HeaderText="Aging (In Hours)" DataType="System.Int32"
                                                HeaderStyle-Width="108px" UniqueName="Hours" HeaderStyle-Font-Bold="true" ReadOnly="true" />--%>

                                            <telerik:GridDateTimeColumn DataField="Hours" UniqueName="Hours"
                                                HeaderText="Ageing (Hr:mm)" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                                                PickerType="TimePicker" HeaderStyle-Font-Bold="true">
                                            </telerik:GridDateTimeColumn>

                                            <telerik:GridBoundColumn DataField="Remark" HeaderText="Remark" DataType="System.String"
                                                HeaderStyle-Width="250px" UniqueName="Remark"   />

                                            <telerik:GridBoundColumn DataField="Reason" HeaderText="Justification For Delay " DataType="System.String"
                                                HeaderStyle-Width="250px" UniqueName="Reason"   />

                                            <telerik:GridBoundColumn DataField="ReleaseNo" HeaderText="Release No." DataType="System.String"
                                                HeaderStyle-Width="100px" UniqueName="ReleaseNo" HeaderStyle-Font-Bold="false" />

                                            <telerik:GridDateTimeColumn DataField="ReleaseDate" UniqueName="ReleaseDate"
                                                HeaderText="Release Date" HeaderStyle-Width="90px" DataType="System.String"
                                                 DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Bold="false" />

                                            <telerik:GridDropDownColumn DataField="TestingDoneByID" UniqueName="TestingDoneByID"
                                                HeaderText="Testing Done By" HeaderStyle-Width="106px" DataType="System.String"
                                                ListTextField="Description" ListValueField="AssignedbyID" DataSourceID="dsAssignedby"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>
                                            
                                            <telerik:GridDropDownColumn DataField="TestingStatusID" UniqueName="TestingStatusID"
                                                HeaderText="Testing Status" HeaderStyle-Width="115px" DataType="System.String"
                                                ListTextField="Description" ListValueField="StatusID" DataSourceID="dsStatus"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>

                                            <%--     <telerik:GridBoundColumn DataField="TestingRemark" HeaderText="Testing Remark" DataType="System.String"
                                                HeaderStyle-Width="250px" UniqueName="TestingRemark" HeaderStyle-Font-Bold="false" />--%>

                                            <telerik:GridTemplateColumn HeaderStyle-Width="60px" HeaderText="Testing Remark" DataField="TestingRemark" UniqueName="TestingRemark"
                                                DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnCaseDetails" runat="server" ForeColor="Blue" Text="Remarks"
                                                        ToolTip="Click to view Remark details" OnClick="lnkbtnCaseDetails_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>


                                            <telerik:GridDateTimeColumn DataField="TestingDate" UniqueName="TestingDate"
                                                HeaderText="Testing Date" HeaderStyle-Width="95px" DataType="System.String"
                                                 DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Bold="false" />


                                            

                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="true" />

                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="100px" Visible="true" />

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Scrolling SaveScrollPosition="false" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server" Visible="false">
                    </asp:Panel>
                </td>
                <td valign="middle" align="right">
                    <asp:Panel ID="Panel1" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            OnClick="btnSave_Click" CommandName="Save" ValidationGroup="SavingValidation"
                            TabIndex="9" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Cancel" TabIndex="10" />
                        <%-- <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="45px" OnClick="btnRefresh_Click" CommandName="Refresh" TabIndex="20" />--%>
                        <%--<asp:Button ID="btnExport" runat="server" Text="Print" CommandName="Print" CssClass="Operation_Button"
                        OnClick="btnExport_Click" Width="55px"></asp:Button>--%>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text=" " SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <%--<asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>--%>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="btnGetDetails"
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:SqlDataSource ID="dsModule" runat="server" OnInit="dsModule_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsStatus" runat="server" OnInit="dsStatus_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsDeveloper" runat="server" OnInit="dsDeveloper_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsAssignedby" runat="server" OnInit="dsAssignedby_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsRequirementType" runat="server" OnInit="dsRequirementType_Init"></asp:SqlDataSource>
        <asp:Panel ID="pnlRQFV" runat="server">
            <%--<asp:RequiredFieldValidator ID="rqfvEmployee" runat="server" ControlToValidate="txtEmployeeCode" Display="None"
                ErrorMessage="Please Provide Employee Code" Text="*" SetFocusOnError="True" ValidationGroup="btnGetDetails"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
