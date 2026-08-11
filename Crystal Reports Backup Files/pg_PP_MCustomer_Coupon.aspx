<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_MCustomer_Coupon.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning1.pg_PP_MCustomer_Coupon" Theme="DentaSoftSkin"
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

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmAcceptFinishJobRegister" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlImpressionDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBarcodeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDiscountName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkUsePercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkCouponRequired" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartdate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEnddate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPreUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpressionInvoiceNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNoofImressions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbEvents" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountFlatCharge" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTransactionNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpressionInvoiceNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTransactionNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbTransactionNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbTransactionNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="txtTransactionDate">
                    <UpdatedControls>                    
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionDate" UpdatePanelRenderMode="Inline" />                      
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="txtAmount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpressionInvoiceNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlImpressionDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBarcodeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProductDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDiscountName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkUsePercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkCouponRequired" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartdate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEnddate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPreUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpressionInvoiceNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNoofImressions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbEvents" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountFlatCharge" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTransactionNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpression" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbEvents" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpression" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBarcodeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpressionInvoiceNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdBarcodeInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBarcodeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProductDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbModule">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlImpressionDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkUsePercentage">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblDiscountPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDiscountAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpressionInvoiceNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkIsCustomerMandatory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLastImpressionInvoiceNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBarcodeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSyncInvoice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnSyncInvoice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PRINT COUPON" SkinID="ScreenInformation"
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
                <telerik:RadTabStrip ID="rdTabSysConfig" runat="server" MultiPageID="rdMultipageSysConfig"
                    SelectedIndex="0" SkinID="Pages_RadTabStrip_Mid">
                    <Tabs>
                        <telerik:RadTab Text="Discount Coupon" Selected="true" PageViewID="pgvDiscountCoupon">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Discount Type" PageViewID="pgvDiscountType">
                        </telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="rdMultipageSysConfig" runat="server" Height="420px" Width="100%" iSkinID="Pages_MultiPage">
                    <telerik:RadPageView ID="pgvDiscountCoupon" runat="server" Selected="true">
                        <%--<asp:Panel ID="pnlImpressionDetail" runat="server">--%>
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
                                <td></td>
                                <td>
                                    <asp:Label ID="lblOu" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                        AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtOrganizationcode_TextChanged"
                                        TabIndex="1">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="~/Image/Component_Search.png"
                                        TabIndex="-1" OnClick="imgbtnOrganization_Click" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                        AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfOrganizationUnit" runat="server" />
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
                                <td>
                                    <asp:CheckBox ID="chkIsCustomerMandatory" runat="server" Text="Is Cust Mandatory"
                                        OnCheckedChanged="chkIsCustomerMandatory_CheckedChanged" AutoPostBack="true" Checked="true" />
                                </td>
                            </tr>
                            <tr id="rdNR" runat="server" visible="false">
                                <td></td>
                                <td>
                                    <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                        Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged" TextAlign="Right"
                                        TabIndex="5" />
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDuration" runat="server" OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged"
                                        AutoPostBack="true" TabIndex="6">
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                        Text="Custom range" OnCheckedChanged="optDurationOption_CheckedChanged" TextAlign="Right"
                                        TabIndex="7" />
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="PAGES_DTP" TabIndex="8">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Label ID="lblAND" runat="server" Text="And"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="PAGES_DTP" TabIndex="9">
                                    </telerik:RadDatePicker>
                                    <%--<asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpEndingDate"
                                ControlToCompare="dtpStartingDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Operator="GreaterThan"></asp:CompareValidator>--%>
                                </td>
                            </tr>
                            <tr>
                                <td></td>
                                <td>
                                    <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerCode" runat="server"
                                        SkinID="Pages_Text_Mid" AutoPostBack="True" OnTextChanged="txtCustomerCode_TextChanged"
                                        TabIndex="1">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnCustomerCode_click" TabIndex="-1" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerDescription" runat="server"
                                        SkinID="Pages_Text_ReadOnly" TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                </td>
                                <%--<td>

                                </td>--%>
                                <%--<td>
                                    <asp:Label ID="lblCustomer" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomer" runat="server" TabIndex="1" Filter="Contains" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                        OnSelectedIndexChanged="cmbCustomer_SelectedIndexChanged" AutoPostBack="true">
                                    </telerik:RadComboBox>
                                </td>--%>
                                <td>
                                    <asp:Label ID="lblLastImpressionNo" runat="server" Text="Last Generated No."></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtLastImpressionInvoiceNo" runat="server" ReadOnly="true"
                                        SkinID="Pages_Text_Mid" TabIndex="2">
                                    </telerik:RadTextBox>
                                    <telerik:RadTextBox ID="txtLastImpressionNo" runat="server" ReadOnly="true" Visible="false"
                                        SkinID="Pages_Text_Mid">
                                    </telerik:RadTextBox>
                                </td>
                                <td></td>
                            </tr>
                            <tr>
                                 <td></td>
                                 
                                <td>
                                    <asp:Label ID="lblTranNo" runat="server" Text="Transaction Number" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbTransactionNumber" runat="server" TabIndex="3"
                                        AutoPostBack="true" OnSelectedIndexChanged="cmbTransactionNumber_SelectedIndexChanged"  >
                                </telerik:RadComboBox>
                           <%--Filter="Contains"--%>
                            
                                </td>
                            
                                <td>
                                    <telerik:RadTextBox ID="txtTransactionDate" runat="server" ReadOnly="false"
                                        SkinID="Pages_Text_Mid" TabIndex="2">
                                    </telerik:RadTextBox>
                                   
                                </td>
                                <td>
                                     <telerik:RadTextBox ID="txtAmount" runat="server" ReadOnly="false" Visible="true"
                                        SkinID="Pages_Text_Mid">
                                    </telerik:RadTextBox>
                                </td>
                                 
                            </tr>
                            <tr>
                                <td></td>
                                <td>
                                    <asp:Label ID="lblNoofImressions" runat="server" Text="No. of Coupon(s) To Print" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtNoofImressions" runat="server" MinValue="1" MaxValue="5001"
                                        SkinID="Pages_Text_Mid" IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="false"
                                        NumberFormat-DecimalDigits="0" NumberFormat-AllowRounding="false" NumberFormat-GroupSeparator=""
                                        NumberFormat-DecimalSeparator=" ">
                                    </telerik:RadNumericTextBox>
                                </td>
                                <td>
                                    <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass="btn_TurGreen"
                                        ValidationGroup="SavingValidation" OnClick="btnGetDetails_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnSyncInvoice" runat="server" Text="Sync Invoice" CssClass="btn_TurGreen"
                                    OnClick="btnSyncInvoice_Click"/>
                                </td>
                            </tr>
                        </table>

                        <h3 class="trigger">
                            <a>
                                <asp:Label ID="Label1" runat="server" Text="Coupon Detail" SkinID="SectionHeaderLabel"
                                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                        <table class="PanelTable">
                            <tr>
                                <td>
                                    <telerik:RadGrid ID="grdBarcodeInformation" runat="server" Visible="true" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="300px" OnItemDataBound="grdBarcodeInformation_ItemDataBound" AutoGenerateColumns="false"
                                        OnNeedDataSource="grdBarcodeInformation_NeedDataSource" OnPreRender="grdBarcodeInformation_PreRender">
                                        <MasterTableView CommandItemDisplay="None">
                                            <Columns>
                                                <telerik:GridTemplateColumn UniqueName="Select" Visible="false" HeaderStyle-Width="10px"
                                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdBarcodeInformation_ToggleRowSelection"
                                                            AutoPostBack="True" />
                                                    </ItemTemplate>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdBarcodeInformation_ToggleSelectedState"
                                                            AutoPostBack="True" />
                                                    </HeaderTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="TransactionNo" UniqueName="TransactionNo" HeaderText="Coupon Number"
                                                    HeaderStyle-Font-Italic="true" ReadOnly="true" DataType="System.String" HeaderStyle-Width="25px"
                                                    ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridBoundColumn DataField="TransactionNo_Star" UniqueName="TransactionNo_Star"
                                                    HeaderText="TransactionNo_Star" Visible="false" ReadOnly="true" DataType="System.String"
                                                    HeaderStyle-Width="25px" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridNumericColumn DataField="ID" UniqueName="ID" HeaderText="ID" ReadOnly="true"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" HeaderStyle-Width="25px"
                                                    ItemStyle-HorizontalAlign="Left" />

                                                <telerik:GridNumericColumn DataField="CouponAmount" UniqueName="CouponAmount" HeaderText="Coupon Amount" ReadOnly="true"
                                                    Visible="true" NumericType="Number" DataType="System.Int32" HeaderStyle-Width="25px"
                                                    ItemStyle-HorizontalAlign="Left" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>

                                </td>
                                <td>
                                    <telerik:RadGrid ID="grdProductDetail" runat="server" SkinID="Pages_Grid_Without_Height"
                                        Height="280px" OnPreRender="grdProductDetail_PreRender" OnNeedDataSource="grdProductDetail_NeedDataSource"
                                        OnItemCreated="grdProductDetail_ItemCreated" OnItemDataBound="grdProductDetail_ItemDataBound"
                                        OnItemCommand="grdProductDetail_ItemCommand" TabIndex="2">
                                        <MasterTableView CommandItemDisplay="Top">
                                            <CommandItemTemplate>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                <asp:LinkButton ID="LinkButton2" runat="server" CommandName="InitInsert" Text="Add new record">
                                                </asp:LinkButton>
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
                                                <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID#"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode"
                                                    HeaderText="Product Code" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                                    DataType="System.String" />
                                                <telerik:GridBoundColumn DataField="Product" UniqueName="Product"
                                                    HeaderText="Product" HeaderStyle-Width="250px" DataType="System.String" />
                                                <telerik:GridBoundColumn DataField="Remarks" UniqueName="Remarks"
                                                    HeaderText="Remarks" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="false"
                                                    DataType="System.String" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </td>
                            </tr>
                        </table>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvDiscountType" runat="server" Selected="false">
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
                                <td>
                                    <asp:Label ID="lblDiscountName" runat="server" Text="Discount Name" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtDiscountName" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                        TabIndex="1">
                                    </telerik:RadTextBox>
                                </td>

                                <td>
                                    <asp:Label ID="lblDiscounType" runat="server" Text="Discount type"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDiscountName" runat="server" TabIndex="2">
                                        <Items>
                                            <telerik:RadComboBoxItem Value="0" Text="" />
                                            <telerik:RadComboBoxItem Value="1" Text="Discount" />
                                        </Items>
                                    </telerik:RadComboBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chkUsePercentage" runat="server" Text="Use Percentage"
                                        OnCheckedChanged="chkUsePercentage_Clicked" AutoPostBack="true" TabIndex="3"></asp:CheckBox>
                                </td>
                                <td>&nbsp;
                                </td>
                                <td>
                                    <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtDiscountAmt" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                        TabIndex="4" MinValue="0">
                                        <NumberFormat DecimalDigits="2" />
                                    </telerik:RadNumericTextBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblDiscountPercentage" runat="server" Text="Discount Percentage" Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtDiscountPercentage" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                        TabIndex="4" Visible="false" MaxValue="100" MinValue="0" MaxLength="5" Type="Percent">
                                        <NumberFormat DecimalDigits="2" PositivePattern="n %" />
                                    </telerik:RadNumericTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblStartDate" runat="server" Text="Start Date" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartdate" runat="server" TabIndex="5">
                                    </telerik:RadDatePicker>
                                </td>
                                <td>
                                    <asp:Label ID="lblEndDate" runat="server" Text="End Date"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEnddate" runat="server" TabIndex="6">
                                    </telerik:RadDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chkCouponRequired" runat="server" Text="Coupon Required" TabIndex="7"></asp:CheckBox>
                                </td>
                                <td>&nbsp;
                                </td>
                                <td>
                                    <asp:Label ID="lblPreUnits" runat="server" Text="Discount Per Units" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtPreUnits" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                        TabIndex="8">
                                        <NumberFormat DecimalDigits="2" />
                                    </telerik:RadNumericTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblEvents" runat="server" Text="Events" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbEvents" runat="server" TabIndex="9">
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblDiscountFaltAmt" runat="server" Text="Discount Flat Charge "></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox ID="txtDiscountFlatCharge" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                        TabIndex="10" MinValue="0">
                                        <NumberFormat DecimalDigits="2" />
                                    </telerik:RadNumericTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td></td>
                            </tr>
                            <tr>

                                <td>
                                    <asp:Label ID="lblRemarks" runat="server" Text="Remark"></asp:Label>
                                </td>
                                <td colspan="3">
                                    <telerik:RadTextBox ID="txtRemarks" runat="server" SkinID="Pages_Text_Remark_WithoutWidth" AutoCompleteType="Disabled" TextMode="MultiLine"
                                        Width="632px"
                                        TabIndex="11">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                        </table>
                    </telerik:RadPageView>
                </telerik:RadMultiPage>
            </div>
        </div>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Save & Print" CssClass="Operation_Button"
                            OnClick="btnPrint_Click" Width="75px" ValidationGroup="SavingValidation" CommandName="Print"
                            TabIndex="11" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="12" />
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
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvtxtOU" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="Please Provide Organization Unit" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvtxtNoofImressions" runat="server" ControlToValidate="txtNoofImressions"
                Display="None" ErrorMessage="Please Provide No. of Coupon(s) To Print" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvModule" runat="server" ControlToValidate="txtCustomerCode"
                Display="None" ErrorMessage="Please Select Customer" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvStartdate" runat="server" ControlToValidate="dtpStartdate"
                Display="None" ErrorMessage="Please Provide Start Date." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvPreUnits" runat="server" ControlToValidate="txtPreUnits"
                Display="None" ErrorMessage="Please Provide Discount PreUnits." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvEvents" runat="server" ControlToValidate="cmbEvents"
                Display="None" ErrorMessage="Please Select Events." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
