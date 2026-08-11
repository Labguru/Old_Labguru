<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TProgressDetail.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TProgressDetail" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMProgressDetail" runat="server" defaultbutton="btnrdwinClose" height="100%">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProgressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPendingProgressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProgressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPendingProgressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtImpressionno">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProgressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPendingProgressDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProgressDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPendingProgressDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="grdDeptInDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDeptInDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PROGRESS DETAIL" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlProgressDetailInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>&nbsp;<asp:HiddenField ID="hdfjobentry" runat="server" />
                                <asp:HiddenField ID="hdfrefid" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbImpressionNo" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbImpressionNo_SelectedIndexChanged" HighlightTemplatedItems="true"
                                    TabIndex="1">
                                    <ItemTemplate>
                                        <asp:Label ID="lblReferenceID" runat="server" Text='<%#Eval("ReferenceID") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblImpressionNo" runat="server" Text='<%#Eval("TransactionNumber") %>'
                                            Visible="true"></asp:Label>
                                        <asp:Label ID="lblCustomerID" runat="server" Text='<%#Eval("CustomerID") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblCustomerCode" runat="server" Text='<%#Eval("Code") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblCustomerDesc" runat="server" Text='<%#Eval("Description") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfvImpressionno" runat="server" ControlToValidate="cmbImpressionNo"
                                    Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                            </td>
                            <td>&nbsp;
                            </td>
                            <td>&nbsp;
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
                    <tr>
                        <td>
                            <asp:Label ID="Label5" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="Progress Detail"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdProgressDetail" runat="server" SkinID="Pages_Grid_Without_Height_Width97%_NoAddRow" AllowMultiRowSelection="true"
                                OnItemDataBound="grdProgressDetail_ItemDataBound" OnItemCommand="grdProgressDetail_ItemCommand" EnableAJAX="false"
                                OnPreRender="grdProgressDetail_PreRender" GridLines="Both"
                                Height="450px">
                                <ExportSettings>
                                    <Excel Format="Html" FileExtension=".xls" />
                                </ExportSettings>
                                <MasterTableView TableLayout="Fixed" HeaderStyle-HorizontalAlign="Center" CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Export to excel"
                                            runat="server" CssClass="btn_Red"  />
                                    </CommandItemTemplate>
                                    <Columns>
                                        <%--<telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                            EditImageUrl="../Image/False.JPG" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center"
                            ItemStyle-VerticalAlign="Middle" UpdateImageUrl="../Image/Update.gif" CancelImageUrl="../Image/Cancel.gif"
                            InsertImageUrl="../Image/AddRecord.gif">
                        </telerik:GridEditCommandColumn>
                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                            HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                            ItemStyle-VerticalAlign="Middle" Visible="false">
                        </telerik:GridButtonColumn>--%>
                                        <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="JobEntryNo" HeaderText="Impression No." DataType="System.String"
                                            HeaderStyle-Width="150px" UniqueName="JobEntryNo" HeaderStyle-Font-Italic="true"
                                            Visible="false" />

                                        <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department"
                                            DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="ProcessID" UniqueName="ProcessID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="ProcessCode" UniqueName="ProcessCode@" HeaderText="Process Code"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process"
                                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode@" HeaderText="Employee Code"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                            DataType="System.String" HeaderStyle-Width="180px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="ProductCode" HeaderText="Product Code" UniqueName="ProductCode@"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Product" HeaderText="Product" DataType="System.String"
                                            HeaderStyle-Width="250px" UniqueName="Product" HeaderStyle-Font-Italic="true" />

                                        <telerik:GridDateTimeColumn DataField="GivenTime" UniqueName="GivenTime" HeaderText="Given Time"
                                            HeaderStyle-Width="150px" PickerType="DateTimePicker" HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" />
                                        <telerik:GridDateTimeColumn DataField="ReciveTime" UniqueName="ReciveTime" HeaderText="Receive Time"
                                            HeaderStyle-Width="150px" PickerType="DateTimePicker" HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" />
                                        <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                            DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="DepartmentID" UniqueName="DepartmentID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="DepartmentCode" UniqueName="DepartmentCode" HeaderText="Department Code"
                                            DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department"
                                            DataType="System.String" HeaderStyle-Width="250px" Visible="false" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="Units" UniqueName="Units" HeaderText="Unit"
                                            DataType="System.Decimal" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridCheckBoxColumn DataField="IsLast" UniqueName="IsLast" Visible="false"
                                            DataType="System.Boolean">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridDateTimeColumn DataField="Rework1GivenTime" UniqueName="Rework1GivenTime"
                                            HeaderText="Rework1 Given Time" HeaderStyle-Width="150px" PickerType="DateTimePicker"
                                            HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" />
                                        <telerik:GridDateTimeColumn DataField="Rework1ReciveTime" UniqueName="Rework1ReciveTime"
                                            HeaderText="Rework1 Receive Time" HeaderStyle-Width="150px" PickerType="DateTimePicker"
                                            HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"/>
                                        <telerik:GridDateTimeColumn DataField="Rework2GivenTime" UniqueName="Rework2GivenTime"
                                            HeaderText="Rework2 Given Time" HeaderStyle-Width="150px" PickerType="DateTimePicker"
                                            HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" />
                                        <telerik:GridDateTimeColumn DataField="Rework2ReciveTime" UniqueName="Rework2ReciveTime"
                                            HeaderText="Rework2 Receive Time" HeaderStyle-Width="150px" PickerType="DateTimePicker"
                                            HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"/>
                                        <telerik:GridDateTimeColumn DataField="Rework3GivenTime" UniqueName="Rework3GivenTime"
                                            HeaderText="Rework3 Given Time" HeaderStyle-Width="150px" PickerType="DateTimePicker"
                                            HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" />
                                        <telerik:GridDateTimeColumn DataField="Rework3ReciveTime" UniqueName="Rework3ReciveTime"
                                            HeaderText="Rework3 Receive Time" HeaderStyle-Width="150px" PickerType="DateTimePicker"
                                            HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" />
                                        <telerik:GridDateTimeColumn DataField="Rework4GivenTime" UniqueName="Rework4GivenTime"
                                            HeaderText="Rework4 Given Time" HeaderStyle-Width="150px" PickerType="DateTimePicker"
                                            HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" />
                                        <telerik:GridDateTimeColumn DataField="Rework4ReciveTime" UniqueName="Rework4ReciveTime"
                                            HeaderText="Rework4 Receive Time" HeaderStyle-Width="150px" PickerType="DateTimePicker"
                                            HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" />
                                        <telerik:GridNumericColumn DataField="ProcessPlanID" UniqueName="ProcessPlanID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="ProcessPlanCode" UniqueName="ProcessPlanCode@"
                                            HeaderText="Process Plan Code" HeaderStyle-Width="250px" DataType="System.String"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ProcessPlan" UniqueName="ProcessPlan" HeaderText="Process Plan"
                                            HeaderStyle-Width="100px" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="IssuedReceivedTypeID" UniqueName="IssuedReceivedTypeID"
                                            Visible="false" DataType="System.Byte">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="ProcessTimeID" UniqueName="ProcessTimeID" Visible="false"
                                            DataType="System.Byte">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridCheckBoxColumn DataField="RequiredDesignWise" UniqueName="RequiredDesignWise"
                                            Visible="false" DataType="System.Boolean">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridCheckBoxColumn DataField="IsRecordToBeSaved" UniqueName="IsRecordToBeSaved"
                                            Visible="false" DataType="System.Boolean">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridBoundColumn DataField="Comments" HeaderText="Comments" DataType="System.String"
                                            HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modified By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                          <telerik:GridBoundColumn DataField="Location" UniqueName="Location"
                                            HeaderText="Location"   ReadOnly="true" DataType="System.String" HeaderStyle-Width="110px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="In By" UniqueName="In By"
                                            HeaderText="Done By (Dept)"   ReadOnly="true" DataType="System.String" HeaderStyle-Width="110px"
                                            HeaderStyle-Font-Italic="true" />

                                        <telerik:GridBoundColumn DataField="Out By" UniqueName="Out By"
                                            HeaderText="Given By (Dept)"   ReadOnly="true" DataType="System.String" HeaderStyle-Width="110px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="false">
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True" />
                                    <Selecting AllowRowSelect="true" />
                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label1" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="Department In Detail"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdDeptInDetail" runat="server" SkinID="Pages_Grid_ForExport_AutoColumn" AllowMultiRowEdit="false"
                                GridLines="Both" HeaderStyle-Wrap="true"
                                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" Height="350px" Width="100px"
                                AutoGenerateColumns="false" AllowSorting="false" AllowPaging="false" ShowFooter="false" ExportSettings-ExportOnlyData="true"
                                ExportSettings-IgnorePaging="true" Visible="false">
                                <ExportSettings>
                                    <Excel Format="Html" FileExtension=".xls" />
                                </ExportSettings>
                                <MasterTableView TableLayout="Fixed" HeaderStyle-HorizontalAlign="Center" CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Export to excel"
                                            runat="server"  CssClass="btn_Red"/>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department"
                                            DataType="System.String" HeaderStyle-Width="70px" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="IN Time" UniqueName="IN Time" HeaderText="IN Time" HeaderStyle-Width="140px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="OUT Time" UniqueName="OUT Time" HeaderText="OUT Time"
                                            HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true" SortExpression="Product">
                                        </telerik:GridBoundColumn>
                                        <%--   <telerik:GridBoundColumn DataField="Total Hrs" UniqueName="Total Hrs" HeaderText="Total Hrs"
                                            HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>--%>
                                        <telerik:GridBoundColumn DataField="Day" UniqueName="Day" HeaderText="Day(s)" HeaderStyle-VerticalAlign="Top"
                                            HeaderStyle-Width="50px" DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridDateTimeColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing (Hr:mm)" ReadOnly="true"
                                            HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                            DataFormatString="{0:HH:mm}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridBoundColumn DataField="Current Status" UniqueName="Current Status" HeaderText="Current Status"
                                            HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings
                                    AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                                    <Scrolling AllowScroll="true"
                                        SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                        UseStaticHeaders="true" />
                                    <KeyboardNavigationSettings
                                        FocusKey="G" />
                                </ClientSettings>
                                <GroupingSettings
                                    RetainGroupFootersVisibility="true" />
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0" style="display: none">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="17" />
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
                            <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetDetailValidation" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text="Progress Detail Information"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    </form>
</body>
</html>
