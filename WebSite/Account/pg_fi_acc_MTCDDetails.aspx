<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_MTCDDetails.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_acc_MTCDDetails" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel(sender, args) {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMTCDDetails" runat="server" defaultbutton="btnrdwinClose">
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
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTCDDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTCDSlabDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkSlabBased">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="chkSlabBased" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbSlabBasis" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtValue" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblValue" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblSlabBasis" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSlabBasis">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbSlabBasis" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTCDSlabDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTCDDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndActivate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAmendmentNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAppliedOn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbCalculationType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkHasEffectOnNetRate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkSupplierIsMandatory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTCDDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAppliedOn">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAppliedOn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdTCDSlabDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdTCDSlabDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdTCDDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdTCDDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAppliedOn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="TCD DETAILS" CssClass="Screen_HeaderInformation"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Finance_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlTCDdetail" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <%--<td class="TD1">
                            <asp:Label ID="lblTaxCategory" runat="server" Text="Tax category" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td class="TD2">
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbTaxCategory" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbTaxCategory_SelectedIndexChanged" TabIndex="1">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvTaxCategory" runat="server" ControlToValidate="cmbTaxCategory"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td class="TD3">
                            <asp:Label ID="lblSubCategory" runat="server" Text="Sub category"></asp:Label>
                        </td>
                        <td class="TD4">
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbSubCategory" runat="server" TabIndex="2">
                            </telerik:RadComboBox>
                        </td>
                        <td class="TD5">
                            <asp:Label ID="lblType" runat="server" Text="Type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td class="TD6">
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbType" runat="server" TabIndex="3">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvType" runat="server" ControlToValidate="cmbType"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>--%>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtCode" runat="server" AutoCompleteType="Disabled"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCode_Click" TabIndex="-1" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Finance_Text" ID="txtDescription" runat="server" AutoCompleteType="Disabled"
                                TabIndex="2">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfParentTCDID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblReversalDescription" runat="server" Text="Reversal description"
                                SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Finance_Text" ID="txtReversalDescription" runat="server"
                                AutoCompleteType="Disabled" TabIndex="2">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblType" runat="server" Text="Type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbType" runat="server" TabIndex="3"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbType_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" SkinID="RequiredField" Text="Status"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbStatus" runat="server" TabIndex="4">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblAmendmentNo" runat="server" Text="Amendment no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbAmendmentNo" runat="server" AutoPostBack="True"
                                OnSelectedIndexChanged="cmbAmendmentNo_SelectedIndexChanged" TabIndex="5">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <%--<td>
                            <asp:Label ID="lblAccountRule" runat="server" Text="Account rule" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbAccountRule" runat="server" TabIndex="9">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvAccountRule" runat="server" ControlToValidate="cmbAccountRule"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>--%>
                        <td>
                            <asp:Label ID="lblValue" runat="server" Text="Value"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtValue" runat="server" SkinID="Finance_Text_Mid_AllowOnlyPositive"
                                AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="6">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblBasis" runat="server" Text="Basis" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbBasis" runat="server" TabIndex="7">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblAppliedOn" runat="server" Text="Applied on" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbAppliedOn" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbAppliedOn_SelectedIndexChanged" TabIndex="8">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <%--<tr>
                        <td>
                            <asp:Label ID="lblUOM" runat="server" Text="UOM"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtUOMCode" runat="server" AutoCompleteType="Disabled"
                                AutoPostBack="true" OnTextChanged="txtUOMCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnUOMCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnUOMCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfUOMID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtUOM" runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                       
                    </tr>--%>
                    <tr>
                        <td>
                            <asp:Label ID="lblRoundingOffTo" runat="server" Text="Rounding off to" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbRoundingOffTo" runat="server"
                                TabIndex="9">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblCalculationType" runat="server" Text="Calculation type" SkinID="RequiredField"
                                Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbCalculationType" runat="server"
                                TabIndex="9" Visible="false">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvCalculationType" runat="server" ControlToValidate="cmbCalculationType"
                                Visible="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            <asp:CheckBox ID="chkHasEffectOnNetRate" runat="server" Text="Has effect on net rate?"
                                TabIndex="10" SkinID="CheckBox_NotAvalilableSearchFieldIndicator" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkSupplierIsMandatory" runat="server" Text="Supplier is mandatory"
                                Visible="false" TabIndex="10" SkinID="CheckBox_NotAvalilableSearchFieldIndicator" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" TabIndex="10" SkinID="CheckBox_NotAvalilableSearchFieldIndicator"
                                Visible="false" />
                            <asp:CheckBox ID="chkIsFixed" runat="server" TabIndex="11" SkinID="CheckBox_NotAvalilableSearchFieldIndicator"
                                Text="Is fixed" />
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:Label ID="lblRemarks" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox SkinID="Finance_Text_Remark" ID="txtRemarks" AutoCompleteType="Disabled"
                                runat="server" TabIndex="12">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="TCD Detail Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel">
                </asp:Label>
            </a>
        </h3>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadTabStrip ID="rdtabTCDInformation" runat="server" MultiPageID="rdmulpageTCDInformation"
                                SkinID="Finance_RadTabStrip" SelectedIndex="0">
                                <Tabs>
                                    <telerik:RadTab Text="TCD Detail Info." PageViewID="pgvTCDInformation" Selected="True"
                                        TabIndex="13">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="TCD Slab Info." PageViewID="pgvTCDSlabInformation" TabIndex="15">
                                    </telerik:RadTab>
                                </Tabs>
                            </telerik:RadTabStrip>
                            <telerik:RadMultiPage ID="rdmulpageTCDInformation" runat="server" SelectedIndex="0"
                                Height="262px" SkinID="Finance_MultiPage">
                                <telerik:RadPageView ID="pgvTCDInformation" runat="server" SkinID="Finance_RadPageView_Without_Border">
                                    <telerik:RadGrid ID="grdTCDDetail" runat="server" SkinID="Finance_Grid_Without_Height_Max_Width"
                                        OnPreRender="grdTCDDetail_PreRender" OnNeedDataSource="grdTCDDetail_NeedDataSource"
                                        OnItemCreated="grdTCDDetail_ItemCreated" OnItemDataBound="grdTCDDetail_ItemDataBound"
                                        ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdTCDDetail_ItemCommand"
                                        Height="260px">
                                        <MasterTableView CommandItemDisplay="Top">
                                            <CommandItemTemplate>
                                                <table id="tblCommandItem" runat="server">
                                                    <tr>
                                                        <td>
                                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton1" runat="server" CommandName="InitInsert" Text="Add new record"
                                                                onkeydown="AddNewRow(grdTCDDetail)" TabIndex="14">
                                                            </asp:LinkButton>
                                                        </td>
                                                        <td>
                                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                            <asp:Label ID="lblFixedColumnText" Text="Selected TCD : " runat="server" Font-Bold="true"
                                                                SkinID="NoSkin"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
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
                                                <telerik:GridNumericColumn DataField="TCDDetailID" UniqueName="TCDDetailID" HeaderText="TCDDetailID"
                                                    HeaderStyle-Width="100px" Visible="false" ReadOnly="true" NumericType="Number" />
                                                <telerik:GridNumericColumn DataField="HeaderTCDID" UniqueName="HeaderTCDID" NumericType="Number"
                                                    HeaderText="HeaderTCDID" Visible="false" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="ParentTCDID" UniqueName="ParentTCDID#" HeaderText="ParentTCDID"
                                                    Visible="false" DataType="System.Int32" NumericType="Number" />
                                                <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode@" HeaderText="TCD Code"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD$" HeaderText="TCD" DataType="System.String"
                                                    HeaderStyle-Width="250px" />
                                                <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="Type"
                                                    DataType="System.Byte" ReadOnly="true" Visible="false" />
                                                <telerik:GridBoundColumn DataField="TCDType" UniqueName="TCDType" HeaderText="Type"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true"
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgvTCDSlabInformation" runat="server" SkinID="Finance_RadPageView_Without_Border">
                                    <div class="Control_Holder_Head">
                                        <div class="Control_Holder">
                                            <table class="PanelTable">
                                                <tr>
                                                    <td class="TD1">
                                                    </td>
                                                    <td class="TD2">
                                                    </td>
                                                    <td class="TD3">
                                                    </td>
                                                    <td class="TD4">
                                                    </td>
                                                    <td class="TD5">
                                                    </td>
                                                    <td class="TD6">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox ID="chkSlabBased" runat="server" AutoPostBack="true" OnCheckedChanged="chkSlabBased_CheckChanged"
                                                            TabIndex="16" Text="Slab based" SkinID="CheckBox_NotAvalilableSearchFieldIndicator" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblSlabBasis" runat="server" Text="Slab basis"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbSlabBasis" runat="server" AutoPostBack="true"
                                                            OnSelectedIndexChanged="cmbSlabBasis_SelectedIndexChanged" TabIndex="17">
                                                        </telerik:RadComboBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </div>
                                    <telerik:RadGrid ID="grdTCDSlabDetail" runat="server" SkinID="Finance_Grid_Without_Height_Max_Width"
                                        OnPreRender="grdTCDSlabDetail_PreRender" OnNeedDataSource="grdTCDSlabDetail_NeedDataSource"
                                        OnItemDataBound="grdTCDSlabDetail_ItemDataBound" OnItemCommand="grdTCDSlabDetail_ItemCommand"
                                        OnItemCreated="grdTCDSlabDetail_ItemCreated" 
                                        ClientSettings-Scrolling-SaveScrollPosition="false" Height="217px">
                                        <MasterTableView CommandItemDisplay="Top">
                                            <CommandItemTemplate>
                                                <table id="tblCommandItem" runat="server">
                                                    <tr>
                                                        <td>
                                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                                onkeydown="AddNewRow(grdTCDSlabDetail)" TabIndex="18">
                                                            </asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </CommandItemTemplate>
                                            <Columns>
                                                <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                    ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                    CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                    InsertImageUrl="../Image/AddRecord.gif">
                                                </telerik:GridEditCommandColumn>
                                                <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                    HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle">
                                                </telerik:GridButtonColumn>
                                                <telerik:GridBoundColumn DataField="TCDSlabDetailID" UniqueName="TCDSlabDetailID"
                                                    HeaderText="TCDSlabDetailID" HeaderStyle-Width="100px" Visible="false" ReadOnly="true" />
                                                <telerik:GridNumericColumn DataField="TCDID" Visible="false" UniqueName="TCDID" HeaderText="TCDID"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.Int32" NumericType="Number">
                                                </telerik:GridNumericColumn>
                                                <telerik:GridBoundColumn DataField="MinimumUnits" UniqueName="MinimumUnits" HeaderText="Minimum Units"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.Decimal">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="MaximumUnits" UniqueName="MaximumUnits" HeaderText="Maximum Units"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.Decimal">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="MinimumValue" UniqueName="MinimumValue" HeaderText="Minimum Value"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.Decimal">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="MaximumValue" UniqueName="MaximumValue" HeaderText="Maximum Value"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.Decimal">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="TCDValue" UniqueName="TCDValue#" HeaderText="TCD Value"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.Decimal" HeaderStyle-Font-Bold="true">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                     HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                                    HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                            </telerik:RadMultiPage>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="26"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        TabIndex="27">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="28"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="29"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="19" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="20" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="21" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="22" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="23" />
                    <asp:Button ID="btnSaveAndActivate" runat="server" Text="Save & Activate" CssClass="Operation_Button"
                        Width="90px" ValidationGroup="SavingValidation" CommandName="SaveAndActivate"
                        OnClick="btnSaveAndActivate_Click" TabIndex="24" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="25" OnClick="btnLanguage_Click" />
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
                            SkinID="MetaCube_vSummary" />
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
            <tr>
                <td align="right">
                    <asp:Label ID="lblActivatedByCap" runat="server" Text="Activated by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblActivatedBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="ActivationDateCap" runat="server" Text="Activation date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblActivationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfItemID" runat="server" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReversalDescription" runat="server" ControlToValidate="txtReversalDescription"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvType" runat="server" ControlToValidate="cmbType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvBasis" runat="server" ControlToValidate="cmbBasis"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvAppliedOn" runat="server" ControlToValidate="cmbAppliedOn"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvRoundingOffTo" runat="server" ControlToValidate="cmbRoundingOffTo"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSlabBasis" runat="server" ControlToValidate="cmbSlabBasis"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    </form>
</body>
</html>
