<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TBulkInvoice.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TBulkInvoice" Theme="DentaSoftSkin"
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
            function centerLoadingPanel(grid, eventArgs) {

                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function  Confirmation() {
                return confirm("This Action with Directly create Invoice as per current search Criteria.Are you sure you want to continue?");
            }
            function CheckAll() {
                $(document).ready(function () {
                    $('#cmbShowMultipalCity_i0_chkShowMultipalCity').click(function (event) {
                        if (this.checked) {
                            $('#cmbShowMultipalCity_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbShowMultipalCity_DropDown input').removeAttr("checked");
                        }
                    });



                });
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmBulkInvoice" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                 <telerik:AjaxSetting AjaxControlID="tltpFinanceChargeDetail">
                    <UpdatedControls>
                        <%--<telerik:AjaxUpdatedControl ControlID="grdFCCustomerInformation" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="tltpFinanceChargeDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="grdFCCustomerInformation">
                    <UpdatedControls>    
                        <telerik:AjaxUpdatedControl ControlID="grdFCCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpFinanceChargeDetail" UpdatePanelRenderMode="Inline" />
                      
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBulkinvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnProcess_New" UpdatePanelRenderMode="Inline"/> 
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailFC" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnProcess">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBulkinvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetailFC">
                    <UpdatedControls>
                      <telerik:AjaxUpdatedControl ControlID="tltpFinanceChargeDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveCDI">
                    <UpdatedControls>
                      <telerik:AjaxUpdatedControl ControlID="btnSaveCDI" UpdatePanelRenderMode="Inline" />
                      <telerik:AjaxUpdatedControl ControlID="tltpFinanceChargeDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                 <telerik:AjaxSetting AjaxControlID="btnProcess_New">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBulkinvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerAreacode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerAreaID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreacode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreadescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerAreacode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerAreaID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreacode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreadescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtInvoiceNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBulkinvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdbulkInvoice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSelect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdbulkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetInvalidJobEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpInvoiceDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBulkinvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdAddressInformation_New">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAddressInformation_New" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffic1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="BULK INVOICE"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlBulkinvoice" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD2"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Organization unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Withoutwidth" ID="txtOrganizationUnitCode"
                                    runat="server" Width="72%" TabIndex="1" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode__TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnitCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnitCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    Width="88%" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbNumberingType" runat="server" HighlightTemplatedItems="true"
                                    Visible="false">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                        Visible="false"></asp:Label>
                                                    <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblInvoiceNo" runat="server" Text="Last Trans no." SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtInvoiceprifx" runat="server" SkinID="Pages_Text_Withoutwidth"
                                    AutoCompleteType="Disabled" Width="21%" TabIndex="2" Visible="false">
                                </telerik:RadTextBox>
                                <telerik:RadNumericTextBox ID="txtInvoice" runat="server" SkinID="Pages_Tiny_TextBox"
                                    NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="" TabIndex="3" Visible="false">
                                </telerik:RadNumericTextBox>
                                <telerik:RadTextBox ID="txtInvoicesfix" runat="server" SkinID="Pages_Text_Withoutwidth"
                                    AutoCompleteType="Disabled" Width="21%" TabIndex="4" Visible="false">
                                </telerik:RadTextBox>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTransactionnumber" runat="server"
                                    ReadOnly="true" AutoCompleteType="Disabled" TabIndex="6">
                                </telerik:RadTextBox>
                            </td>
                            <%-- <asp:RequiredFieldValidator ID="rqftxtnumber" runat="server" ControlToValidate="txtInvoice"
                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
                        </asp:RequiredFieldValidator>--%>
                            <td>
                                <asp:Label ID="lblInvoiceDate" runat="server" Text="Transaction date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpInvoiceDate" runat="server" TabIndex="1"
                                    AutoPostBack="true" OnSelectedDateChanged="dtpInvoiceDate_SelectedDateChanged">
                                </telerik:RadDatePicker>
                                <%--<asp:RequiredFieldValidator ID="rqfvdtpInvoiceDate" runat="server" ControlToValidate="dtpInvoiceDate"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>--%>
                            </td>
                            
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Entry Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEntryDate" runat="server" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIsPatientwise" runat="server" Text="Generate Invoice Patient-wise"
                                    TabIndex="3" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader3" runat="server" Text="Search Criteria" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlsearchcriteria" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD2"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblParentCustomer" runat="server" Text="Parent Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbParentCustomer" runat="server" TabIndex="1" HighlightTemplatedItems="true" MarkFirstMatch="true" DropDownWidth="400px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerArea" runat="server" Text="Cust. area"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth"
                                    ID="txtCustomerAreacode" Width="73%" OnTextChanged="txtCustomerAreacode_TextChanged"
                                    runat="server" AutoPostBack="true" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerAreacode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerAreacode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    Width="88%" ID="txtCustomerAreadescription" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerAreaID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Withoutwidth" ID="txtCustomerCode" runat="server"
                                    AutoPostBack="True" AutoCompleteType="Disabled" OnTextChanged="txtCustomerCode_TextChanged" Width="73%"
                                    TabIndex="3">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerCode_Click" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" ID="txtCustomerDescription" Width="88%"
                                    runat="server">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                 <asp:Button ID="btnGetDetailFC" runat="server" Text="Get Detail(FC)" CssClass="btn_TurGreen"
                                    Width="100px" CommandName="Save" OnClick="btnGetDetailFC_Click"  />
                                <%--OnClick="btnSaveCDI_Click"--%>
                                <asp:Button ID="btnGetInvalidJobEntry" runat="server" Text="Get Invalid JobEntry"
                                    OnClick="btnGetInvalidJobEntry_Click" Width="130px" TabIndex="6" CssClass="btn_TurGreen"></asp:Button>
                               
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="City"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbShowMultipalCity" SkinID="Pages_Combo_WithoutWidth" Width="200px" runat="server" Height="190px" TabIndex="9" HighlightTemplatedItems="true" MarkFirstMatch="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkShowMultipalCity" runat="server" Text='<%# Eval("City_Name")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblShowMultipaleCityID" runat="server" Text='<%# Eval("CityID")%>' Visible="false"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td style="display: block;">
                                <asp:CheckBox ID="chkIs3Shape" runat="server" Text="Is 3Shape "
                                    TabIndex="10" />
                            
                                
                            </td>
                            <td>
                                <asp:CheckBox ID="chkExludePendingCase" runat="server" Text="Excluded Pending Cases "
                                    TabIndex="10" />                                
                            </td>
                            <td>
                                 <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" TabIndex="7"
                                    ValidationGroup="SavingValidationDetail" CommandName="GetDetail" OnClick="btnGetDetail_Click" CssClass="btn_TurGreen" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Detail Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td colspan="2">
                            <telerik:RadGrid ID="grdbulkInvoice" runat="server" SkinID="Pages_Grid_NoAddRow"
                                GridLines="None" AllowMultiRowEdit="true" OnItemDataBound="grdbulkInvoice_ItemDataBound"
                                OnItemCreated="grdbulkInvoice_ItemCreated" OnGroupsChanging="grdbulkInvoice_GroupsChanging"
                                Height="230px" OnPreRender="grdbulkInvoice_PreRender" TabIndex="8">
                                <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                    GroupLoadMode="Client" CommandItemDisplay="None">
                                    <GroupByExpressions>
                                        <telerik:GridGroupByExpression>
                                            <SelectFields>
                                                <telerik:GridGroupByField FieldName="CustomerCode" HeaderText="Customer Code" HeaderValueSeparator=" : "
                                                    FormatString="<strong>{0}</strong>" />
                                                <telerik:GridGroupByField FieldName="CustomerBranchCode" HeaderText="Office Code"
                                                    HeaderValueSeparator=" : " FormatString="<strong>{0}</strong>" />
                                            </SelectFields>
                                            <GroupByFields>
                                                <telerik:GridGroupByField FieldName="CustomerBranchCode" />
                                            </GroupByFields>
                                        </telerik:GridGroupByExpression>
                                    </GroupByExpressions>
                                    <Columns>
                                        <telerik:GridCheckBoxColumn DataField="Select" UniqueName="Select" HeaderStyle-Width="50px"
                                            ItemStyle-HorizontalAlign="Center" DataType="System.Boolean" />
                                        <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="Impression No"
                                            HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <%--<telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                 
                                    <telerik:GridBoundColumn DataField="JobEntryReferenceEntryNo" UniqueName="JobEntryReferenceEntryNo"
                                        HeaderText="Alternate Job No." HeaderStyle-Width="150px" DataType="System.String"
                                        ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                        HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="ReferenceCustomerID" UniqueName="ReferenceCustomerID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="ReferenceCustomer" UniqueName="ReferenceCustomer"
                                        HeaderText="Reference Customer" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                        HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Tooth" UniqueName="Tooth" HeaderText="Tooth"
                                        HeaderStyle-Width="250px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        Visible="true" ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="Unit" HeaderText="Unit" DataType="System.Decimal"
                                        HeaderStyle-Width="75px" NumericType="Number" ReadOnly="true" ItemStyle-HorizontalAlign="Right" />
                                    <telerik:GridNumericColumn DataField="UnitRate" HeaderText="Unit Price" DataType="System.Decimal"
                                        HeaderStyle-Width="75px" NumericType="Number" ItemStyle-HorizontalAlign="Right"
                                        ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="Weight" UniqueName="Weight" HeaderText="Weight"
                                        DataType="System.Decimal" HeaderStyle-Width="75px" NumericType="Number" ItemStyle-HorizontalAlign="Right"
                                        ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="AlloyRate" HeaderText="Alloy Rate" DataType="System.Decimal"
                                        HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true"
                                        ItemStyle-HorizontalAlign="Right" />
                                    <telerik:GridNumericColumn DataField="TotalPrice" HeaderText="Total Price" DataType="System.Decimal"
                                        HeaderStyle-Width="100px" NumericType="Number" ItemStyle-HorizontalAlign="Right"
                                        ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="CustomerBranchID" UniqueName="CustomerBranchID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        DataType="System.String" HeaderStyle-Width="500px" Visible="false" />--%>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                        <telerik:RadToolTip ID="tltpDataOffice1" Position="TopCenter" Animation="Resize" runat="server"
                            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="400px"
                            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                            <asp:Label ID="Label2" runat="server" Text="Invalid JobEntry Information" Style="font-weight: bold; color: blue;"></asp:Label>
                            <telerik:RadGrid ID="grdAddressInformation_New" runat="server"
                                HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                SkinID="Pages_Grid_Without_Height_Export"
                                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true">
                                <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="InvalidJobEntry">
                                    <Excel FileExtension="xls" />
                                    <Pdf PageTitle="Report" Title="Report" />
                                </ExportSettings>
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                            runat="server" />
                                    </CommandItemTemplate>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </telerik:RadToolTip>

                        

                        <td>
                            <telerik:RadGrid ID="grdCustomerInformation" runat="server" SkinID="Pages_Grid_NoAddRow"
                                GridLines="None" AllowMultiRowEdit="true" Height="230px" OnPreRender="grdCustomerInformation_PreRender" TabIndex="9">
                                <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" CommandItemDisplay="None">
                                    <Columns>
                                        <telerik:GridCheckBoxColumn DataField="Select" UniqueName="Select" HeaderText="Select"
                                            HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" DataType="System.Boolean" />
                                        <telerik:GridNumericColumn DataField="ReferenceCustomerID" UniqueName="ReferenceCustomerID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="ReferenceCustomerCode" UniqueName="ReferenceCustomerCode"
                                            HeaderText="Code" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="ReferenceCustomer" UniqueName="ReferenceCustomer"
                                            HeaderText="Customer" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                        
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <telerik:RadToolTip ID="tltpFinanceChargeDetail" Position="TopCenter" Animation="Resize" runat="server"
                            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="400px"
                            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">

                            <asp:Label ID="Label5" runat="server" Text="Finance Charge Customer Detail" Style="font-weight: bold; color: blue; text-align:center;"></asp:Label>
                            </br>

                                <telerik:RadGrid ID="grdFCCustomerInformation" runat="server" GridLines="None" AllowMultiRowEdit ="true" 
                                HeaderStyle-Wrap="true" HeaderStyle-Width="195px" OnPreRender="grdFCCustomerInformation_PreRender"
                                SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow" OnNeedDataSource="grdFCCustomerInformation_NeedDataSource">

<%--                            <telerik:RadGrid ID="grdFCCustomerInformation" runat="server"
                                HeaderStyle-Wrap="true" HeaderStyle-Width="195px" OnPreRender="grdFCCustomerInformation_PreRender"
                                SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow" OnNeedDataSource="grdFCCustomerInformation_NeedDataSource"
                                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="false">--%>
                                <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" CommandItemDisplay="None">
                                    <Columns>
                                        <telerik:GridCheckBoxColumn DataField="Select" UniqueName="Select" HeaderText="Select"
                                            HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" DataType="System.Boolean" />
                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode"
                                            HeaderText="Code" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer"
                                            HeaderText="Customer" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="PreviousBalance" UniqueName="PreviousBalance"
                                            HeaderText="Prev. Balance" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="LateFee" UniqueName="LateFee"
                                            HeaderText="Late Fee" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                            </br>
                            <asp:Button ID="btnSaveCDI" runat="server" Text="Create CDI(FC)" CssClass="btn_TurGreen"
                             Width="100px" CommandName="Save" OnClick="btnSaveCDI_Click" />
                        </telerik:RadToolTip>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <telerik:RadComboBox Skin="PagesSkin" EnableEmbeddedSkins="false" Width="25%" ID="cmbReportType"
                            runat="server" Visible="false">
                        </telerik:RadComboBox>
                       
                        <asp:Button ID="btnProcess" runat="server" Text="Process" CssClass="Operation_Button"
                            OnClick="btnProcess_Click" Width="45px" ValidationGroup="SavingValidation" CommandName="Save"
                            TabIndex="10" />
                        <asp:Button ID="btnProcess_New" Visible="false" runat="server" Text="Process New" CssClass="Operation_Button"
                            OnClick="btnProcess_New_Click" Width="75px" ValidationGroup="SavingValidation" CommandName="Save"
                            TabIndex="10" OnClientClick="if ( ! Confirmation()) return false;"  />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="11" />
                        <asp:Button ID="btnSelect" runat="server" Text="Select All" CssClass="Operation_Button"
                            TabIndex="11" OnClick="btnSelect_Click" Visible="false" />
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
                </a>
            </h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="DentaSoft_vSummary" />
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="SavingValidationDetail"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfOrg" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvdtpInvoiceDate" runat="server" ControlToValidate="dtpInvoiceDate"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvFromDate" runat="server" ControlToValidate="dtpStartingDate"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"
                ErrorMessage="Please Provide From Date">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvToDate" runat="server" ControlToValidate="dtpEndingDate"
                Display="None" ErrorMessage="Please Provide To Date" SetFocusOnError="True" ValidationGroup="SavingValidationDetail">
            </asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
