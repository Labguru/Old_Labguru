<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Finance_Transaction_Report.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_Finance_Transaction_Report" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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

            function requestStart(sender, args) {
                if (args.get_eventTarget().indexOf("DownloadPDF") > 0)
                    args.set_enableAjax(false);
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnGetDetail") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_LinkReport(varItem, varItemID, varFromDate, varToDate, OUID, varFlag) {
                var oWnd = radopen("../Reports/pg_mm_mItemReport_Link.aspx?Item=" + varItem + "&ItemID=" + varItemID + "&From=" + varFromDate + "&To=" + varToDate + "&OUID=" + OUID + "&Flag=" + varFlag, "RadWindow1");
                oWnd.Center();
            }
        </script>
    </telerik:RadScriptBlock>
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdFinanceReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdFinanceReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optCustomRange">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSupppler">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbTransactionType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBankCashCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnBankCashCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReceiptRoute">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbReceiptRoute" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="cmbReceiptMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnBankCashCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReceiptMode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbReceiptRoute" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbReceiptMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnBankCashCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td align="left">
                    <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Pages_Combo_WithoutWidth"
                        Width="180PX">
                    </telerik:RadComboBox>
                </td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="REGISTER" SkinID="ScreenInformation"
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
                <asp:Panel ID="PnlSearchCriteria" runat="server">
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

                            <td id="a" runat="server"  >
                                <asp:Label ID="lblType" runat="server" Text="Type"  ></asp:Label>
                            </td>
                            <td  id="b" runat="server" >
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbType" runat="server" TabIndex="1"
                                    OnSelectedIndexChanged="cmbType_SelectedIndexChanged" AutoPostBack="true" >
                                    <Items>
                                        <telerik:RadComboBoxItem Value="1" Text="Payable Management" Selected="true" />
                                        <telerik:RadComboBoxItem Value="2" Text="Receivable Management" />
                                        <telerik:RadComboBoxItem Value="3" Text="Other" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblTransitonType" runat="server" Text="Report Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbTransactionType" runat="server" TabIndex="1" DropDownWidth="240px"
                                    OnSelectedIndexChanged="cmbTransactionType_SelectedIndexChanged" AutoPostBack="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                        <telerik:RadComboBoxItem Value="12018" Text="Supplier Advance Payment" />
                                        <telerik:RadComboBoxItem Value="12102" Text="Supplier Direct Invoice - Summary IB" />
                                        <telerik:RadComboBoxItem Value="121021" Text="Supplier Direct Invoice - Consolidated IB" />
                                        <telerik:RadComboBoxItem Value="12103" Text="Supplier Direct Invoice - Summary NIB" />
                                        <telerik:RadComboBoxItem Value="121031" Text="Supplier Direct Invoice - Consolidated NIB" />
                                        <telerik:RadComboBoxItem Value="12009" Text="Supplier Order Invoice - Summary" />
                                        <telerik:RadComboBoxItem Value="120091" Text="Supplier Order Invoice - Consolidated" />
                                        <telerik:RadComboBoxItem Value="12002" Text="Supplier Debit Note" />
                                        <telerik:RadComboBoxItem Value="120021" Text="Supplier Credit Note" />
                                        <telerik:RadComboBoxItem Value="12175" Text="Supplier Debit Note WithOut Invoice" />
                                        <telerik:RadComboBoxItem Value="121751" Text="Supplier Credit Note WithOut Invoice" />
                                        <telerik:RadComboBoxItem Value="12003" Text="Supplier Adjustment Voucher" />
                                        <telerik:RadComboBoxItem Value="12015" Text="Sundry Payments" />
                                        <telerik:RadComboBoxItem Value="12084" Text="Invoice Payment" />
                                        <telerik:RadComboBoxItem Value="12023" Text="Customer Advance Receipt" />
                                        <telerik:RadComboBoxItem Value="12025" Text="Customer Debit Note" />
                                        <telerik:RadComboBoxItem Value="120251" Text="Customer Credit Note" />
                                        <telerik:RadComboBoxItem Value="12173" Text="Customer Credit Note WithOut Invoice" />
                                        <telerik:RadComboBoxItem Value="121731" Text="Customer Debit Note WithOut Invoice" />
                                        <telerik:RadComboBoxItem Value="12022" Text="Customer Adjustment Voucher" />
                                        <telerik:RadComboBoxItem Value="12031" Text="Sundry Receipt" />
                                        <telerik:RadComboBoxItem Value="12136" Text="Invoice Receipt" />
                                        <telerik:RadComboBoxItem Value="5172" Text="Direct Sale - Consolidated" />
                                        <telerik:RadComboBoxItem Value="51721" Text="Direct Sale - Summary" />
                                        <telerik:RadComboBoxItem Value="12013" Text="Customer Direct Invoice Summary IB" />
                                        <telerik:RadComboBoxItem Value="12014" Text="Customer Direct Invoice NIB" />
                                        <telerik:RadComboBoxItem Value="1028" Text="Voucher - Summary " />
                                        <telerik:RadComboBoxItem Value="10281" Text="Voucher - Consolidated" />
                                        <telerik:RadComboBoxItem Value="12079" Text="Contra" />
                                        <telerik:RadComboBoxItem Value="12114" Text="Bank Reconciliation" />
                                        <telerik:RadComboBoxItem Value="12228" Text="Customer Credit Note / Sale Return" />
                                        <telerik:RadComboBoxItem Value="122281" Text="Customer Credit Note / Sale Return" />                                        
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDeliveryBoyEMP" runat="server" Text="Employee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtEmployeeCode" runat="server"
                                    OnTextChanged="txtEmployeeCode_TextChanged" AutoPostBack="true" TabIndex="2"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDeliveryBoyEMP" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnDeliveryBoyEMP_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfEmplyeeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCustomerCode" runat="server" AutoPostBack="true"
                                    OnTextChanged="txtCustomerCode_TextChanged" TabIndex="3">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgCustomerCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgCustomerCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSupplierCode" runat="server" Text="Supplier"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtSupplierCode" runat="server" AutoPostBack="true"
                                    OnTextChanged="txtSupplierCode_TextChanged" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgSupplierCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgSupplierCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSupplierDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfsupplierID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbStatus" runat="server" TabIndex="5">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReceiptRoute" runat="server" Text="Receipt Route"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbReceiptRoute" runat="server" SkinID="Pages_Combo_WithoutWidth" AutoPostBack="True"
                                    OnSelectedIndexChanged="cmbReceiptRoute_SelectedIndexChanged" TabIndex="6">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblReceiptMode" runat="server" Text="Receipt Mode"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbReceiptMode" runat="server" SkinID="Pages_Combo_WithoutWidth" AutoPostBack="true" TabIndex="7">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblBankCash" runat="server" Text="Bank / Cash "></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtBankCashCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtBankCashCode_TextChanged" TabIndex="8"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnBankCashCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnBankCashCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtBankCashDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfBankID" runat="server" />
                                <asp:HiddenField ID="hdfCashID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TextAlign="Right" TabIndex="9" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDuration" runat="server"
                                    OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true"
                                    TabIndex="10">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="From" OnCheckedChanged="optCustomRange_CheckedChanged"
                                    TextAlign="Right" TabIndex="11" />
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="12">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="13">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                
                            </td>
                            <td >
                                
                                
                            </td>
                        </tr>
                        <tr>
                
                            <td>
                                 <asp:CheckBox ID="chkExport" runat="server" Text="Export Directly" TabIndex="14"/>
                            </td>
                            <td >
                                <asp:CheckBox ID="chkIncludeShippingGST" runat="server" Text="Include Shipping GST" TabIndex="14"/>
                                
                            </td>
                            <td>
                                
                            </td>
                            <td >
                                
                                
                            </td>
                            <td>
                                
                            </td>
                            <td >
                                
                                
                            </td>
                            
                            <td>
                                 <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="15" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />
                    <telerik:RadGrid ID="grdFinanceReport" runat="server" HeaderStyle-Width="150px"
                        Skin="Simple" AllowMultiRowEdit="true" Height="455px" AutoGenerateColumns="true" 
                        OnNeedDataSource="grdFinanceReport_NeedDataSource" TabIndex="-1" GridLines="Both" OnItemCommand="grdFinanceReport_ItemCommand"
                        SkinID="Pages_Grid_Without_Height_Export"  OnItemCreated="grdFinanceReport_ItemCreated"
                        AllowPaging="true" PageSize="12" OnPageIndexChanged="grdFinanceReport_PageIndexChanged"
                        ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true"  ExportSettings-IgnorePaging="true">
                        <ExportSettings>
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                     runat="server"/>
                            </CommandItemTemplate>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Print" TabIndex="11"
                            Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="15" Visible="true" OnClick="btnClear_Click" />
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
