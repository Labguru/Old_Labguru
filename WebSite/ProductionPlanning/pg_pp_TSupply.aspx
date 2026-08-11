<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TSupply.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TSupply" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            font-size: smaller;
        }

        .button-success {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: 15px;
        }
    </style>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function OpenThenPrint(htmlContent) {
                //debugger;
                var printWindow = window.open('', '_blank', 'height=600,width=800');
                printWindow.document.write(htmlContent);
                printWindow.document.close();
                setTimeout(function () {
                    printWindow.print();
                }, 500);
                return false;
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTSupply" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAWB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTSupply" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAWB" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTSupply" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSupplyDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAWB" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="CmbSupplyType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTSupply" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSupplyDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAWB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBxAWBNo" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTSupply" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSupplyDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOffice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTSupply" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSupplyDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="CmbDoctor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDashboardDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSupplyDetailsInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpBarcode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSupplyDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpBarcode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSupplyDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSupplyDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpBarcode" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAWB">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAWB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdBarcode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBarcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBxAWBNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAWB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBxAWBNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SUPPLY" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlTSupply" runat="server">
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
                                <asp:Label ID="Label1" runat="server" Text="Supply Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="CmbSupplyType" runat="server" TabIndex="1" AutoPostBack="true" OnSelectedIndexChanged="CmbSupplyType_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                        <telerik:RadComboBoxItem Value="1" Text="RX" />
                                        <telerik:RadComboBoxItem Value="2" Text="AWB Copies" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomer" runat="server" TabIndex="2" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    OnSelectedIndexChanged="cmbCustomer_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblOffice" runat="server" Text="Office" SkinID="RequiredField"></asp:Label>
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
                                <asp:Label ID="lblNoOfQuantity" runat="server" Text="No. of Quantity" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtNoOfQuantity" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="5" MaxLength="3" NumberFormat-DecimalDigits="0" MinValue="1">
                                </telerik:RadNumericTextBox>
                            </td>

                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Last Rx No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtStartNo" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="6" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfStartNo" runat="server" />
                                <asp:HiddenField ID="hdfLastNo" runat="server" />
                            </td>
                            <td>
                                <asp:Button ID="btnGetDashboardDetails" runat="server" CssClass="btn_TurGreen" Text="Get Dashboard Details"
                                    TabIndex="7" OnClick="btnGetDashboardDetails_Click" ValidationGroup="GetDashboardValidation" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label4" runat="server" Text="Case Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">

                <asp:Panel ID="pnlSupplyDetailsInfo" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>
                                <asp:Label ID="lblAWBNo" runat="server" Font-Bold="true" Text="AWB No."></asp:Label>
                                <telerik:RadTextBox ID="txtBxAWBNo" runat="server" SkinID="Pages_Text_Withoutwidth" Width="100px" AutoCompleteType="Disabled" AutoPostBack="true"
                                    TabIndex="5" OnTextChanged="txtBxAWBNo_TextChanged">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="Label5" Visible="true" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="Dashboard"></asp:Label>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>

                                <br />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdAWB" runat="server" SkinID="Pages_Grid_Without_Height" Height="360px"
                                    OnPreRender="grdAWB_PreRender" OnNeedDataSource="grdAWB_NeedDataSource"
                                    OnItemDataBound="grdAWB_ItemDataBound" OnItemCommand="grdAWB_ItemCommand" OnItemCreated="grdAWB_ItemCreated">
                                    <MasterTableView CommandItemDisplay="None">
                                        <CommandItemTemplate>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdAWB)" TabIndex="6">
                                            </asp:LinkButton>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>

                                            <telerik:GridNumericColumn DataField="SupplyDetailID" UniqueName="SupplyDetailID" HeaderText="SupplyDetailID" HeaderStyle-Width="150px"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.Int32" NumericType="Number" Visible="false" />

                                            <telerik:GridNumericColumn DataField="CourierID" UniqueName="CourierID#" Visible="false"
                                                NumericType="Number" />

                                            <telerik:GridBoundColumn DataField="CourierCode" UniqueName="CourierCode@" HeaderText="Courier"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Courier" UniqueName="Courier$" HeaderText="Courier"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="BarcodeNo" UniqueName="BarcodeNo" HeaderStyle-Font-Bold="true"
                                                HeaderText="AWB No" HeaderStyle-Width="90px" ItemStyle-VerticalAlign="Middle" DataType="System.string" />

                                            <%--<telerik:GridBoundColumn DataField="IsUsed" UniqueName="IsUsed" HeaderText="Is Used" 
                                            HeaderStyle-Width="100px" Visible="false" ItemStyle-VerticalAlign="Middle" DataType="System.string"/>--%>

                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                HeaderStyle-Width="100px" ReadOnly="true" DataType="System.String" Visible="true" />

                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                HeaderStyle-Width="150px" ReadOnly="true" DataType="System.DateTime" Visible="true" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                            <td>
                                <telerik:RadGrid ID="grdSupplyDetails" runat="server" SkinID="Pages_Grid_ForExport_AutoColumn"
                                    GridLines="Both" HeaderStyle-Wrap="true" TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                                    AutoGenerateColumns="false" AllowSorting="false" AllowPaging="false" ShowFooter="false" ExportSettings-ExportOnlyData="true"
                                    ExportSettings-IgnorePaging="true" Width="100%" ClientSettings-Scrolling-AllowScroll="true" OnPreRender="grdSupplyDetails_PreRender"
                                    AllowMultiRowEdit="true" Height="360px" Skin="Simple" OnNeedDataSource="grdSupplyDetails_NeedDataSource" OnItemDataBound="grdSupplyDetails_ItemDataBound"
                                    OnExcelExportCellFormatting="grdSupplyDetails_ExcelExportCellFormatting">

                                    <MasterTableView CommandItemDisplay="None" TableLayout="Auto" Width="100%">
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="SupplyType" UniqueName="SupplyType" HeaderText="Type"
                                                HeaderStyle-Width="5px" ReadOnly="true" Visible="true"
                                                DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Width="25px" ReadOnly="true" Visible="true"
                                                DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Office" UniqueName="Office" HeaderText="Office"
                                                HeaderStyle-Width="25px" ReadOnly="true" Visible="true"
                                                DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor"
                                                HeaderStyle-Width="10px" ReadOnly="true" Visible="true"
                                                DataType="System.String" />

                                            <telerik:GridTemplateColumn DataField="NoofQuantity" UniqueName="NoofQuantity" HeaderText="No. of Qty."
                                                HeaderStyle-Width="10px" ReadOnly="true" Visible="true"
                                                DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnQuantity" runat="server" Text='<%# Eval("NoofQuantity", "{0:n}") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnQunatity_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                             <telerik:GridBoundColumn DataField="LastPrintDate" UniqueName="LastPrintDate" HeaderText="Last Print Date"
                                                HeaderStyle-Width="20px" ReadOnly="true"   DataFormatString="{0:dd-MM-yyyy}" 
                                                DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                                            <telerik:GridBoundColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID"
                                                HeaderStyle-Width="10px" ReadOnly="true" Visible="false"
                                                DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                                            <telerik:GridBoundColumn DataField="OfficeID" UniqueName="OfficeID" HeaderText="OfficeID"
                                                HeaderStyle-Width="10px" ReadOnly="true" Visible="false"
                                                DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                                            <telerik:GridBoundColumn DataField="DoctorID" UniqueName="DoctorID"
                                                HeaderStyle-Width="10px" ReadOnly="true" Visible="false"
                                                DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings
                                        AllowKeyboardNavigation="true">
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
                </asp:Panel>
            </div>
        </div>
        <telerik:RadToolTip ID="tltpBarcode" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="150px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text="BARCODE DETAILS : "></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdBarcode" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true">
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
                        <asp:Button ID="btnSave" runat="server" Text="Save & Print" CssClass="Operation_Button" Width="90px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="52" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="54" />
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
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="GetDashboardValidation"
                                SkinID="DentaSoft_vSummary" />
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
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvSupplyTypeForGetDash" runat="server" ControlToValidate="CmbSupplyType"
                Display="None" ErrorMessage="Please select Supply Type." SetFocusOnError="True" ValidationGroup="GetDashboardValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSupplyType" runat="server" ControlToValidate="CmbSupplyType"
                Display="None" ErrorMessage="Please select Supply Type." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomer" runat="server" ControlToValidate="cmbCustomer"
                Display="None" ErrorMessage="Please Select Customer." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOffice" runat="server" ControlToValidate="cmbOffice"
                Display="None" ErrorMessage="Please select Office." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvQuantity" runat="server" ControlToValidate="txtNoOfQuantity"
                ValidationGroup="SavingValidation" Display="None" ErrorMessage="Please Provide Quantity." SetFocusOnError="True"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
