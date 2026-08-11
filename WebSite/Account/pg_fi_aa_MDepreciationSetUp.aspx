<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_aa_MDepreciationSetUp.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_aa_MDepreciationSetUp" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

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
 
</head>
<body id="body1" runat="server">
    <form id="frmMDepreciationRuleSetup" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="DEPRECIATION RULE SETUP"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image"/>
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/ServiceManagement_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                            &nbsp;
                        </td>
                        <td class="TD3">
                            <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td class="TD4">
                            <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Finance_Text_Mid">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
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
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Finance_Text_Max">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblAssetClassDefinition" runat="server" Text="Asset class definition"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAssetClassDefinition" runat="server" SkinID="Finance_Text_Mid"
                                OnTextChanged="txtAssetClassDefinition_TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnAssetClassDefinition" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvAssetClassDefinition" runat="server" ControlToValidate="txtAssetClassDefinition"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtAssetClassDefinitionDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfAssetClassDefinition" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDepreciationRate" runat="server" Text="Depreciation rate (%)" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtDepreciationRate" runat="server" SkinID="Finance_Text_Mid">
                            </telerik:RadNumericTextBox>
                            <asp:RequiredFieldValidator ID="rqfvDepreciationRate" runat="server" ControlToValidate="txtDepreciationRate"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblBasis" runat="server" Text="Basis" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbBasis" runat="server" SkinID="Finance_Combo">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvBasis" runat="server" ControlToValidate="cmbBasis"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDepreciationMethod" runat="server" Text="Depreciation method" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbDepreciationMethod" runat="server" SkinID="Finance_Combo"
                               >
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvDepreciationMethod" runat="server" ControlToValidate="cmbDepreciationMethod"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblEffectiveFrom" runat="server" Text="Effective from" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpEffectiveFrom" runat="server" SkinID="Finance_DTP">
                            </telerik:RadDatePicker>
                            <asp:RequiredFieldValidator ID="rqfvEffectiveFrom" runat="server" ControlToValidate="dtpEffectiveFrom"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32">
                            

                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:ImageButton ID="imgbtnLanguageSetting" runat="server" ImageUrl="../Image/language.bmp"
                            OnClientClick="Open_Language_Setting_Window();" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" onclick="btnClear_Click" CommandName="Clear" />
                        <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
        </div>
    </telerik:RadAjaxPanel>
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
                    <asp:Label ID="lblUserInformation" runat="server" Text="This activity allows you to create depreciation categories, depreciation rule and assign depreciaton rule to the depreciation category. The depreciation rules are a combination of depreciation properties defined for an asset class, which will be assigned to a depreciation category. Based on the depreciation rule set, depreciation will be calculated for the assets."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    </form>
</body>
</html>
