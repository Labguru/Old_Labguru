<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_CustomerEntryReport.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_CustomerEntryReport" Theme="DentaSoftSkin"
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

            function CheckAll() {
                $(document).ready(function () {
                    debugger;
                    $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                        if (this.checked) { // check select status
                            $('#cmbOU_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbOU_DropDown input').removeAttr("checked");
                        }
                    });
                });
            }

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

            function Open_CustomerAnalysis_New_Attempts(varTypeOfReportID, varHeaderTypeID, varCustomerCode, varMonth, varYear, varHeaderName) {
                var oWnd = radopen("../Reports/pg_rpt_pp_CustomerAnalysis_New_Attempts.aspx?TypeOfReportID=" + varTypeOfReportID + "&HeaderTypeID=" + varHeaderTypeID + "&CustomerCode=" + varCustomerCode + "&Month=" + varMonth + "&Year=" + varYear + "&HeaderName=" + varHeaderName, "RadWindow1");
                oWnd.Center();
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTCourierRegister" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpCustomerDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbState">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomerArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCity">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER ENTRY REPORT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlCustomerEntry" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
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
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo" DropDownWidth="200px" TabIndex="1">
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
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSalesState" runat="server" Text="State"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbState" runat="server" TabIndex="2" AutoPostBack="true" OnSelectedIndexChanged="cmbState_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="City"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCity" runat="server" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="cmbCity_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Station"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStation" runat="server" TabIndex="4">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerArea" runat="server" Text="Cust. Area"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomerArea" runat="server" TabIndex="5" AutoPostBack="true" OnSelectedIndexChanged="cmbCustomerArea_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="7" OnClick="btnGetDetails_Click" ValidationGroup="SavingValidationGetDetail" />
                            </td>
                            <td>
                                <asp:Label ID="lblDuration" runat="server" Text="Duration" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDuration" runat="server" DropDownWidth="146px"
                                    OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" TabIndex="8" Visible="false">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="30" Text="Last 30 Days" Selected="true" />
                                        <telerik:RadComboBoxItem Value="90" Text="Last 3 Months" />
                                        <telerik:RadComboBoxItem Value="180" Text="Last 6 Months" />
                                        <telerik:RadComboBoxItem Value="275" Text="Last 9 Months" />
                                        <telerik:RadComboBoxItem Value="365" Text="Last 1 Year" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                    </table>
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
                            <td colspan="2">
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <telerik:RadGrid ID="grdCustomerEntry" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                                    EnableViewState="true" Height="420px" AllowMultiRowEdit="true" GridLines="Both" BorderStyle="Solid"
                                    AllowSorting="false" OnNeedDataSource="grdCustomerEntry_NeedDataSource"
                                    AllowPaging="true" AllowCustomPaging="true" PageSize="13" OnPageIndexChanged="grdCustomerEntry_PageIndexChanged"
                                    OnItemCreated="grdCustomerEntry_ItemCreated">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Customer Entry Report" IgnorePaging="true">
                                        <Excel Format="Html" FileExtension=".xls" />
                                    </ExportSettings>
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                        HeaderStyle-HorizontalAlign="Center">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="gridBtnExcel_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="65px" HeaderText="Follow UP"
                                                DataField="Attempt" HeaderStyle-VerticalAlign="Bottom" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAttempt" runat="server"></asp:Label>
                                                    <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text="..."
                                                        OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="LastFollowUpDate" UniqueName="LastFollowUpDate" HeaderText="Last Follow Up Date"
                                            HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="155px"  DataFormatString="{0:dd-MM-yyyy}" 
                                            DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.String" ItemStyle-HorizontalAlign="Left" />

                                            <telerik:GridBoundColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />

                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="WinDate" UniqueName="WinDate" HeaderText="Win Date" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" DataType="System.DateTime" Visible="true" ReadOnly="true"  DataFormatString="{0:dd-MM-yyyy}"  />

                                            <telerik:GridBoundColumn DataField="1stJobEntryDate" UniqueName="1stJobEntryDate" HeaderText="1st Job Entry Date"
                                                HeaderStyle-Width="110px" DataType="System.DateTime" Visible="true" ReadOnly="true"  DataFormatString="{0:dd-MM-yyyy}"  />

                                            <telerik:GridBoundColumn DataField="Ageing" Visible="true" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Width="170px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" SortExpression="Ageing">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="Ageing2" Visible="false" UniqueName="Ageing2" HeaderText="Ageing (Days)"
                                                HeaderStyle-Width="120px" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" SortExpression="Ageing">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridTemplateColumn DataField="Average Sale Amount" UniqueName="Average Sale Amount" HeaderText="Avg. Sale Amount"
                                                HeaderStyle-Width="110px" HeaderStyle-VerticalAlign="Bottom" DataType="System.Int32" ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnAvgSaleAmount" runat="server" Text='<%# Eval("Average Sale Amount", "{0:n}") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnAvgSaleAmount_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="Week1" UniqueName="Week1" HeaderText="Week 1 Sale"
                                                HeaderStyle-Width="100px" HeaderStyle-VerticalAlign="Bottom"
                                                DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="Week1" runat="server" Text='<%# Eval("Week1", "{0:n}")%>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnWeekwiseSale_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="Week2" UniqueName="Week2" HeaderText="Week 2 Sale"
                                                HeaderStyle-Width="100px" HeaderStyle-VerticalAlign="Bottom"
                                                DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="Week2" runat="server" Text='<%# Eval("Week2", "{0:n}")%>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnWeekwiseSale_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="Week3" UniqueName="Week3" HeaderText="Week 3 Sale"
                                                HeaderStyle-Width="100px" HeaderStyle-VerticalAlign="Bottom"
                                                DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="Week3" runat="server" Text='<%# Eval("Week3", "{0:n}")%>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnWeekwiseSale_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="Week4" UniqueName="Week4" HeaderText="Week 4 Sale"
                                                HeaderStyle-Width="100px" HeaderStyle-VerticalAlign="Bottom"
                                                DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="Week4" runat="server" Text='<%# Eval("Week4", "{0:n}")%>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnWeekwiseSale_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="Month Total" UniqueName="Month Total" HeaderText="Current Month Total"
                                                HeaderStyle-Width="120px" ReadOnly="true" Visible="true" DataFormatString="{0:n}"
                                                DataType="System.Decimal" />

                                            <telerik:GridBoundColumn DataField="Source" UniqueName="Source" HeaderText="Source" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="BDE" UniqueName="BDE" HeaderText="BDE" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="CustomerArea" UniqueName="CustomerArea" HeaderText="Customer Area" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="OUID" UniqueName="OUID" HeaderText="OUID" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />

                                            <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OU" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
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
                </div>
            </div>
        </asp:Panel>

        <telerik:RadToolTip ID="tltpCustomerDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="450px" Height="400px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text="CUSTOMER DETAILS : "></asp:Label>
                        <asp:Label ID="lblQuery" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdCustomerDetails" runat="server" AutoGenerateColumns="false" Skin="Simple" SkinID="Pages_Grid_ForExport_AutoColumn"
                            TabIndex="-1" AllowMultiRowEdit="true" GridLines="Both" BorderStyle="Solid" ShowFooter="true" OnItemCommand="grdCustomerDetails_ItemCommand">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Customer Details" IgnorePaging="true">
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                        HeaderStyle-Width="35px" ReadOnly="true" Visible="true"
                                        DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="Unit" UniqueName="Unit" HeaderText="Unit"
                                        HeaderStyle-Width="15px" ReadOnly="true" Visible="true"
                                        DataType="System.Int32" />

                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" Aggregate="Sum" FooterText=""
                                        HeaderStyle-Width="25px" ReadOnly="true" Visible="true"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Center" />
                                </Columns>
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
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="54" />
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
