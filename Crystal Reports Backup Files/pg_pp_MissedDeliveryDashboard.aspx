<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MissedDeliveryDashboard.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MissedDeliveryDashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<meta http-equiv="refresh" content="300" />--%>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">


            function Open_UpdateDueDate(varCaseNo) {
                var oWnd = radopen("../Production/pg_pp_TJobInquiry.aspx?JobEntry=" + varCaseNo, "RadWindow1");
                oWnd.Center();
            }
            function Open_JobProgressDetail(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TProgressDetail.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }
            function centerLoadingPanel(sender, args) {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnPrint") != -1)) {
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
                <telerik:AjaxSetting AjaxControlID="btnPrint">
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDueToday_Today">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCityGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDigitalOrImportant">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmbJobEntryLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="MISSED DELIVERY " SkinID="ScreenInformation"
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
                            <td>
                                <asp:Label ID="lblDueDate" runat="server" Text="DueDate"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpDueDate" runat="server" SkinID="Pages_DTP" TabIndex="3"></telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStatus" runat="server" TabIndex="2" AutoPostBack="true" OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" DropDownWidth="120px">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="All" />
                                        <telerik:RadComboBoxItem Value="1" Text="Delivered" />
                                        <telerik:RadComboBoxItem Value="2" Text="Under Process" Selected="true" />
                                        <telerik:RadComboBoxItem Value="3" Text="Process Completed" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCity" runat="server" Text="City Group" />
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCityGroup" runat="server" SkinID="Pages_Combo" OnSelectedIndexChanged="cmbCityGroup_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblFilter" runat="server" Text="Filter" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDigitalOrImportant" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbDigitalOrImportant_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text=" " />
                                        <telerik:RadComboBoxItem Value="1" Text="Prime Customer" />
                                        <telerik:RadComboBoxItem Value="2" Text="Digital Case" Visible="false" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCaseType" runat="server" Text="Case Type"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbCaseType" SkinID="Pages_Combo" TabIndex="6" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbCaseType_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>


                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblLocation" runat="server" Text="Location" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo" TabIndex="7" OnSelectedIndexChanged="cmbJobEntryLocation_SelectedIndexChanged"
                                    runat="server">
                                </telerik:RadComboBox>
                            </td>
                            <%-- <td></td>
                          <td></td>--%>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" OnClick="btnGetDetail_Click" TabIndex="3" Text="Get Detail" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlInvoiceDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdInvoiceDetail" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdInvoiceDetail_PreRender" AllowMultiRowEdit="true" Height="460px"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdInvoiceDetail_NeedDataSource"
                                    OnPageIndexChanged="grdInvoiceDetail_PageIndexChanged" OnItemDataBound="grdInvoiceDetail_ItemDataBound"
                                    TabIndex="0">
                                    <MasterTableView EditMode="InPlace">
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="DeliveryMissed" DataField="DeliveryMissed"
                                                HeaderText="Delivery Missed" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true"
                                                HeaderStyle-Font-Size="Medium">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRCDeliveryMissed" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true"></asp:Label>
                                                    <telerik:RadGrid ID="grdDueToday_Two" runat="server" SkinID="Pages_Grid_Without_Height_Export"
                                                        AllowMultiRowEdit="true" Height="420px" OnItemDataBound="grdDueToday_Two_ItemDataBound"
                                                        OnPreRender="grdDueToday_Two_PreRender" AllowPaging="true" AllowCustomPaging="false" PageSize="10"
                                                        Width="100%" OnPageIndexChanged="grdDueToday_Two_PageIndexChanged" AllowSorting="true"
                                                        OnSortCommand="grdDueToday_Two_SortCommand"
                                                        OnNeedDataSource="grdDueToday_Two_NeedDataSource">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridTemplateColumn UniqueName="JobEntryNumber" HeaderText="Imp No." HeaderStyle-Width="75px"
                                                                    SortExpression="JobEntryNumber">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("JobEntryNumber")%>'
                                                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"></asp:LinkButton>
                                                                        <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                                                        <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                                    HeaderText="Imp. Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="TransactionTime" UniqueName="TransactionTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridBoundColumn DataField="Branch" UniqueName="Branch" HeaderText="Customer"
                                                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient"
                                                                    HeaderStyle-Width="115px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="JobType" UniqueName="JobType" HeaderText="JobType"
                                                                    HeaderStyle-Width="115px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="Product Code" UniqueName="Product Code" HeaderText="Code"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true" SortExpression="Product Code">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                                                    HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true" SortExpression="Product">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Category Code" UniqueName="Category Code" HeaderText="Code"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true" SortExpression="Category Code">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Category" UniqueName="Category" HeaderText="Category"
                                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true" SortExpression="Category">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Unit" UniqueName="Unit" HeaderText="Unit" HeaderStyle-Width="50px"
                                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>

                                                                <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate"
                                                                    HeaderText="Due Date" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="DueTime" UniqueName="DueTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridDateTimeColumn DataField="DeliveryDate" UniqueName="DeliveryDate"
                                                                    HeaderText="Delivery Date" ReadOnly="true" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" PickerType="DatePicker">
                                                                </telerik:GridDateTimeColumn>
                                                                <telerik:GridDateTimeColumn DataField="DeliveryTime" UniqueName="DeliveryTime"
                                                                    HeaderText="Time" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" DataFormatString="{0:t}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>

                                                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                                                    HeaderStyle-Width="150px">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                                <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                                                    HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Hold Days" UniqueName="Hold Days" HeaderText="Hold Days"
                                                                    HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true" SortExpression="Hold Days">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridBoundColumn DataField="Ageing" Visible="true" UniqueName="Ageing" HeaderText="Ageing"
                                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                                    DataType="System.String" ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridDateTimeColumn DataField="AgeingNew" UniqueName="AgeingNew"
                                                                    HeaderText="Hr:mm" ReadOnly="true" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                                                                    PickerType="TimePicker">
                                                                </telerik:GridDateTimeColumn>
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
                                                                <telerik:GridBoundColumn DataField="DueDateToBufferTime" UniqueName="DueDateToBufferTime"
                                                                    HeaderText="Due Date To Buffer Time" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime">
                                                                </telerik:GridBoundColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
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
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <telerik:RadComboBox ID="cmbOption" SkinID="Pages_Combo_WithoutWidth" Width="150px"
                            TabIndex="-1" runat="server" Visible="false">
                            <Items>
                                <telerik:RadComboBoxItem Value="1" Text="Due In One Day" Selected="true" />
                                <telerik:RadComboBoxItem Value="2" Text="Due In Two Days" />
                                <telerik:RadComboBoxItem Value="3" Text="Due In Three Days" />
                                <telerik:RadComboBoxItem Value="4" Text="Due In Four Days" />
                                <telerik:RadComboBoxItem Value="5" Text="Due In Five Days" />
                            </Items>
                        </telerik:RadComboBox>
                        <asp:Button ID="btnPrint" runat="server" Text="Export" CssClass="Operation_Button"
                            Visible="true" Width="55px" CausesValidation="false" CommandName="Export" TabIndex="11"
                            OnClick="btnPrint_Click" />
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

         <telerik:RadToolTip ID="tltpPageLoadMessage" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
           
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
            <table class="PanelTable" border="0">
               

             
                 <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color:red; font-weight: bold; font-size: 20px">&#9888; Warning!!! &#9888;</span></td>
                            </tr>

                           <%--  <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <span>
                                        <label  id="PageLoadMsg" runat="server"></label>
                                     </span>

                                </td>
                            </tr>--%>

                            <tr style="color:blue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;background-color: gold;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                     This page will not be available from 11th April. 2022 please login into new labguru updated version on below URL :
                                        <br />
                                       
                                        <asp:HyperLink id="HyperLiveUrl" 
                                             
                                              Target="_new"
                                              runat="server"
                                            style="color: blue;
                                                font-family: 'Arial, Helvetica, sans-serif';
                                                font-size: 20px;
                                                font-weight: bolder;"/>  

                                     </span></h4>
                                          <h4> <span>
                                       
                                           Your user credentials remain the same.<br />
                                              <br />
                                          If you have any question please contact Labguru Team - 8087465527  <h4><span><span>
                                          </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thanks for your kind support </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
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
    </form>
</body>
</html>
