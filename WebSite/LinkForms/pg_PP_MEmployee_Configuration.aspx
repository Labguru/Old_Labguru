<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_MEmployee_Configuration.aspx.cs"
    Inherits="DentaSoft.LinkForms.pg_PP_MEmployee_Configuration" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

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

            function CheckAll() {
                $(document).ready(function () {
                    $('#cmbSaturdayOff_i0_chkSelectHeader').click(function (event) {  //on click
                        if (this.checked) { // check select status
                            $('#cmbSaturdayOff_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbSaturdayOff_DropDown input').removeAttr("checked");
                        }
                    });
                });
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmHREmployeeMapping" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDeliveryZoneCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryZoneCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDeliveryZoneID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryZone" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDeliveryZone" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDeliveryZone">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryZoneCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDeliveryZoneID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryZone" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDeliveryZone" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE CONFIGURATION"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>

            </tr>
        </table>
        <div class="Control_Holder">
            <asp:Panel ID="PnltextChange" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td>
                            <asp:Label ID="lblCurEmployeeCode" runat="server" Text="Employee Code"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtCurEmployeeCode" TabIndex="1" runat="server" Enabled="false">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCurEmployeeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCurEmployee" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1" Enabled="false">
                            </telerik:RadTextBox>
                        </td>

                        <td>
                            <asp:Label ID="lblEmployee" runat="server" Text="Delivery Zone" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDeliveryZoneCode" TabIndex="1" OnTextChanged="txtEmployeeCodeHeader_TextChanged"
                                AutoPostBack="true" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnDeliveryZone" runat="server" OnClick="imgbtnDeliveryZone_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfDeliveryZoneID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDeliveryZone" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblTechOrNonTech" runat="server" Text="Technician/NonTechnician"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbTechOrNonTech" runat="server" SkinID="HR_Combo" TabIndex="94">
                                <Items>
                                    <telerik:RadComboBoxItem Text="" Value="0"></telerik:RadComboBoxItem>
                                    <telerik:RadComboBoxItem Text="Technician" Value="1"></telerik:RadComboBoxItem>
                                    <telerik:RadComboBoxItem Text="Non Technician" Value="2"></telerik:RadComboBoxItem>
                                </Items>
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblTargetOrNotTarget" runat="server" Text="Target/NotTarget"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbTargetOrNotTarget" runat="server" SkinID="HR_Combo" TabIndex="94">
                                <Items>
                                    <telerik:RadComboBoxItem Text="" Value="0"></telerik:RadComboBoxItem>
                                    <telerik:RadComboBoxItem Text="Target Based" Value="1"></telerik:RadComboBoxItem>
                                    <telerik:RadComboBoxItem Text="Not Target Based" Value="2"></telerik:RadComboBoxItem>
                                </Items>
                            </telerik:RadComboBox>
                        </td>

                        <td>
                            <asp:Label ID="Label6" runat="server" Text="Saturday Off" ></asp:Label></td>
                        <td>
                            <telerik:RadComboBox ID="cmbSaturdayOff" runat="server" DropDownWidth="200px" Height="190px" SkinID="HR_Combo"
                                TabIndex="4" HighlightTemplatedItems="true" MarkFirstMatch="true">
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkSaturdayOff" runat="server" Text='<%# Eval("Description")%>' />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblSaturdayOff" runat="server" Text='<%# Eval("ID")%>' Visible="false"></asp:Label>
                                            </td>

                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                        <%--<td>
                            <asp:Label ID="Label1" runat="server" Text="Saturday Off"  ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbSaturdayOff" runat="server" SkinID="HR_Combo" TabIndex="94">
                                <Items>
                                    <telerik:RadComboBoxItem Text="1st" Value="1"></telerik:RadComboBoxItem>
                                    <telerik:RadComboBoxItem Text="2nd" Value="2"></telerik:RadComboBoxItem>
                                    <telerik:RadComboBoxItem Text="3rd" Value="3"></telerik:RadComboBoxItem>  
                                    <telerik:RadComboBoxItem Text="4th" Value="4"></telerik:RadComboBoxItem>  
                                </Items>
                            </telerik:RadComboBox>
                        </td>--%>

                          <td>
                            <asp:Label ID="lblSalesHierarchy" runat="server" Text="Sales Hierarchy"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbSalesHierarchy" runat="server" SkinID="HR_Combo" TabIndex="5">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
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
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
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
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />

        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvEmployeeCode" runat="server" ControlToValidate="txtDeliveryZoneCode"
                Display="None" ErrorMessage="Please Provide Delivery Zone" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

        </asp:Panel>
    </form>
</body>
</html>
