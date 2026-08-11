<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_JobDispatchsms.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_JobDispatchsms" Theme="DentaSoftSkin"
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
    <form id="frmJobDispatchsms" runat="server" defaultbutton="btnrdwinClose">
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
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDispatchsms" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSeachCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReporttype">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobDispatchsms" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbState" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerOfficeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDoctorCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDoctorCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerAreaCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreaCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerAreaID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRedoReasonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRedoReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRedoReasonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRedoReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOutgoingcourier">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfoutgoingcourierid" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutgoingcourier" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutgoingdescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCourier">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfoutgoingcourierid" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutgoingcourier" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutgoingdescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDeliveryBoyEMPCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDeliveryBoyEMPID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMPCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMP" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDeliveryBoyEMP">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDeliveryBoyEMPID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMPCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMP" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobDispatchsms" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdJobDispatchsms">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobDispatchsms" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSendSMS">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobDispatchsms" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDispatchsms" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbState">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDispatchsms" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomerArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDispatchsms" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCity">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDispatchsms" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSMSStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnSendSMS" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="JOB DISPATCH SMS" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlJobDispatchsms" runat="server">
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
                                <telerik:RadComboBox ID="cmbOU" runat="server" DropDownWidth="200px" TabIndex="12" SkinID="Pages_Combo_WithoutWidth" Width="150px">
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
                                <asp:Label ID="lblParentCustomerCode" runat="server" Text="Parent customer" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtParentCustomerCode" runat="server"
                                    TabIndex="12" AutoPostBack="true" OnTextChanged="txtParentCustomerCode_TextChanged" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgParentCustomerCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgParentCustomerCode_Click" Visible="false" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtParentDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly" Visible="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfParentCustomerID" runat="server" Visible="false" />
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerOffice" runat="server" Text="Cust. office" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerOfficeCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerOfficeCode_TextChanged"
                                    TabIndex="1" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerOffice" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomerOffice_Click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfCustomerOfficeID" runat="server" Visible="false" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerOffice" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>

                            <td>
                                <asp:Label ID="lblImpressionNo" runat="server" Text="Impression No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtImpressionNo" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="2">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblSMSStatus" runat="server" Text="SMS Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbSMSStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbSMSStatus_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="1" Text="Sent" />
                                        <telerik:RadComboBoxItem Value="0" Text="Not Sent" Selected="true" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr id="tr4" runat="server">
                            <td>
                                <asp:Label ID="lblSalesState" runat="server" Text="State"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbState" runat="server" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="cmbState_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="City"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCity" runat="server" TabIndex="4" AutoPostBack="true" OnSelectedIndexChanged="cmbCity_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Station"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStation" runat="server" TabIndex="5">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Cust. Area"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomerArea" runat="server" TabIndex="6" AutoPostBack="true" OnSelectedIndexChanged="cmbCustomerArea_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    Text="Duration" TextAlign="Right" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TabIndex="7" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDuration" runat="server" TabIndex="8"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    Text="Custom range" TextAlign="Right" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TabIndex="9" />
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="10">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="And"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="11">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="12" />
                            </td>
                            <td>
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn_TurGreen"
                                    OnClick="btnClear_Click" TabIndex="13" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Job Dispatch SMS Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">

                <asp:Panel ID="pnlCustomerInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdJobDispatchsms" runat="server"
                                    AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    OnPreRender="grdJobDispatchsms_PreRender"
                                    OnNeedDataSource="grdJobDispatchsms_NeedDataSource"
                                    SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow" Height="340px"
                                    TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="false"
                                    AllowSorting="false" AllowCustomPaging="false"
                                    AllowPaging="false" PageSize="10"
                                    ShowFooter="false" ExportSettings-ExportOnlyData="true"
                                    OnItemCreated="grdJobDispatchsms_ItemCreated"
                                    OnPageIndexChanged="grdJobDispatchsms_PageIndexChanged">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Job_DispatchSMS" IgnorePaging="true">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" ShowGroupFooter="true">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" DataField="Select"
                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelectAll" runat="server" Checked='<%#((bool)Eval("Select"))%>' />
                                                </ItemTemplate>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="headerChkbox" runat="server" TabIndex="14" OnCheckedChanged="grdJobDispatchsms_ToggleSelectedState"
                                                        AutoPostBack="True" />
                                                </HeaderTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="SMS Status" UniqueName="SMS Status" HeaderText="SMS Status"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="SMS Enabled" UniqueName="SMS Enabled" HeaderText="SMS Enabled"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="Impression Code" UniqueName="Impression Code" HeaderText="Impression Code"
                                                HeaderStyle-Width="130px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridDateTimeColumn DataField="Impression date" UniqueName="Impression date" HeaderText="Impression date"
                                                DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" ReadOnly="true"  DataFormatString="{0:dd-MM-yyyy}"  />
                                            <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OrganizationUnit"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Customer Description" UniqueName="Customer Description" HeaderText="Customer Description"
                                                HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Sales Area" UniqueName="Sales Area" HeaderText="Sales Area"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="State" UniqueName="State" HeaderText="State"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="City" UniqueName="City" HeaderText="City"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Station" UniqueName="Station" HeaderText="Station"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Dispatch No." UniqueName="Dispatch No." HeaderText="Dispatch No."
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridDateTimeColumn DataField="Dispatch Date" UniqueName="Dispatch Date" HeaderText="Dispatch Date"
                                                DataType="System.DateTime" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" ReadOnly="true"  DataFormatString="{0:dd-MM-yyyy}"  />

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                    <GroupingSettings RetainGroupFootersVisibility="true" />
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server" Visible="false">
                    </asp:Panel>
                </td>
                <td valign="middle" align="right">
                    <asp:Panel ID="Panel1" runat="server">
                        <asp:Button ID="btnSendSMS" runat="server" Text="Send SMS" CssClass="Operation_Button" Width="70px"
                            OnClick="btnSendSMS_Click" CommandName="Save" ValidationGroup="SavingValidation"
                            TabIndex="15" />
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
