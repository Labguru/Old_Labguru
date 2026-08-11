<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_wm_MWarehouse.aspx.cs"
    Inherits="DentaSoft.WarehouseManagement.pg_wm_MWarehouse" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
<body id="body1" runat="server">
    <form id="frmWarehouse" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" UpdatePanelsRenderMode="Inline" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnWarehouse">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCostCenterCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCostCenter">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="WAREHOUSE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlWarehouse" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCode" runat="server" AutoCompleteType="Disabled"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnWarehouse" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnWarehouse_Click" TabIndex="-1" />
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox SkinID="Logistic_Text" ID="txtDescription" runat="server" AutoCompleteType="Disabled"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                            </td>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr style="display:none;">
                            <td></td>
                            <td>
                                <asp:Label ID="lblEstablishmentDate" runat="server" Text="Establishment date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td class="calendar">
                                <asp:TextBox ID="txtEstablishmentDate" runat="server" ValidationGroup="SavingValidation"
                                    AutoPostBack="true"   SkinID="Logistic_TextBox_For_Date"
                                    TabIndex="4" />
                                <asp:Calendar ID="calEstablishmentDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                    ></asp:Calendar>
                                <asp:PopupControlExtender ID="pceEstablishmentDate" runat="server" TargetControlID="txtEstablishmentDate"
                                    PopupControlID="calEstablishmentDate" BehaviorID="EstablishmentDate" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td style="display:none;">
                                <asp:CheckBox ID="chkStockismanagedinsubdivision" runat="server" Text="Stock is managed in storage section"
                                    SkinID="CheckBox_NotAvalilableSearchFieldIndicator" TabIndex="5" />
                            </td>
                            <td>
                                <asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" TabIndex="6" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblCostCenterCode" runat="server" Text="Cost center" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCostCenterCode" runat="server"
                                    AutoPostBack="true" OnTextChanged="txtCostCenterCode_TextChanged" TabIndex="-1"
                                    AutoCompleteType="Disabled" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCostCenter" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCostCenter_Click" TabIndex="-1" Visible="false" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCostCenter" runat="server" SkinID="Logistic_Text_ReadOnly"
                                    TabIndex="-1" AutoCompleteType="Disabled" Visible="false">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display:none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Address & Contact Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadTabStrip ID="rdtabDetailInformation" runat="server" MultiPageID="rdmulpageDetailInformation"
                                SkinID="Logistic_RadTabStrip" SelectedIndex="0">
                                <Tabs>
                                    <telerik:RadTab Text="Address Information" PageViewID="pgvAddressClass" TabIndex="6">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Contact Information" PageViewID="pgvContactClass" TabIndex="10">
                                    </telerik:RadTab>
                                </Tabs>
                            </telerik:RadTabStrip>
                            <telerik:RadMultiPage ID="rdmulpageDetailInformation" runat="server" SelectedIndex="0"
                                Height="300px" SkinID="Logistic_MultiPage">
                                <telerik:RadPageView ID="pgvAddressClass" runat="server" SkinID="Logistic_RadPageView_Without_Border"
                                    Selected="true">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAddressclass" runat="server" Text="Address template"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                                    SkinID="Logistic_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="700px" TabIndex="6">
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                    <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'></asp:HiddenField>
                                                                    <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                                </td>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:CheckBox ID="ckValidationFailed" Enabled="false" runat="server" Checked='<%# Eval("ValidationFailed")%>'
                                                                        Visible="false" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblAddressclassDescription" runat="server" Text="Description"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtAddressClassDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnAddressClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                    OnClick="imgbtnAddressClassCancel_OnClick" TabIndex="9" />
                                                <asp:ImageButton ID="imgbtnAddressClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                                    OnClick="imgbtnAddressClassConfirm_OnClick" TabIndex="8" />
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdAddressInformation" runat="server" OnNeedDataSource="grdAddressInformation_NeedDataSource"
                                        OnPreRender="grdAddressInformation_PreRender" OnItemDataBound="grdAddressInformation_ItemDataBound"
                                        AllowMultiRowEdit="true" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="260px" TabIndex="7">
                                        <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" HeaderStyle-HorizontalAlign="Center"
                                            HeaderStyle-VerticalAlign="Middle">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <%--   <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                HeaderStyle-Width="250px" DataType="System.String">
                                                <EditItemTemplate>
                                                    <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="LogisticSkin"
                                                        EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                    </telerik:RadTextBox>
                                                    <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                        runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                        Skin="LogisticSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                        Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                        IncrementSettings-InterceptMouseWheel="false">
                                                    </telerik:RadNumericTextBox>
                                                    <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="LogisticSkin"
                                                        EnableEmbeddedSkins="false" Width="100%">
                                                    </telerik:RadDatePicker>
                                                    <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="LogisticSkin"
                                                        EnableEmbeddedSkins="false" Width="100%">
                                                    </telerik:RadComboBox>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>
                                                --%>
                                                <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                    HeaderStyle-Width="250px" DataType="System.String">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="LogisticSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                        <telerik:RadTextBox ID="txtNumberValue" Visible="false" runat="server" DataType="System.Int32"
                                                            Skin="AdminSkin" SkinID="Text_Mid_AllowOnlyPositive_ForAddress" EnableEmbeddedSkins="false"
                                                            Width="100%">
                                                        </telerik:RadTextBox>
                                                        <asp:PopupControlExtender ID="pceAddressDateTimeValue" runat="server" PopupControlID="pnlAddressDateTimeValue"
                                                            TargetControlID="txtDateTimeValue" BehaviorID="AddressDateTimeValue">
                                                        </asp:PopupControlExtender>
                                                        <asp:TextBox ID="txtDateTimeValue" Visible="false" runat="server" SkinID="Logistic_TextBox_For_Date"
                                                            Text='<%# Eval("DateValue")%>' OnTextChanged="txtAddressDateTimeValue_TextChanged"
                                                            AutoPostBack="true">
                                                        </asp:TextBox>
                                                        <asp:Panel ID="pnlAddressDateTimeValue" runat="server" Style="display: none">
                                                            <table>
                                                                <tr>
                                                                    <td class="calendar">
                                                                        <asp:Calendar ID="calAddressDateTimeValue" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                                                            OnSelectionChanged="calAddressDateTimeValue_SelectionChanged" OnVisibleMonthChanged="calAddressDateTimeValue_VisibleMonthChanged"></asp:Calendar>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="LogisticSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadComboBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="70px"
                                                    HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="LogisticSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                    Visible="false" />
                                                <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                    UniqueName="AttributeFormatTypeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="50px"
                                                    UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                    UniqueName="AttributeValidRangeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                    UniqueName="ClassDetailInformationID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                    UniqueName="ClassManagementID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                    UniqueName="ClassAttributeID" Visible="false" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgvContactClass" runat="server" SkinID="Logistic_RadPageView_Without_Border">
                                    <table class="PanelTable">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblContactClassCode" runat="server" Text="Contact template"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox ID="cmbContact" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbContact_SelectedIndexChanged"
                                                    SkinID="Logistic_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="700px" TabIndex="11">
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                    <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'></asp:HiddenField>
                                                                </td>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:CheckBox ID="ckValidationFailed" Enabled="false" runat="server" Checked='<%# Eval("ValidationFailed")%>'
                                                                        Visible="false" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblContactClassDescription" runat="server" Text="Description"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtContactClassDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnContactClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                    OnClick="imgbtnContactClassCancel_OnClick" TabIndex="14" />
                                                <asp:ImageButton ID="imgbtnContactClassConfirm" runat="server" ImageUrl="../Image/AddRecord.gif"
                                                    OnClick="imgbtnContactClassConfirm_OnClick" TabIndex="13" />
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdContactInformation" runat="server" OnNeedDataSource="grdContactInformation_NeedDataSource"
                                        OnPreRender="grdContactInformation_PreRender" OnItemDataBound="grdContactInformation_ItemDataBound"
                                        AllowMultiRowEdit="true" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="260px" TabIndex="12">
                                        <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" HeaderStyle-HorizontalAlign="Center"
                                            HeaderStyle-VerticalAlign="Middle">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <%--  <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                HeaderStyle-Width="250px" DataType="System.String">
                                                <EditItemTemplate>
                                                    <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="LogisticSkin"
                                                        EnableEmbeddedSkins="false">
                                                    </telerik:RadTextBox>
                                                    <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                        runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                        Skin="LogisticSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                        SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="false">
                                                    </telerik:RadNumericTextBox>
                                                    <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="LogisticSkin"
                                                        EnableEmbeddedSkins="false">
                                                    </telerik:RadDatePicker>
                                                    <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="LogisticSkin"
                                                        EnableEmbeddedSkins="false">
                                                    </telerik:RadComboBox>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>
                                                --%>
                                                <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                    HeaderStyle-Width="250px" DataType="System.String">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="LogisticSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadTextBox>
                                                        <telerik:RadTextBox ID="txtNumberValue" Visible="false" runat="server" DataType="System.Int32"
                                                            Skin="AdminSkin" SkinID="Text_Mid_AllowOnlyPositive_ForAddress" EnableEmbeddedSkins="false"
                                                            Width="100%">
                                                        </telerik:RadTextBox>
                                                        <asp:PopupControlExtender ID="pceContactDateTimeValue" runat="server" PopupControlID="pnlContactDateTimeValue"
                                                            TargetControlID="txtDateTimeValue" BehaviorID="ContactDateTimeValue">
                                                        </asp:PopupControlExtender>
                                                        <asp:TextBox ID="txtDateTimeValue" Visible="false" runat="server" SkinID="Logistic_TextBox_For_Date"
                                                            Text='<%# Eval("DateValue")%>' OnTextChanged="txtContactDateTimeValue_TextChanged"
                                                            AutoPostBack="true">
                                                        </asp:TextBox>
                                                        <asp:Panel ID="pnlContactDateTimeValue" runat="server" Style="display: none">
                                                            <table>
                                                                <tr>
                                                                    <td class="calendar">
                                                                        <asp:Calendar ID="calContactDateTimeValue" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                                                            OnSelectionChanged="calContactDateTimeValue_SelectionChanged"  ></asp:Calendar>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="LogisticSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadComboBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="Language" HeaderStyle-Width="100px" HeaderText="Language"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="LogisticSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadTextBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                    Visible="false" />
                                                <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                    UniqueName="AttributeFormatTypeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                                    UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                    UniqueName="AttributeValidRangeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                    UniqueName="ClassDetailInformationID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                    UniqueName="ClassManagementID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                    UniqueName="ClassAttributeID" Visible="false" />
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
        <div class="Control_Holder_Head" style="display:none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader4" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    TabIndex="16" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="23"></asp:LinkButton>
                        <%--<telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="24">
                    </telerik:RadNumericTextBox>--%>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                            TabIndex="24" AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="25"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="26"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="17" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="18" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="19" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete"  TabIndex="20" OnClick="btnDelete_Click"/>
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="21" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="22" OnClick="btnLanguage_Click" />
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
            </table>
        </telerik:RadToolTip>
        <%-- <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="Label10" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>         
        </asp:Panel>
    </form>
</body>
</html>
