<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MItem_CompanyConfiguration.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MItem_CompanyConfiguration" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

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

</head>
<body id="body1" runat="server">
    <form id="frmMItemCompanyConfiguration" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPurchaseUOMCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPurchaseUOMCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPurchaseUOM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPurchaseUOMID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmessage" UpdatePanelRenderMode="inline" />
                    <%--  <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />--%>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPurchasingValueKeyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtAuthorizationGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtAuthorizationGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAuthorizationGroupdescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfAuthorizationGroupID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="ITEM COMPANY CONFIGURATION"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlItemInformation" runat="server">
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCompanyCap" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCompanyCode_" TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly_Mid">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompany" TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblItemCodeCap" runat="server" Text="Item" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemCode" runat="server" SkinID="Logistic_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtItemCode_TextChanged" TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnItemCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemCode_Click" />
                            <asp:HiddenField ID="hdfItemID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemDescription" TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblAuthorizationGroup" runat="server" Text="Authorization group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtAuthorizationGroupCode" TabIndex="2"
                                AutoCompleteType="Disabled" runat="server" OnTextChanged="txtAuthorizationGroupCode_TextChanged"
                                AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnAuthorizationGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnAuthorizationGroup_click" />
                            <asp:HiddenField ID="hdfAuthorizationGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtAuthorizationGroupdescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkDeactivate" Text="Deactivate" runat="server" TabIndex="3" SkinID="CheckBox_NotAvalilableSearchFieldIndicator" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCost" runat="server" Text="Cost"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_ReadOnly_WithoutWidth" ID="txtCost" TabIndex="-1"
                                AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display:none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader4" runat="server" Text="Purchasing Value Key" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblPurchaseUOMCode" runat="server" Text="Purchase UOM"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPurchaseUOMCode" TabIndex="4"
                                AutoCompleteType="Disabled" runat="server" OnTextChanged="txtPurchaseUOMCode_TextChanged"
                                AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnPurchaseUOM" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPurchaseUOM_click" />
                            <asp:HiddenField ID="hdfPurchaseUOMID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPurchaseUOM" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkAllowNegativeStock" runat="server" Text="Allow negative stock"
                                SkinID="CheckBox_NotAvalilableSearchFieldIndicator" TabIndex="5" Visible="false" />
                            <asp:HiddenField ID="hdfReferenceItemTypeID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblPurchasingValueKey" runat="server" Text="Purchasing value keys"
                               ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPurchasingValueKeyCode" TabIndex="6"
                                runat="server" AutoPostBack="true" OnTextChanged="txtPurchasingValueKeyCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPurchasingValueKey" OnClick="imgbtnPurchasingValueKey_Click"
                                TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPurchasingValueKeyDescription" TabIndex="-1" runat="server"
                                SkinID="Logistic_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPurchasingValueKeyID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblReminder1Cap" runat="server" Text="1<sup>st</sup> reminder"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReminder1" Width="25%" TabIndex="-1" runat="server"
                                SkinID="Logistic_Text_ReadOnly_WithoutWidth">
                             </telerik:RadTextBox>
                            <asp:Label ID="lblDays1" runat="server" Text="Days"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblReminder2Cap" runat="server" Text="2<sup>nd</sup> reminder"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReminder2" Width="25%" TabIndex="-1" runat="server"
                                SkinID="Logistic_Text_ReadOnly_WithoutWidth">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblDays2" runat="server" Text="Days"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblReminder3Cap" runat="server" Text="3<sup>rd</sup> reminder"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReminder3" Width="25%" TabIndex="-1" runat="server"
                                SkinID="Logistic_Text_ReadOnly_WithoutWidth">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblDays3" runat="server" Text="Days"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblUnderDeliveryToleranceCap" runat="server" Text="Under delivery tolerance"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtUnderDeliveryTolerance" Width="25%" TabIndex="-1"
                                runat="server" SkinID="Logistic_Text_ReadOnly_WithoutWidth">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblUnderDeliveryTolerancePercent" runat="server" Text="%"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblOverDeliveryToleranceCap" runat="server" Text="Over delivery tolerance"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOverDeliveryTolerance" Width="25%" TabIndex="-1"
                                runat="server" SkinID="Logistic_Text_ReadOnly_WithoutWidth">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblOverDeliveryTolerancePercent" runat="server" Text="%"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblMinimumDeliveryQuantityPercentageCap" runat="server" Text="Minimum delivery quantity"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtMinimumDeliveryQuantityPercentage" Width="25%"
                                TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly_WithoutWidth">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblMinimumDeliveryQuantityPercentage" runat="server" Text="%"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblStandardizingValueForDeliveryTimeVarianceCap" runat="server" Text="Standardizing delivery time variance"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtStandardizingValueForDeliveryTimeVariance" Width="25%"
                                TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly_WithoutWidth">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <asp:Panel ID="CompanyConfigDetail" runat="server" Visible="false">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader2" runat="server" Text="Item Company Configuration Information"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1">
                            </td>
                            <td class="TD3">
                            </td>
                            <td class="TD4">
                            </td>
                            <td class="TD5">
                            </td>
                            <td class="TD6">
                            </td>
                            <td class="TD1">
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblCompanyStdCost" runat="server" Text="Standard cost"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtCompanyStdCost" runat="server" SkinID="Logistic_Text_Mid"
                                    Type="Number" DataType="Decimal">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCompanyAvgStdCost" runat="server" Text="Avg. std. cost"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCompanyAvgStdCost" TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly_Mid">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblLotSeriesControl" runat="server" Text="Lot / Series control"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbLotSeriesControl" runat="server"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbLotSeriesControl_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblLotNumberingSystem" runat="server" Text="Lot numbering system"></asp:Label>
                            </td>
                            <td colspan="">
                                <telerik:RadComboBox SkinID="Pages_Combo" Enabled="false" ID="cmbLotNumberingSystem"
                                    runat="server" AutoPostBack="true" HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbLotNumberingSystem_SelectedIndexChanged">
                                    <HeaderTemplate>
                                    </HeaderTemplate>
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
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtLotNoSystem" TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblSerialNumberingSystem" runat="server" Text="Serial numbering system"></asp:Label>
                            </td>
                            <td colspan="1">
                                <telerik:RadComboBox SkinID="Pages_Combo" Enabled="false" ID="cmbSerialNumberingSystem"
                                    runat="server" AutoPostBack="true" HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbSerialNumberingSystem_SelectedIndexChanged">
                                    <HeaderTemplate>
                                    </HeaderTemplate>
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
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSerialNoSystem" TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>
    </asp:Panel>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" TabIndex="7" OnClick="btnSave_Click" CommandName="Save_Granted" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" TabIndex="8" CommandName="Clear" />
                    <asp:Button ID="btnDelete" runat="server" TabIndex="9" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete_Granted" OnClick="btnDelete_Click" />
                    <asp:Button ID="btnRefresh" Visible="false" runat="server" TabIndex="8" Text="Refresh"
                        CssClass="Operation_Button" Width="45px" CommandName="Refresh" OnClick="btnRefresh_Click" />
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
                        <asp:ValidationSummary ID="vSummary" runat="server" ShowMessageBox="true" ShowSummary="false"
                            DisplayMode="List" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvItem" runat="server" ControlToValidate="txtItemCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvPurchasingValueKeyCode" runat="server" ControlToValidate="txtPurchasingValueKeyCode"
            Display="None" ErrorMessage="*" Visible="false" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
<script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
</body>
</html>
