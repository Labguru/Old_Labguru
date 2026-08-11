<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MItem_OUConfiguration.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MItem_OUConfiguration" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>


    <script src="../Scripts/Script.js" type="text/javascript"></script>

    

    <script src="../Scripts/SavingValidation.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
           
            
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmOUConfiguration" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdValidStorageLocation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode_">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidStorageLocation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <asp:HiddenField ID="hfItemID" runat="server" />
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="ITEM ORGANIZATION UNIT CONFIGURATION"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton_Top" runat="server">
                    <asp:Button ID="btnSave_Top" runat="server" TabIndex="-1" Text="Save" CssClass="Operation_Button"
                        Width="45px" SkinID="Logistic_Operation_Button" ValidationGroup="SavingValidation"
                        OnClick="btnSave_Click" CommandName="Save" />
                    <asp:Button ID="btnClear_Top" runat="server" TabIndex="-1" Text="Clear" CssClass="Operation_Button"
                        Width="45px" SkinID="Logistic_Operation_Button" OnClick="btnClear_Click" CommandName="Clear" />
                    <asp:Button ID="btnDelete_Top" runat="server" TabIndex="-1" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="Logistic_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete" />
                    <asp:Button ID="btnRefresh_Top" runat="server" TabIndex="-1" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="Logistic_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlMain" runat="server">
        <div class="Control_Holder_Head">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD2">
                    </td>
                    <td class="TD3">
                    </td>
                    <td class="TD4">
                    </td>
                    <td class="TD6">
                    </td>
                    <td class="TD5">
                    </td>
                </tr>
                <tr>
                    <td class="TD2">
                        &nbsp;
                    </td>
                    <td>
                        <asp:Label ID="lblItemTypeCap" runat="server" Text="Item type" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtItemType" runat="server" ReadOnly="true" SkinID="Logistic_Text_Mid">
                        </telerik:RadTextBox>
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemTypeDesc" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td class="TD2">
                    </td>
                    <td>
                        <asp:Label ID="lblItemCodeCap" runat="server" Text="Item" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtItemCode" runat="server" TabIndex="1" SkinID="Logistic_Text_Mid"
                            AutoPostBack="true" OnTextChanged="txtItemCode_TextChange">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnItem" OnClick="imgbtnItem_Click" TabIndex="-1" runat="server"
                            ImageUrl="../Image/Component_Search.png" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfItemID" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Organization unit" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtOrganizationUnitCode" TabIndex="2"
                            AutoPostBack="true" runat="server" OnTextChanged="txtOrganizationUnitCode_TextChanged">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnOUCode" OnClick="imgbtnOUCode_Click" TabIndex="-1" runat="server"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtOrganizationUnitDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblBasicInformation" runat="server" Text="Basic Information"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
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
                            <asp:Label ID="lblStockUOM" runat="server" Text="Stock UOM" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" TabIndex="3" ID="txtStockUOMCode"
                                runat="server" OnTextChanged="txtStockUOMCode__TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfStockUOMID" runat="server" />
                            <asp:HiddenField ID="hdfDecimalAllowed" runat="server" />
                            <asp:ImageButton ID="imgbtnStockUOM" OnClick="imgbtnStockUOM_Click" TabIndex="-1"
                                runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvStockUOMCode" runat="server" ControlToValidate="txtStockUOMCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtStockUOMDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:CheckBox ID="chkMaintainIndependentStdCost" runat="server" Enabled="false" />
                            &nbsp;
                            <asp:Label ID="lblMaintainIndependentStdCost" runat="server" Text="Maintain independent standard cost"
                                SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCostingMethod" runat="server" Text="Costing method" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="4" ID="cmbCostingMethod" runat="server">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvCostingMethod" runat="server" ControlToValidate="cmbCostingMethod"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblStdCost" runat="server" Text="Std Cost / Stock UOM" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox SkinID="Logistic_Text_Mid" TabIndex="5" ID="txtStdCost"
                                runat="server" MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSource" runat="server" Text="Source" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="6" ID="cmbSource" runat="server">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvSource" runat="server" ControlToValidate="cmbSource"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblUsage" runat="server" Text="Usage" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="7" ID="cmbUsage" runat="server">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvUsage" runat="server" ControlToValidate="cmbUsage"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblDefaultAllocationMethod" runat="server" Text="Default allocation"
                                SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="8" ID="cmbDefaultAllocationMethod"
                                runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblLotSeriesControl" runat="server" Text="Lot / Series control" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="9" ID="cmbLotSeriesControl"
                                runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbLotSeriesControl_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblLotNumberingSystem" runat="server" Text="Lot numbering system"
                                SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="10" Enabled="false" ID="cmbLotNumberingSystem"
                                runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSerialNumberingSystem" runat="server" Text="Serial no. system"
                                SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="11" Enabled="false" ID="cmbSerialNumberingSystem"
                                runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblTrackingBy" runat="server" Text="Tracking by" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="12" Enabled="false" ID="cmbTrackingBy"
                                runat="server">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSelfLife" runat="server" Text="Self life" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtSelfLifeDays" TabIndex="13" runat="server" SkinID="Logistic_Text_Mid"
                                MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td colspan="2">
                            &nbsp;&nbsp;&nbsp;&nbsp;
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="14" Enabled="false" ID="cmbSelfLife"
                                runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblStorageCondition" runat="server" Text="Storage condition" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtStorageCondition" TabIndex="15" runat="server"
                                SkinID="Logistic_Text_Mid" MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblMinRemainingSelfLife" runat="server" Text="Min. remaining life"
                                SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtMinRemainingSelfLife" TabIndex="16" runat="server"
                                SkinID="Logistic_Text_Mid" MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td colspan="2">
                            &nbsp;&nbsp;&nbsp;&nbsp;
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="17" ID="cmbMinRemainingSelfLife"
                                runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblTemperatureCondition" runat="server" Text="Temp. condition" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtTemperatureCondition" TabIndex="18" runat="server"
                                SkinID="Logistic_Text_Mid" MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblPlanningInformation" runat="server" Text="Planning Information"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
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
                            <asp:Label ID="lblPlanningType" runat="server" Text="Planning type" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="19" ID="cmbPlanningType" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblReorderActivityBy" runat="server" Text="Reorder activity by" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" TabIndex="20" ID="cmbReorderActivityBy"
                                runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblReorderLevel" runat="server" Text="Reorder level" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox SkinID="Logistic_Text_Mid" TabIndex="21" ID="txtReorderLevel"
                                runat="server" MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReorderQuantity" runat="server" Text="Reorder quantity" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtReorderQuantity" TabIndex="22" runat="server" SkinID="Logistic_Text_Mid"
                                MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblMinimumQuantity" runat="server" Text="Minimum quantity" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtMinimumQuantity" TabIndex="23" runat="server" SkinID="Logistic_Text_Mid"
                                MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblMaximumQuantity" runat="server" Text="Maximum quantity" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtMaximumQuantity" TabIndex="24" runat="server" SkinID="Logistic_Text_Mid"
                                MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td colspan="2">
                            <asp:CheckBox ID="chkStorageAllocationMandatory" TabIndex="25" runat="server" />
                            &nbsp;
                            <asp:Label ID="lblStorageAllocationMandatory" runat="server" Text="Storage allocation mandatory"></asp:Label>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblStandardPricing" runat="server" Text="Standard Pricing"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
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
                            <asp:Label ID="lblPurchaseUOM" runat="server" Text="Purchase UOM" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" TabIndex="26" ID="txtPurchaseUOMCode"
                                runat="server" OnTextChanged="txtPurchaseUOMCode_TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPurchaseUOMID" runat="server" />
                            <asp:ImageButton ID="imgbtnPurchaseUOM" OnClick="imgbtnPurchaseUOM_Click" TabIndex="-1"
                                runat="server" ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPurchaseUOMDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblStdUnitPurchasePrice" runat="server" Text="Std. purchase Price"
                                SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtStdUnitPurchasePrice" TabIndex="27" runat="server"
                                SkinID="Logistic_Text_Mid" MinValue="0" MaxValue="922337203685477.5807" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblStandardSupplier" runat="server" Text="Standard supplier" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" TabIndex="28" ID="txtStandardSupplierCode"
                                runat="server" OnTextChanged="txtStandardSupplierCode_TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfStandardSupplierID" runat="server" />
                            <asp:ImageButton ID="imgbtnStandardSupplier" OnClick="imgbtnStandardSupplier_Click"
                                TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtStandardSupplierDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblValidStorageLocation" Text="Valid Storage Location" runat="server"> </asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdValidStorageLocation" TabIndex="29" runat="server" SkinID="Logistic_Grid_NoAddRow"
                                AllowMultiRowEdit="true" OnNeedDataSource="grdValidStorageLocation_NeedDataSource"
                                OnPreRender="grdValidStorageLocation_PreRender">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="15px"
                                            HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdValidStorageLocation_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdValidStorageLocation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="SerialNo" Visible="false" UniqueName="SerialNo"
                                            HeaderText="Serial Number" ReadOnly="true" DataType="System.Int16" HeaderStyle-Width="100px"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridBoundColumn DataField="StorageLocationCode" UniqueName="StorageLocationCode"
                                            HeaderText="Storage Location Code" DataType="System.String" HeaderStyle-Width="150px"
                                            ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="StorageLocation" UniqueName="StorageLocation"
                                            HeaderText="Storage Location" DataType="System.String" HeaderStyle-Width="250px"
                                            ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="StorageLocation1" UniqueName="StorageLocation1"
                                            HeaderText="Storage Location (Org. Lang.)" DataType="System.String" HeaderStyle-Width="250px"
                                            ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="MinimumQuantity" HeaderText="Minimum Quantity"
                                            DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Top" />
                                        <telerik:GridNumericColumn DataField="MaximumQuantity" HeaderText="Maximum Quantity"
                                            DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Top" />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            DataType="System.String" ReadOnly="true" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            DataType="System.String" ReadOnly="true" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                             HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="150px" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </asp:Panel>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" TabIndex="30" CssClass="Operation_Button"
                        Width="45px" SkinID="Logistic_Operation_Button" ValidationGroup="SavingValidation"
                        OnClick="btnSave_Click" CommandName="Save" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" TabIndex="32" CssClass="Operation_Button"
                        Width="45px" SkinID="Logistic_Operation_Button" OnClick="btnClear_Click" CommandName="Clear" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" TabIndex="31" CssClass="Operation_Button"
                        Width="45px" SkinID="Logistic_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" TabIndex="33" CssClass="Operation_Button"
                        Width="55px" SkinID="Logistic_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click" />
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
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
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
                <td align="right" style="width: 20%">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td align="right" style="width: 35%">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="ITEM ORGANIZATION UNIT CONFIGURATION"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    </form>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
</body>
</html>
