<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_cc_MRequiredClientConfirmation.aspx.cs"
    Inherits="DentaSoft.CallCenter.pg_cc_MRequiredClientConfirmation" Theme="DentaSoftSkin"
    EnableEventValidation="true" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmRequiredClientConfirmation" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerConfirmation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCustomerConfirmation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerConfirmation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerConfirmationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerConfirmation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerConfirmationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerConfirmation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerConfirmationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerConfirmation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnAssign">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerConfirmationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerConfirmation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerConfirmation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtAssignedToEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfAssignedToEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAssignedToEmployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAssignedToEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnAssignedToEmployee">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfAssignedToEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAssignedToEmployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAssignedToEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRequestedByCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfRequestedByID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRequestedByCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRequestedByDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnRequestedByCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfRequestedByID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRequestedByCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtRequestedByDescription" UpdatePanelRenderMode="Inline" />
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
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfJobEntryReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfImpressionNoID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnImpressionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfJobEntryReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfImpressionNoID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformationCustomerConfirmation" runat="server" Text="CUSTOMER CONFIRMATION"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                <asp:Label ID="lblScreenInformationAssignToEmployee" runat="server" Text="ASSIGN REQUEST TO EMPLOYEE"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                <asp:Label ID="lblScreenInformationClientRespose" runat="server" Text="CUSTOMER RESPONSE"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                AutoPostBack="true" TabIndex="1" AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtEmployeeCode" runat="server" AutoPostBack="true"
                                TabIndex="2" AutoCompleteType="Disabled" OnTextChanged="txtEmployeeCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnEmployee" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnEmployee_Click" TabIndex="-1" />
                            <%--<asp:RequiredFieldValidator ID="rqfvEmployee" runat="server" ControlToValidate="txtEmployeeCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        </td>
                    </tr>
                    <tr id="trAssigned" runat="server">
                        <td>
                            <asp:Label ID="lblAssignedToEmployee" runat="server" Text="Assigned emp."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtAssignedToEmployeeCode" runat="server"
                                AutoPostBack="true" TabIndex="3" AutoCompleteType="Disabled" OnTextChanged="txtAssignedToEmployeeCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnAssignedToEmployee" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnAssignedToEmployee_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtAssignedToEmployee" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfAssignedToEmployee" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblAssignedDate" runat="server" Text="Assigned date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpAssignedDate" runat="server" SkinID="Pages_DTP" TabIndex="4"
                                AutoPostBack="true">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkAssign" runat="server" Text="Assign Overwrite" />
                        </td>
                        <td align="left">
                            <asp:Button ID="btnAssign" runat="server" Visible="true" Text="Assign" CssClass="Button"
                                OnClick="btnAssign_Click" ValidationGroup="AssignValidation" TabIndex="5" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label3" runat="server" Text="Search Criteria" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlCustomerConfirmationInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRequestedBy" runat="server" Text="Requested by"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtRequestedByCode" runat="server" SkinID="Pages_Text_Mid"
                                TabIndex="6" AutoCompleteType="Disabled" OnTextChanged="txtRequestedByCode_TextChange"
                                AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnRequestedByCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnRequestedByCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtRequestedByDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" ReadOnly="true">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfRequestedByID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Pages_Combo" TabIndex="7">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCountry" runat="server" Text="Country"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCountry" runat="server" SkinID="Pages_Combo" TabIndex="8">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCode" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" TabIndex="9"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChange">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomerCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" ReadOnly="true">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblBranch" runat="server" Text="Office"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBranchCode" runat="server" SkinID="Pages_Text_Mid" TabIndex="10"
                                AutoCompleteType="Disabled" OnTextChanged="txtBranchCode_TextChange" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnBranchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnBranchCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBranchDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" ReadOnly="true">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfBranchID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtImpressionNo" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                OnTextChanged="txtImpressionNo_TextChange" AutoPostBack="true" TabIndex="11">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnImpressionNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnImpressionNo_Click" />
                            <asp:HiddenField ID="hdfImpressionNoID" runat="server" />
                            <asp:HiddenField ID="hdfJobEntryReferenceID" runat="server" />
                        </td>
                        <%--<td>
                            <asp:Label ID="lblAlternateJobNo" runat="server" Text="Alt. job no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAlternateJobNo" runat="server" TabIndex="8" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>--%>
                        <td>
                            <asp:Label ID="lblFromDate" runat="server" Text="From date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="12">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblToDate" runat="server" Text="To date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="13">
                            </telerik:RadDatePicker>
                            <asp:CompareValidator ID="cvEffectiveFromToDate" runat="server" ErrorMessage="" ControlToValidate="dtpToDate"
                                ControlToCompare="dtpFromDate" Display="None" SetFocusOnError="True" ValidationGroup="SearchValidation"
                                Operator="GreaterThan"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td align="left">
                            <asp:Button ID="btnGetDetails" runat="server" Visible="true" Text="Get Details" CssClass="Button"
                                OnClick="btnGetDetails_Click" ValidationGroup="SearchValidation" TabIndex="14" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label1" runat="server" Text="Confirmation Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlConfirmationInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdCustomerConfirmation" runat="server" SkinID="Pages_Grid_Without_Height"
                                OnNeedDataSource="grdCustomerConfirmation_NeedDataSource" AutoGenerateColumns="false"
                                OnPreRender="grdCustomerConfirmation_PreRender" Height="280px" AllowMultiRowSelection="true"
                                OnItemCommand="grdCustomerConfirmation_ItemCommand" OnItemDataBound="grdCustomerConfirmation_ItemDataBound"
                                OnItemCreated="grdCustomerConfirmation_ItemCreated">
                                <MasterTableView Width="100%" CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img id="imgAddRecord" runat="server" style="border: 0px; vertical-align: middle;"
                                            alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            AccessKey="A" onkeydown="AddNewRow(grdCustomerConfirmation)" TabIndex="15">
                                        </asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblFixedColumnText" Text="Selected Impression No. : " runat="server"
                                            SkinID="No_Skin"></asp:Label>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                            EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridNumericColumn DataField="CustomerConfirmationID" UniqueName="CustomerConfirmationID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID#" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo#" HeaderText="Impression No."
                                            HeaderStyle-Width="150px" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode@" HeaderText="Customer Code"
                                            HeaderStyle-Width="250px" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                            HeaderStyle-Width="150px" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="RequiredConfirmation" UniqueName="RequiredConfirmation#"
                                            HeaderText="Required Confirmation" DataType="System.String" HeaderStyle-Width="500px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="CustomerSuggestion" UniqueName="CustomerSuggestion#"
                                            HeaderText="Customer Suggestion" HeaderStyle-Width="500px" DataType="System.String" />
                                        <telerik:GridNumericColumn DataField="RequestedEmployeeID" UniqueName="RequestedEmployeeID#"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="RequestedEmployeeCode" UniqueName="RequestedEmployeeCode@"
                                            HeaderText="Requested By Code" HeaderStyle-Width="150px" DataType="System.String"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="RequestedEmployee" UniqueName="RequestedEmployee$"
                                            HeaderText="Requested By" HeaderStyle-Width="250px" DataType="System.String"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridDateTimeColumn DataField="RequestDateTime" UniqueName="RequestDateTime#"
                                            HeaderText="Request Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Bold="true" PickerType="DatePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridNumericColumn DataField="AssignToEmployeeID" UniqueName="AssignToEmployeeID#"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="AssignToEmployeeCode" UniqueName="AssignToEmployeeCode@"
                                            HeaderText="Assign Employee Code" HeaderStyle-Width="150px" DataType="System.String"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="AssignToEmployee" UniqueName="AssignToEmployee$"
                                            HeaderText="Assigned Employee" HeaderStyle-Width="250px" DataType="System.String" />
                                        <telerik:GridDateTimeColumn DataField="AssignDateTime" UniqueName="AssignDateTime#"
                                            HeaderText="Assigned Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Bold="true" PickerType="DatePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridNumericColumn DataField="ContactedEmployeeID" UniqueName="ContactedEmployeeID#"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="ContactedEmployeeCode" UniqueName="ContactedEmployeeCode@"
                                            HeaderText="Contacted Employee Code" HeaderStyle-Width="150px" DataType="System.String"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="ContactedEmployee" UniqueName="ContactedEmployee$"
                                            HeaderText="Contacted Employee" HeaderStyle-Width="250px" DataType="System.String" />
                                        <telerik:GridDateTimeColumn DataField="ContactedDateTime" UniqueName="ContactedDateTime#"
                                            HeaderText="Contacted Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Bold="true" PickerType="DatePicker">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridCheckBoxColumn DataField="ConfirmationReceived" UniqueName="ConfirmationReceived"
                                            HeaderText="Confirmation Received" DataType="System.Boolean" HeaderStyle-Width="140px"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            Visible="false">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridCheckBoxColumn DataField="Viewed" UniqueName="Viewed" HeaderText="Viewed"
                                            DataType="System.Boolean" HeaderStyle-Width="75px" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Product Code"
                                            HeaderStyle-Width="150px" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                            HeaderStyle-Width="250px" DataType="System.String" HeaderStyle-Font-Italic="true"  />
                                        <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                            HeaderStyle-Width="250px" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                            HeaderStyle-Width="150px" DataType="System.String" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings AllowKeyboardNavigation="true">
                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True" />
                                    <Selecting AllowRowSelect="true" />
                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        CommandName="Save" OnClick="btnSave_Click" ValidationGroup="SavingValidation" TabIndex="16" />
                    <%--<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" ValidationGroup="SavingValidation" />--%>
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" TabIndex="17" />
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
                        <asp:ValidationSummary ID="vSummaryGetDetail" runat="server" ValidationGroup="SearchValidation"
                            SkinID="DentaSoft_vSummary" />
                        <asp:ValidationSummary ID="vSummaryAssign" runat="server" ValidationGroup="AssignValidation"
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
        runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
        Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
        <table class="PanelTable">
            <tr>
                <td class="TD1" align="right">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td class="TD2">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td class="TD3" align="right">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td class="TD4">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOUCodeGetDetail" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SearchValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvAssignedToEmployee" runat="server" ControlToValidate="txtAssignedToEmployeeCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="AssignValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvAssignedDate" runat="server" ControlToValidate="dtpAssignedDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="AssignValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
