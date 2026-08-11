<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_TProcessIncentiveTransfer.aspx.cs" Inherits="DentaSoft.HR1.pg_hr_TProcessIncentiveTransfer"
    Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../Scripts/Script.js" type="text/javascript"></script>
    <script src="../Scripts/Script_New.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript">
            function gridRequestStart() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


            function Open_TEmployeePaymentReceipt(varProcessNo) {
                var oWnd = GetRadWindow().get_windowManager().open("Incentive/pg_HR_TIncentivePayment.aspx?TransactionNumber=" + varProcessNo, "rdWinLinkPage1");
                ClientShow(oWnd);
            }
        </script>
    </telerik:RadScriptBlock>
    <style type="text/css">
        
    </style>
</head>
<body>
    <form id="frmTProcessSalaryTranfer" runat="server" defaultbutton="btnrdwinClose">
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

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessSalaryTranfer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProcessSalaryTranfer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessSalaryTranfer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbMonth">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessSalaryTranfer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessSalaryTranfer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbParentIncentiveType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbIncentiveType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <%--start--%>
                <td>&nbsp;
                    <asp:Label ID="lblMonth" runat="server" Text="Month" Style="color: White; font-family: Tahoma;" Visible="false"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox SkinID="HR_Combo" ID="cmbMonth" runat="server" TabIndex="1" Visible="false"
                        HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbMonth_SelectedIndexChanged">
                        <ItemTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chkSelectMonth" runat="server" AutoPostBack="false" Text='<%# Eval("Name")%>' />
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

                <%-- end--%>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PROCESS INCENTIVE TRANSFER" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Search Criteria" SkinID="SectionHeaderLabel" Visible="false"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlSearchCriteria" runat="server">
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
                                <asp:Label ID="lblParent" runat="server" Text="Parent type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbParentIncentiveType" DropDownWidth="250px" runat="server" SkinID="HR_Combo" AutoPostBack="true" TabIndex="1" OnSelectedIndexChanged="cmbParentIncentiveType_SelectedIndexChanged">
                                </telerik:RadComboBox>

                            </td>

                            <td>
                                <asp:Label ID="lblIncentiveTemplateType" runat="server" Text="Incentive type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbIncentiveType" runat="server" SkinID="HR_Combo" TabIndex="1" DropDownWidth="250px">
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td class="calendar">

                                <telerik:RadDatePicker SkinID="HR_DTP" ID="DtpFromDate" runat="server" TabIndex="10" OnSelectedDateChanged="DtpFromDate_SelectedDateChanged">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td class="calendar">
                                <telerik:RadDatePicker SkinID="HR_DTP" ID="DtpToDate" runat="server" TabIndex="11" OnSelectedDateChanged="DtpToDate_SelectedDateChanged">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>

                        <tr>



                            <td style="padding-right: 3%;" align="right">
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" CssClass="btn_Blue"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetail_Click" autopostback="True"
                                    CommandName="GetDetail" TabIndex="26" />
                            </td>
                            <td style="display: none;">
                                <asp:Label ID="Label1" runat="server" Text="Month" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadComboBox SkinID="HR_Combo" ID="RadComboBox1" runat="server" TabIndex="9"
                                    HighlightTemplatedItems="true">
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
                            <telerik:RadGrid ID="grdProcessSalaryTranfer" runat="server" SkinID="HR_Grid_Without_Height"
                                OnPreRender="grdProcessSalaryTranfer_PreRender" OnNeedDataSource="grdProcessSalaryTranfer_NeedDataSource"
                                OnItemCreated="grdProcessSalaryTranfer_ItemCreated" OnItemDataBound="grdProcessSalaryTranfer_ItemDataBound"
                                OnItemCommand="grdProcessSalaryTranfer_ItemCommand" Height="400px" EnableAJAX="false" ShowFooter="true">

                                <MasterTableView TableLayout="Fixed" HeaderStyle-HorizontalAlign="Center" CommandItemDisplay="None">

                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>

                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" Visible="false">
                                        </telerik:GridButtonColumn>

                                        <%-- <telerik:GridBoundColumn DataField="Category" UniqueName="Category" HeaderText="Category"
                                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>--%>

                                        <telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="Process No." DataField="AccountEffect"
                                            UniqueName="AccountEffect" DataType="System.String" ItemStyle-HorizontalAlign="Center">
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="AccountEffect" runat="server" ForeColor="Blue" Text='<%# Eval("ProcessNo")%>'
                                                    OnClick="AccountEffect_Click"></asp:LinkButton>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="AccountEffect" runat="server" ForeColor="Blue" Text='<%# Eval("ProcessNo")%>' Visible="false"></asp:Label>
                                                <asp:LinkButton ID="LinkButton2" runat="server" ForeColor="Blue" Text='<%# Eval("ProcessNo")%>' ToolTip='Click to view Transaction On Page'
                                                    OnClick="lnkbtnTEmployeePaymentReceipt_Click">"></asp:LinkButton>
                                                <asp:HiddenField ID="HiddenField2" Value='<%# Eval("ProcessNo") %>' runat="server" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="Account Effect" DataField="ProcessNo"
                                            UniqueName="ProcessNo" DataType="System.String" ItemStyle-HorizontalAlign="Center">
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="ProcessNo" runat="server" ForeColor="Blue" Text='<%# Eval("ProcessNo")%>' ToolTip='Click to view Account Effect'
                                                    OnClick="AccountEffect_Click"></asp:LinkButton>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="ProcessNo" runat="server" ForeColor="Blue" Text='<%# Eval("ProcessNo")%>' Visible="false"></asp:Label>
                                                <asp:LinkButton ID="LinkButton1" runat="server" ForeColor="Blue" Text='<%# Eval("ProcessNo")%>' ToolTip='Click to view Account Effect'
                                                    OnClick="AccountEffect_Click"></asp:LinkButton>
                                                <asp:HiddenField ID="HiddenField1" Value='<%# Eval("ProcessNo") %>' runat="server" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>







                                        <telerik:GridNumericColumn DataField="EmployeeIncentivePaymentID" UniqueName="EmployeeIncentivePaymentID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />

                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />




                                        <telerik:GridDateTimeColumn DataField="ProcessDate" UniqueName="ProcessDate" HeaderText="Process Date"
                                            DataFormatString="{0:dd-MM-yyyy}" Visible="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month"
                                            HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridNumericColumn DataField="Year" UniqueName="Year" HeaderText="Year"
                                            DataType="System.Int32" HeaderStyle-Width="50px" NumericType="Number"
                                            ReadOnly="true" />

                                        <telerik:GridBoundColumn DataField="Bank" UniqueName="Bank" HeaderText="Bank"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="PaymentReceipt" UniqueName="PaymentReceipt" HeaderText="Bank/Cash"
                                            HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="PaymentReceiptMode" UniqueName="PaymentReceiptMode" HeaderText="Payment Mode"
                                            HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                                            HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Decimal" Aggregate="sum" FooterText="Total Amount : " FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:.'.00'}" />

                                        <telerik:GridBoundColumn DataField="InstrumentNumber" UniqueName="InstrumentNumber" HeaderText="Instrument Number"
                                            HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>


                                        <telerik:GridDateTimeColumn DataField="InstrumentDate" UniqueName="InstrumentDate" HeaderText="Instrument Date"
                                            DataFormatString="{0:dd-MM-yyyy}" Visible="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridDateTimeColumn DataField="TransferDate" UniqueName="TransferDate#"
                                            HeaderText="Transfer Date" HeaderStyle-Width="130px" DataType="System.DateTime"
                                            DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" />

                                        <telerik:GridBoundColumn DataField="Remarks" UniqueName="Remarks" HeaderText="Remarks"
                                            HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="ActualTransfer" UniqueName="ActualTransfer" HeaderText="ActualTransfer"
                                            ReadOnly="true" DataType="System.Boolean" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />




                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>

        <telerik:RadToolTip ID="tltpAccountEffect" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="400px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label6" runat="server" Text="Account Transaction Effect:" Style="font-weight: bold; color: #5c155c; text-decoration: underline; padding-left: 34em"></asp:Label>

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
                    <td colspan="8">
                        <telerik:RadGrid ID="grdAccountEffect" runat="server" AutoGenerateColumns="false" SkinID="HR_Grid_Without_Height_AutoResizeFalse"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Account Effect">
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Type" UniqueName="Type" HeaderText="Type" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="RefDocNumber" UniqueName="RefDocNumber" HeaderText="Transaction No." ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Account Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Account" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TransactionExchangeRate" UniqueName="TransactionExchangeRate" HeaderText="Exchange Rate"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Debit/Credit" UniqueName="Debit/Credit" HeaderText="Debit/Credit"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="LocalAmount" UniqueName="LocalAmount" HeaderText="Amount in Local "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>

                </tr>
                <tr>

                    <td colspan="2">
                        <asp:Label ID="Label12" runat="server" Text="Total Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdTotalDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label13" runat="server" Text="Total Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdTotalCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                </tr>
                <tr>

                    <td colspan="8">
                        <hr />
                        <asp:Label ID="Label14" runat="server" Text="Cost Center Effect:" Style="font-weight: bold; color: #5c155c; text-decoration: underline; padding-left: 34em"></asp:Label>
                        <br />
                        <br />
                        <telerik:RadGrid ID="grdCostCenterEffect" runat="server" AutoGenerateColumns="false" SkinID="HR_Grid_Without_Height_AutoResizeFalse"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Account Effect">
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Cost Center" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount" HeaderText="Account" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TransactionExchangeRate" UniqueName="TransactionExchangeRate" HeaderText="Exchange Rate"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Debit/Credit" UniqueName="Debit/Credit" HeaderText="Debit/Credit"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="LocalAmount" UniqueName="LocalAmount" HeaderText="Amount in Local "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>

                    <td colspan="2">
                        <asp:Label ID="Label15" runat="server" Text="Total Cost Center Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdCostCenterDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label17" runat="server" Text="Total Cost Center Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdCostCenterCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>

                </tr>
                <tr>
                    <td colspan="8">
                        <hr />
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">

                    <asp:Panel ID="pnlNavigationButton" runat="server">
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" TabIndex="6" />

                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">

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
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />

    </form>

</body>
</html>
