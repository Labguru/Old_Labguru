<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_TBankReconciliation_Update.aspx.cs" Inherits="DentaSoft.Account.pg_fi_acc_TBankReconciliation_Update"
    Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmAccount" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="gridRequestStart"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtInvoiceNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtInvoiceNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdGLDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text=" UPDATE BANK RECONCILIATION DETAILS" CssClass="Screen_HeaderInformation"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlReport" runat="server">
                <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_2"></td>
                        <td class="TD1_3"></td>
                        <td class="TD1_4"></td>
                        <td class="TD1_5"></td>
                        <td class="TD1_6"></td>
                        <td class="TD1_7"></td>
                        <td class="TD1_8"></td>
                        <td class="TD1_9"></td>
                        <td class="TD1_10"></td>
                        <td class="TD1_11"></td>
                        <td class="TD1_12"></td>
                        <td class="TD1_13"></td>
                        <td class="TD1_14"></td>
                        <td class="TD1_15"></td>
                        <td class="TD1_16"></td>
                    </tr>

                    <tr runat="server">
                        <td>
                            <asp:Label ID="lblInvoiceNo" runat="server" Text="Voucher No." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtInvoiceNo" TabIndex="1"
                                OnTextChanged="txtInvoiceNo_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:Panel ID="pnlGL" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />
                    <telerik:RadGrid ID="grdGLDetail" runat="server" Skin="Simple" AutoGenerateColumns="false"
                        AlternatingItemStyle-BackColor="WhiteSmoke" GridLines="Both" SkinID="Finance_Grid_Without_Height_Max_Width_NoAddRow"
                        OnPreRender="grdGLDetail_PreRender" AllowMultiRowEdit="true" Height="450px"
                        OnNeedDataSource="grdGLDetail_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                        OnPageIndexChanged="grdGLDetail_PageIndexChanged" TabIndex="22" ItemStyle-BorderStyle="Solid"
                        OnItemDataBound="grdGLDetail_ItemDataBound" HeaderStyle-BorderStyle="Solid"
                        OnItemCreated="grdGLDetail_ItemCreated"
                        ShowFooter="true" ClientSettings-Scrolling-SaveScrollPosition="false" AllowMultiRowSelection="false">
                        <ExportSettings ExportOnlyData="true">
                            <Excel Format="Html" FileExtension=".xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel" />
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridNumericColumn DataField="BankReconciliationDetailID" UniqueName="BankReconciliationDetailID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="BankReconciliationID" UniqueName="BankReconciliationID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />

                                <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="Bank" UniqueName="Bank"
                                    HeaderText="Bank" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" 
                                    ReadOnly="true" />
                                <telerik:GridDateTimeColumn DataField="bankDate" UniqueName="bankDate"
                                    HeaderText="Bank Date" HeaderStyle-Width="158px" DataType="System.DateTime"
                                    DataFormatString="{0:dd-MM-yyyy}" />
                                <telerik:GridBoundColumn DataField="RefDocSoftwareSubComponent" UniqueName="RefDocSoftwareSubComponent"
                                    HeaderText="Voucher Type" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" 
                                    ReadOnly="true" />
                                <telerik:GridNumericColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" HeaderText="TransactionType" />

                                <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo"
                                    HeaderText="Voucher No." HeaderStyle-Width="130px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />


                                <telerik:GridBoundColumn DataField="RefDocDate" UniqueName="RefDocDate" HeaderText="Voucher Date"
                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.DateTime"  DataFormatString="{0:dd-MM-yyyy}" ReadOnly="true" />

                                <telerik:GridBoundColumn DataField="RecoNo" UniqueName="RecoNo" ReadOnly="true"
                                    HeaderText="Reco No." HeaderStyle-Width="130px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />


                                <telerik:GridBoundColumn DataField="RecoDate" UniqueName="RecoDate" HeaderText="Reco Date"
                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.DateTime"  DataFormatString="{0:dd-MM-yyyy}"
                                    ReadOnly="true" />


                                <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Party"
                                    HeaderStyle-Width="250px" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                <telerik:GridBoundColumn DataField="ReceiptRoute" UniqueName="ReceiptRoute"
                                    HeaderText="Receipt Route" DataType="System.String" HeaderStyle-Width="90px" />
                                <telerik:GridBoundColumn DataField="InstrumentNumber" UniqueName="InstrumentNumber" HeaderText="Instrument No."
                                    HeaderStyle-Width="160px" DataType="System.String" ItemStyle-HorizontalAlign="Left" />

                                <telerik:GridBoundColumn DataField="InstrumentDate" UniqueName="InstrumentDate" HeaderText="Instrument Date"
                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.DateTime"  DataFormatString="{0:dd-MM-yyyy}" ReadOnly="true" />



                                <telerik:GridBoundColumn DataField="DebitAmount" UniqueName="DebitAmount" DataFormatString="{0:#####0.00}"
                                    HeaderText="Debit Amount" DataType="System.Decimal" HeaderStyle-Width="100px">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="CreditAmount" UniqueName="CreditAmount" DataFormatString="{0:#####0.00}"
                                    HeaderText="Credit Amount" DataType="System.Decimal" HeaderStyle-Width="100px">
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    DataType="System.String" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby"
                                    HeaderText="Created by" DataType="System.String" HeaderStyle-Width="100px" />

                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"
                                    HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    DataType="System.DateTime" HeaderStyle-Width="150px" 
                                    ReadOnly="true" />

                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark1"
                                    DataType="System.String" HeaderStyle-Width="250px" Visible="false" />
                                <telerik:GridBoundColumn DataField="ReferenceEntryNumber" UniqueName="ReferenceEntryNumber"
                                    HeaderText="Reference Entry No." DataType="System.String" HeaderStyle-Width="150px" Visible="false" />

                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy"
                                    HeaderText="Modify By" DataType="System.String" HeaderStyle-Width="80px" />

                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"
                                    HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    DataType="System.DateTime" HeaderStyle-Width="150px"
                                     />


                            </Columns>
                        </MasterTableView>
                        <ClientSettings EnableRowHoverStyle="true">
                            <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                            <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                        </ClientSettings>
                    </telerik:RadGrid>
                </div>
            </div>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                                TabIndex="6" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </asp:Panel>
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
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
    </form>
</body>
</html>
