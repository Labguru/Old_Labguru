<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_PendingCasesDashboard_New.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_PendingCasesDashboard_New" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%-- <meta http-equiv="refresh" content="300" />--%>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_UpdateDueDate(varCaseNo) {
                var oWnd = radopen("../Production/pg_pp_TJobInquiry.aspx?JobEntry=" + varCaseNo, "RadWindow1");
                oWnd.Center();
            }
            function Open_JobProgressDetail(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TProgressDetail.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnPrint") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
    <script type="text/javascript">

        function CheckAll() {
            $(document).ready(function () {
                $('#cmbSubHeader_i0_chkSelectHeader').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbSubHeader_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbSubHeader_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbArea_i0_chkSelectArea').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbArea_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbArea_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbMonth_i0_chkSelectMonth').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbMonth_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbMonth_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbOU_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbOU_DropDown input').removeAttr("checked");
                    }
                });
            });
        }

    </script>
</head>
<body>
    <form id="frmCustomerStatement" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDueToday_One">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOption">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDigitalOrImportant">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmbJobEntryLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PENDING PRODUCTION CASES"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomer" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo" DropDownWidth="200px" TabIndex="12">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOU" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblFromCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnFromCustomerCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imbbtnFromCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdFCustomerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDiscription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    ReadOnly="true" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                             <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblFilter" runat="server" Text="Filter" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDigitalOrImportant" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbDigitalOrImportant_SelectedIndexChanged">
                                    <Items>
                                       <telerik:RadComboBoxItem Value="0" Text=" " />
                                        <telerik:RadComboBoxItem Value="1" Text="Prime Customer" />
                                        <telerik:RadComboBoxItem Value="2" Text="Digital Case"  Visible="false"/>
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblJobEntryLocation" runat="server" Text="Job Entry Location"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbJobEntryLocation" runat="server" TabIndex="4" AutoPostBack="true" OnSelectedIndexChanged="cmbJobEntryLocation_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlInvoiceDetail" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td colspan="2">
                                <telerik:RadGrid ID="grdInvoiceDetail" runat="server" OnPreRender="grdInvoiceDetail_PreRender"
                                    AllowMultiRowEdit="true" Height="450px" AutoGenerateColumns="false" SkinID="Pages_Grid_Reports"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdInvoiceDetail_NeedDataSource"
                                    OnPageIndexChanged="grdInvoiceDetail_PageIndexChanged" OnItemDataBound="grdInvoiceDetail_ItemDataBound"
                                    TabIndex="0">
                                    <MasterTableView EditMode="InPlace" Width="100%">
                                        <Columns>

                                            <telerik:GridTemplateColumn UniqueName="DueInEightDay" DataField="DueInEightDay" HeaderText="Pending From Eight Days"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lblRCDueInEightDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" ></asp:Label>--%>
                                                    <telerik:RadGrid ID="grdDueToday_Eight" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Eight_ItemDataBound"
                                                        OnPreRender="grdDueToday_Eight_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        ShowFooter="true" OnPageIndexChanged="grdDueToday_Eight_PageIndexChanged" Width="250px"
                                                        AllowSorting="true" OnSortCommand="grdDueToday_Eight_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="100px"
                                                                    DataField="JobEntryNumber" Aggregate="CountDistinct" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    SortExpression="JobEntryNumber" FooterStyle-ForeColor="DarkGreen">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"
                                                                            Enabled="false"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" 
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="150px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Office" HeaderStyle-Width="50px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    FooterStyle-ForeColor="DarkGreen">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="PDays" UniqueName="PDays" HeaderText="P. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="HDays" UniqueName="HDays" HeaderText="H. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="ParentGroup" UniqueName="ParentGroup" HeaderText="Group"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    DataField="ProgressDetail" SortExpression="ProgressDetail" HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueDate1" UniqueName="DueDate1"
                                                                    HeaderText="DueDate1" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker" Visible="false">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridBoundColumn DataField="JobEntryLocation" UniqueName="JobEntryLocation" HeaderText="Job Entry Location"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="false" SaveScrollPosition="false" EnableVirtualScrollPaging="false"
                                                                UseStaticHeaders="true" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn UniqueName="DueInSevenDay" DataField="DueInSevenDay" HeaderText="Pending From Seven Days"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lblRCDueInSevenDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" ></asp:Label>--%>
                                                    <telerik:RadGrid ID="grdDueToday_Seven" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Seven_ItemDataBound"
                                                        ShowFooter="true" OnPreRender="grdDueToday_Seven_PreRender" AllowPaging="false"
                                                        AllowCustomPaging="false" OnPageIndexChanged="grdDueToday_Seven_PageIndexChanged"
                                                        AllowSorting="true" OnSortCommand="grdDueToday_Seven_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="100px"
                                                                    DataField="JobEntryNumber" Aggregate="CountDistinct" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    SortExpression="JobEntryNumber" FooterStyle-ForeColor="DarkGreen">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"
                                                                            Enabled="false"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" 
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Office" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    FooterStyle-ForeColor="DarkGreen">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="PDays" UniqueName="PDays" HeaderText="P. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="HDays" UniqueName="HDays" HeaderText="H. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="ParentGroup" UniqueName="ParentGroup" HeaderText="Group"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <%--<telerik:GridDateTimeColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    DataField="ProgressDetail" SortExpression="ProgressDetail" HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueDate1" UniqueName="DueDate1"
                                                                    HeaderText="DueDate1" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker" Visible="false">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridBoundColumn DataField="JobEntryLocation" UniqueName="JobEntryLocation" HeaderText="Job Entry Location"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                                UseStaticHeaders="true" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInSixDay" DataField="DueInSixDay"
                                                HeaderText="Pending From Six Days" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lblRCDueInSixDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" ></asp:Label>--%>
                                                    <telerik:RadGrid ID="grdDueToday_Six" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Six_ItemDataBound"
                                                        ShowFooter="true" OnPreRender="grdDueToday_Six_PreRender" AllowPaging="false"
                                                        AllowCustomPaging="false" OnPageIndexChanged="grdDueToday_Six_PageIndexChanged"
                                                        AllowSorting="true" OnSortCommand="grdDueToday_Six_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="100px"
                                                                    DataField="JobEntryNumber" Aggregate="CountDistinct" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    SortExpression="JobEntryNumber" FooterStyle-ForeColor="DarkGreen">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"
                                                                            Enabled="false"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" 
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate" DataFormatString="{0:dd-MM-yyyy}"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Office" HeaderStyle-Width="50px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    FooterStyle-ForeColor="DarkGreen">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="PDays" UniqueName="PDays" HeaderText="P. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="HDays" UniqueName="HDays" HeaderText="H. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="ParentGroup" UniqueName="ParentGroup" HeaderText="Group"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    DataField="ProgressDetail" SortExpression="ProgressDetail" HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueDate1" UniqueName="DueDate1"
                                                                    HeaderText="DueDate1" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker" Visible="false">
                                                                </telerik:GridDateTimeColumn>
                                                                 <telerik:GridBoundColumn DataField="JobEntryLocation" UniqueName="JobEntryLocation" HeaderText="Job Entry Location"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                                UseStaticHeaders="true" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInFiveDay" DataField="DueInFiveDay" HeaderText="Pending From Five Days"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lblRCDueInFiveDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" ></asp:Label>--%>
                                                    <telerik:RadGrid ID="grdDueToday_Five" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Five_ItemDataBound"
                                                        OnPreRender="grdDueToday_Five_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        ShowFooter="true" OnPageIndexChanged="grdDueToday_Five_PageIndexChanged" AllowSorting="true"
                                                        OnSortCommand="grdDueToday_Five_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="100px"
                                                                    DataField="JobEntryNumber" Aggregate="CountDistinct" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    SortExpression="JobEntryNumber" FooterStyle-ForeColor="DarkGreen">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"
                                                                            Enabled="false"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>

                                                                <%-- <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" 
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate" DataFormatString="{0:dd-MM-yyyy}"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Office" HeaderStyle-Width="50px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    FooterStyle-ForeColor="DarkGreen">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="PDays" UniqueName="PDays" HeaderText="P. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="HDays" UniqueName="HDays" HeaderText="H. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="ParentGroup" UniqueName="ParentGroup" HeaderText="Group"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    DataField="ProgressDetail" SortExpression="ProgressDetail" HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueDate1" UniqueName="DueDate1"
                                                                    HeaderText="DueDate1" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker" Visible="false">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridBoundColumn DataField="JobEntryLocation" UniqueName="JobEntryLocation" HeaderText="Job Entry Location"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                                UseStaticHeaders="true" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                              <telerik:GridTemplateColumn UniqueName="DueInFourDay" DataField="DueInFourDay" HeaderText="Pending From Four Days"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lblRCDueInFourDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" ></asp:Label>--%>
                                                    <telerik:RadGrid ID="grdDueToday_Four" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Four_ItemDataBound"
                                                        OnPreRender="grdDueToday_Four_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdDueToday_Four_PageIndexChanged" ShowFooter="true" AllowSorting="true"
                                                        OnSortCommand="grdDueToday_Four_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="100px"
                                                                    DataField="JobEntryNumber" Aggregate="CountDistinct" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    SortExpression="JobEntryNumber" FooterStyle-ForeColor="DarkGreen">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"
                                                                            Enabled="false"></asp:LinkButton>
                                                                        <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                                                        <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" 
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Office" HeaderStyle-Width="50px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    FooterStyle-ForeColor="DarkGreen">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="PDays" UniqueName="PDays" HeaderText="P. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="HDays" UniqueName="HDays" HeaderText="H. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="ParentGroup" UniqueName="ParentGroup" HeaderText="Group"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    DataField="ProgressDetail" SortExpression="ProgressDetail" HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueDate1" UniqueName="DueDate1"
                                                                    HeaderText="DueDate1" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker" Visible="false">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridBoundColumn DataField="JobEntryLocation" UniqueName="JobEntryLocation" HeaderText="Job Entry Location"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                                UseStaticHeaders="true" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                             <telerik:GridTemplateColumn UniqueName="DueInThreeDay" DataField="DueInThreeDay" HeaderText="Pending From Three Days"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lblRCDueInThreeDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" ></asp:Label>--%>
                                                    <telerik:RadGrid ID="grdDueToday_Three" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Three_ItemDataBound"
                                                        OnPreRender="grdDueToday_Three_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdDueToday_Three_PageIndexChanged" ShowFooter="true" AllowSorting="true"
                                                        OnSortCommand="grdDueToday_Three_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="100px"
                                                                    DataField="JobEntryNumber" Aggregate="CountDistinct" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    SortExpression="JobEntryNumber" FooterStyle-ForeColor="DarkGreen">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"
                                                                            Enabled="false"></asp:LinkButton>
                                                                        <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                                                        <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" 
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Office" HeaderStyle-Width="50px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    FooterStyle-ForeColor="DarkGreen">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="PDays" UniqueName="PDays" HeaderText="P. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="HDays" UniqueName="HDays" HeaderText="H. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="ParentGroup" UniqueName="ParentGroup" HeaderText="Group"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <%-- <telerik:GridDateTimeColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    DataField="ProgressDetail" SortExpression="ProgressDetail" HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueDate1" UniqueName="DueDate1"
                                                                    HeaderText="DueDate1" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker" Visible="false">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridBoundColumn DataField="JobEntryLocation" UniqueName="JobEntryLocation" HeaderText="Job Entry Location"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                                UseStaticHeaders="true" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn UniqueName="DueInTwoDay" DataField="DueInTwoDay" HeaderText="Pending From Two Days"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lblRCDueInTwoDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" ></asp:Label>--%>
                                                    <telerik:RadGrid ID="grdDueToday_Two" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Two_ItemDataBound"
                                                        OnPreRender="grdDueToday_Two_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdDueToday_Two_PageIndexChanged" ShowFooter="true" AllowSorting="true"
                                                        OnSortCommand="grdDueToday_Two_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="100px"
                                                                    DataField="JobEntryNumber" Aggregate="CountDistinct" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    SortExpression="JobEntryNumber" FooterStyle-ForeColor="DarkGreen">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"
                                                                            Enabled="false"></asp:LinkButton>
                                                                        <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                                                        <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" 
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Office" HeaderStyle-Width="50px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    FooterStyle-ForeColor="DarkGreen">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="PDays" UniqueName="PDays" HeaderText="P. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="HDays" UniqueName="HDays" HeaderText="H. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="ParentGroup" UniqueName="ParentGroup" HeaderText="Group"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <%--<telerik:GridDateTimeColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    DataField="ProgressDetail" SortExpression="ProgressDetail" HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueDate1" UniqueName="DueDate1"
                                                                    HeaderText="DueDate1" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker" Visible="false">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridBoundColumn DataField="JobEntryLocation" UniqueName="JobEntryLocation" HeaderText="Job Entry Location"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                                UseStaticHeaders="true" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                             <telerik:GridTemplateColumn UniqueName="DueInOneDay" DataField="DueInOneDay" HeaderText="Pending From One Day"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <%--<asp:Label ID="lblRCDueInOneDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" ></asp:Label>--%>
                                                    <telerik:RadGrid ID="grdDueToday_One" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_One_ItemDataBound"
                                                        OnPreRender="grdDueToday_One_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdDueToday_One_PageIndexChanged" ShowFooter="true" AllowSorting="true"
                                                        OnSortCommand="grdDueToday_One_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="100px"
                                                                    DataField="JobEntryNumber" Aggregate="CountDistinct" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    SortExpression="JobEntryNumber" FooterStyle-ForeColor="DarkGreen">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"
                                                                            Enabled="false"></asp:LinkButton>
                                                                        <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                                                        <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>

                                                                <%--<telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" 
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Office" HeaderStyle-Width="50px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                                                    FooterStyle-ForeColor="DarkGreen">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="PDays" UniqueName="PDays" HeaderText="P. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="HDays" UniqueName="HDays" HeaderText="H. Days"
                                                                    HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="ParentGroup" UniqueName="ParentGroup" HeaderText="Group"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <%-- <telerik:GridDateTimeColumn DataField="ExpectedDeliveryDate" UniqueName="ExpectedDeliveryDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="140px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker">
                                                                </telerik:GridDateTimeColumn>--%>
                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    DataField="ProgressDetail" SortExpression="ProgressDetail" HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueDate1" UniqueName="DueDate1"
                                                                    HeaderText="DueDate1" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime"
                                                                    PickerType="DateTimePicker" Visible="false">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridBoundColumn DataField="JobEntryLocation" UniqueName="JobEntryLocation" HeaderText="Job Entry Location"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                                UseStaticHeaders="true" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            ScrollHeight="50px" UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <telerik:RadComboBox ID="cmbOption" SkinID="Pages_Combo_WithoutWidth" Width="150px"
                            TabIndex="-1" runat="server" AutoPostBack="true">
                            <Items>
                                <telerik:RadComboBoxItem Value="1" Text="Pending From One Day" Selected="true" />
                                <telerik:RadComboBoxItem Value="2" Text="Pending From Two Days" />
                                <telerik:RadComboBoxItem Value="3" Text="Pending From Three Days" />
                                <telerik:RadComboBoxItem Value="4" Text="Pending From Four Days" />
                                <telerik:RadComboBoxItem Value="5" Text="Pending From Five Days" />
                                <telerik:RadComboBoxItem Value="6" Text="Pending From Six Days" />
                                <telerik:RadComboBoxItem Value="7" Text="Pending From Seven Days" />
                                <telerik:RadComboBoxItem Value="8" Text="Pending From Eight Days" />
                            </Items>
                        </telerik:RadComboBox>
                        <asp:Button ID="btnPrint" runat="server" Text="Export" CssClass="Operation_Button"
                            Width="55px" CausesValidation="false" CommandName="Export" TabIndex="11" OnClick="btnPrint_Click" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CausesValidation="false" CommandName="Refresh" TabIndex="11" OnClick="btnRefresh_Click" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel">
                    </asp:Label>
                    <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                        SkinID="DentaSoft_vSummary" />
                </a>
            </h3>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
