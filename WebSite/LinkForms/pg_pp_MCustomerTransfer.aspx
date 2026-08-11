<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MCustomerTransfer.aspx.cs" 
    Inherits="DentaSoft.LinkForms.pg_pp_MCustomerTransfer" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MEmployeeTransfer.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MEmployeeTransfer" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>--%>

<%--Milind--%>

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
        <style type="text/css">
        .validation
        {
            color:Black;
            font-family:Tahoma;
            font-size:11px;
            font-weight:bold;
        }
    </style>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmHREmployeeMapping" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" 
            EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
               <telerik:AjaxSetting AjaxControlID="cmbDatabase">
                    <UpdatedControls>                       
                       <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>

               <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerArea" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="cmbAccountGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRolePortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRoleMobileApp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleTypeGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalesPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalesZone" UpdatePanelRenderMode="Inline" />
                       <%-- <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
               <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>                        
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />--%>
                     <telerik:AjaxUpdatedControl ControlID="cmbDatabase" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerArea" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="cmbAccountGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRolePortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRoleMobileApp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleTypeGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalesPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalesZone" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <%--<telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="cmbDatabase" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerArea" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="cmbAccountGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRolePortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRoleMobileApp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSaleTypeGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalesPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalesZone" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkCreateCustomerUser">
                    <UpdatedControls>                       
                       <telerik:AjaxUpdatedControl ControlID="lblUserRolePortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerUserRoleMobileApp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRolePortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRoleMobileApp" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomerUserRolePortal">
                    <UpdatedControls>                       
                       <%--<telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER TRANSFER"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder">
            <asp:Panel ID="PnltextChange" runat="server">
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
                            <asp:Label ID="lblCustomer" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCustomerCode" TabIndex="-1" 
                                AutoPostBack="true" runat="server">
                            </telerik:RadTextBox>
                            <%--<asp:imagebutton tabindex="-1" id="imgbtnemployee" runat="server" 
                                imageurl="../image/component_search.png" />--%>
                            <asp:hiddenfield id="hdfCustomerid" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Pages_Text_Mid" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDatabase" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDatabase" runat="server" TabIndex="1" AutoPostBack="true" OnSelectedIndexChanged="cmbDatabase_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                         <td>
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbOrganizationUnitCode" runat="server" TabIndex="2" AutoPostBack="true" OnSelectedIndexChanged="cmbOrganizationUnitCode_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                       
                       <%--<td>
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbOrganizationUnitCode" runat="server" TabIndex="2" AutoPostBack="true" >
                            </telerik:RadComboBox>
                        </td>--%>
                        
                        <td>
                            <asp:Label ID="lblCustArea" runat="server" Text="Customer Area" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                             <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbCustomerArea" runat="server" TabIndex="3" Filter="Contains">
                            </telerik:RadComboBox>
                        </td>

                        <td>
                            <asp:Label ID="lblAccountGroup" runat="server" Text="Account Group" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbAccountGroup" runat="server" TabIndex="4" Filter="Contains">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPriceList" runat="server" Text="Price List" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbPriceList" runat="server" TabIndex="5" Filter="Contains">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSaleTypeGroup" runat="server" Text="Sale Type Group" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbSaleTypeGroup" runat="server" TabIndex="6" Filter="Contains">
                            </telerik:RadComboBox>
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCostCenter" runat="server" Text="Cost Center" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbCostCenter" runat="server" TabIndex="7">
                            </telerik:RadComboBox>
                        </td>
                        <td colspan="2">
                                <asp:CheckBox ID="chkCreateCustomerUser" Text="Create Customer User" runat="server"
                                    AutoPostBack="true" TabIndex="6" OnCheckedChanged="chkCreateCustomerUser_CheckedChanged" />
                            </td>
                        <td>
                            <asp:Label ID="lblUserRolePortal" runat="server" Text="User Role (Portal)" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbCustomerUserRolePortal" runat="server" TabIndex="5">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerUserRoleMobileApp" runat="server" Text="User Role(Mob App)"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbCustomerUserRoleMobileApp" runat="server" TabIndex="5">
                            </telerik:RadComboBox>
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSalesPriceList" runat="server" Text="Sales Price List" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbSalesPriceList" runat="server" TabIndex="7" >
                            </telerik:RadComboBox>
                        </td>

                        <td>
                            <asp:Label ID="lblSalesZone" runat="server" Text="Sales Zone" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbSalesZone" runat="server" TabIndex="8">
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
                            ValidationGroup="SavingValidation"  CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="6" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="7" OnClick="btnClear_Click" />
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
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:SqlDataSource ID="dsTargetShift" runat="server" ></asp:SqlDataSource>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Panel ID="pnlRQFV" runat="server">
              

              <asp:RequiredFieldValidator ID="rqfvDatabase" runat="server" ControlToValidate="cmbDatabase"
                Display="None" ErrorMessage="Please Select Company" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="cmbOrganizationUnitCode"
                Display="None" ErrorMessage="Please Select Organization Unit Code" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>          

            <asp:RequiredFieldValidator ID="rqfvcmbCustomerArea" runat="server" ControlToValidate="cmbCustomerArea"
                Display="None" ErrorMessage="Please Select Customer Area" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>          

            <asp:RequiredFieldValidator ID="rqfvcmbAccountGroup" runat="server" ControlToValidate="cmbAccountGroup"
                Display="None" ErrorMessage="Please Select Account Group" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>          

            <asp:RequiredFieldValidator ID="rqfvcmbPriceList" runat="server" ControlToValidate="cmbPriceList"
                Display="None" ErrorMessage="Please Select Price List" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> 
            <asp:RequiredFieldValidator ID="rqfvcmbSaleTypeGroup" runat="server" ControlToValidate="cmbSaleTypeGroup"
                Display="None" ErrorMessage="Please Select Sale Type Group" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> 
            <asp:RequiredFieldValidator ID="rqfvcmbCostCenter" runat="server" ControlToValidate="cmbCostCenter"
                Display="None" ErrorMessage="Please Select Cost Center" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> 
            <asp:RequiredFieldValidator ID="rqfvcmbSalesPriceList" runat="server" ControlToValidate="cmbSalesPriceList"
                Display="None" ErrorMessage="Please Select Sales Price List" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> 
            <asp:RequiredFieldValidator ID="rqfvcmbSalesZone" runat="server" ControlToValidate="cmbSalesZone"
                Display="None" ErrorMessage="Please Select Sales Zone" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> 
            
            <%--<asp:RequiredFieldValidator ID="rqfvcmbCustomerUserRolePortal" runat="server" ControlToValidate="cmbCustomerUserRolePortal"
                Display="None" ErrorMessage="Please Select User Portal" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvcmbCustomerUserRoleMobileApp" runat="server" ControlToValidate="cmbCustomerUserRoleMobileApp"
                Display="None" ErrorMessage="Please Select User Mobile App" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>

        </asp:Panel>
        <asp:Button runat="server" ID="btnSearchComponent" 
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    </form>
</body>
</html>

