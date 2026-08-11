<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_JobDeliveryDashboard.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_pp_JobDeliveryDashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
                if ((eventArgs.EventTarget.indexOf("btnPrint") != -1) || (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function CheckAll() {
                $(document).ready(function () {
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
    <form id="frmRescheduledCasesDashboard" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJDCasesDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdJDCasesDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpCaseDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJDCasesDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJDCasesDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbRefCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJDCasesDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOffice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="CmbDoctor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJDCasesDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJDCasesDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpCaseDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJDCasesDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpCaseDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCaseDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpCaseDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCaseDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCaseDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpCaseDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOU">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="CmbDoctor" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="CmbDoctor" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOffice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CmbDoctor" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDigitalOrImportant">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJDCasesDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DUE DATE ANALYSIS DASHBOARD" SkinID="ScreenInformation"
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
                            <td class="TD1_2"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_8"></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo" DropDownWidth="200px">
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
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomer" runat="server" TabIndex="1" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    OnSelectedIndexChanged="cmbCustomer_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblRefCustomer" runat="server" Text="Ref. Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbRefCustomer" runat="server" TabIndex="2" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOffice" runat="server" Text="Office"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOffice" runat="server" TabIndex="3" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    OnSelectedIndexChanged="cmbOffice_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Doctor"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="CmbDoctor" runat="server" TabIndex="4" MarkFirstMatch="true" AllowCustomText="true"
                                    DropDownWidth="300px">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="7" OnClick="btnGetDetails_Click" ValidationGroup="GetDetailsValidation" />
                            </td>
                            <td>
                                <asp:Label ID="lblImpNo" runat="server" Text="Imp. No." Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtImpNo" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" TabIndex="4" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFilter" runat="server" Text="Filter" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDigitalOrImportant"  width="138px" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbDigitalOrImportant_SelectedIndexChanged">
                                    <Items>
                                      <telerik:RadComboBoxItem Value="0" Text=" " />
                                        <telerik:RadComboBoxItem Value="1" Text="Prime Customer" />
                                        <telerik:RadComboBoxItem Value="2" Text="Digital Case" Visible="false" />
                                    </Items>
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
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                                <telerik:RadGrid ID="grdJDCasesDetails" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdJDCasesDetails_PreRender" AllowMultiRowEdit="true" Height="450px"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdJDCasesDetails_NeedDataSource"
                                    OnPageIndexChanged="grdJDCasesDetails_PageIndexChanged" OnItemDataBound="grdJDCasesDetails_ItemDataBound"
                                    TabIndex="0" ShowFooter="true">
                                    <MasterTableView EditMode="InPlace">
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="60px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                ReadOnly="true">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="TotalNoofCases" UniqueName="TotalNoofCases" HeaderText="Total Cases"
                                                HeaderStyle-Width="50px" Aggregate="Sum" FooterText=" " ReadOnly="true" DataType="System.Int32"
                                                ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay1" UniqueName="NoofCasesForDueDay1" HeaderText="1 Day" HeaderStyle-Width="8px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_1" runat="server" Text='<%# Eval("NoofCasesForDueDay1") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay2" UniqueName="NoofCasesForDueDay2" HeaderText="2 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_2" runat="server" Text='<%# Eval("NoofCasesForDueDay2") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay3" UniqueName="NoofCasesForDueDay3" HeaderText="3 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_3" runat="server" Text='<%# Eval("NoofCasesForDueDay3") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay4" UniqueName="NoofCasesForDueDay4" HeaderText="4 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_4" runat="server" Text='<%# Eval("NoofCasesForDueDay4") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay5" UniqueName="NoofCasesForDueDay5" HeaderText="5 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_5" runat="server" Text='<%# Eval("NoofCasesForDueDay5") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay6" UniqueName="NoofCasesForDueDay6" HeaderText="6 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_6" runat="server" Text='<%# Eval("NoofCasesForDueDay6") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay7" UniqueName="NoofCasesForDueDay7" HeaderText="7 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_7" runat="server" Text='<%# Eval("NoofCasesForDueDay7") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay8" UniqueName="NoofCasesForDueDay8" HeaderText="8 Days"
                                                HeaderStyle-Width="10px"
                                                ReadOnly="true" Aggregate="Sum" FooterText=" " Visible="true"
                                                FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_8" runat="server" Text='<%# Eval("NoofCasesForDueDay8") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <%--********************************************************************--%>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay9" UniqueName="NoofCasesForDueDay9" HeaderText="9 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_9" runat="server" Text='<%# Eval("NoofCasesForDueDay9") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay10" UniqueName="NoofCasesForDueDay10" HeaderText="10 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_10" runat="server" Text='<%# Eval("NoofCasesForDueDay10") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay11" UniqueName="NoofCasesForDueDay11" HeaderText="11 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_11" runat="server" Text='<%# Eval("NoofCasesForDueDay11") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay12" UniqueName="NoofCasesForDueDay12" HeaderText="12 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_12" runat="server" Text='<%# Eval("NoofCasesForDueDay12") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay13" UniqueName="NoofCasesForDueDay13" HeaderText="13 Days" HeaderStyle-Width="10px"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_13" runat="server" Text='<%# Eval("NoofCasesForDueDay13") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay14" UniqueName="NoofCasesForDueDay14" HeaderText="14 Days"
                                                HeaderStyle-Width="10px"
                                                ReadOnly="true" Aggregate="Sum" FooterText=" " Visible="true"
                                                FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_14" runat="server" Text='<%# Eval("NoofCasesForDueDay14") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="NoofCasesForDueDay15" UniqueName="NoofCasesForDueDay15" HeaderText="14+ Days"
                                                HeaderStyle-Width="10px"
                                                ReadOnly="true" Aggregate="Sum" FooterText=" " Visible="true"
                                                FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbl_15" runat="server" Text='<%# Eval("NoofCasesForDueDay15") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnDay1_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <%--*********************************************************************--%>
                                            <telerik:GridCalculatedColumn HeaderText="Row Total" DataFields="NoofCasesForDueDay1, NoofCasesForDueDay2, NoofCasesForDueDay3, NoofCasesForDueDay4, NoofCasesForDueDay5, NoofCasesForDueDay6, NoofCasesForDueDay7, NoofCasesForDueDay8,
                                                NoofCasesForDueDay9, NoofCasesForDueDay10, NoofCasesForDueDay11, NoofCasesForDueDay12, NoofCasesForDueDay13, NoofCasesForDueDay14, NoofCasesForDueDay15"
                                                Expression="{0}+{1}+{2}+{3}+{4}+{5}+{6}+{7}+{8}+{9}+{10}+{11}+{12}+{13}+{14}" HeaderStyle-Width="10px" DataType="System.Int32" ItemStyle-HorizontalAlign="Center"
                                                Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" />

                                            <telerik:GridBoundColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID"
                                                HeaderStyle-Width="10px" ReadOnly="true" Visible="false"
                                                DataType="System.Int32" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <telerik:RadToolTip ID="tltpCaseDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text="DUE DATE ANALYSIS CASES DETAILS : "></asp:Label>
                        <asp:Label ID="lblCount" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdCaseDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="150px">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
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
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="12" />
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
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="GetDetailsValidation"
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
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvSupplyTypeForGetDash" runat="server" ControlToValidate="dtpStartingDate"
                Display="None" ErrorMessage="Please Select From Date." SetFocusOnError="True" ValidationGroup="GetDetailsValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="dtpEndingDate"
                Display="None" ErrorMessage="Please Select To Date." SetFocusOnError="True" ValidationGroup="GetDetailsValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>


