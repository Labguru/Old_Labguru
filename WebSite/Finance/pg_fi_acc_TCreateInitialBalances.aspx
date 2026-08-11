<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_TCreateInitialBalances.aspx.cs"
    Inherits="DentaSoft.Finance.pg_fi_acc_MOpeningBalance" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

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
    <form id="frmTCreateInitialBalance" runat="server" defaultbutton="btnrdwinClose">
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
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdInitialBalanceDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="Create Initial Balances"
                    CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <%-- <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image"/>--%>
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                            <asp:Label ID="lblAccountGroup" runat="server" Text="Account group"></asp:Label>
                        </td>
                        <td class="TD2">
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbAccountGroup" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td class="TD3">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td class="TD4">
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStatus" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td class="TD5">
                            <asp:Button ID="btnGetDetail" runat="server" CssClass="Button" Text="Get Detail"
                                OnClick="btnGetDetail_Click" />
                        </td>
                        <td class="TD6">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Initial Balance Detail" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel">
                </asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlGrid" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdInitialBalanceDetail" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
                                AllowMultiRowEdit="true" OnPreRender="grdInitialBalanceDetail_PreRender" OnNeedDataSource="grdInitialBalanceDetail_NeedDataSource"
                                OnItemCreated="grdInitialBalanceDetail_ItemCreated" OnItemDataBound="grdInitialBalanceDetail_ItemDataBound">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                            HeaderStyle-Width="50px" UniqueName="Select" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="AccountGroupID" UniqueName="AccountGroupID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="AccountGroupCode" UniqueName="AccountGroupCode@"
                                            HeaderText="Account Group Code" HeaderStyle-Width="100px" DataType="System.String"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                         <telerik:GridBoundColumn DataField="Status" UniqueName="Status"
                                            HeaderText="Status" HeaderStyle-Width="60px" DataType="System.String"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="AccountGroup" UniqueName="AccountGroup" HeaderText="Account Group"
                                            HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                            HeaderText="GeneralLedgerAccountID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" UniqueName="GeneralLedgerAccountCode"
                                            HeaderText="Code" HeaderStyle-Width="100px" DataType="System.String"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount"
                                            HeaderText="Account" HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridDropDownColumn DataField="CreditDebitID" UniqueName="CreditDebitID"
                                            HeaderText="Debit / Credit" HeaderStyle-Width="100px" DataType="System.String"
                                            ListTextField="Description" ListValueField="CreditDebitID" DataSourceID="dsCreditDebitID"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currency"
                                            HeaderStyle-Width="100px" DataType="System.String" ListTextField="Description"
                                            ListValueField="CurrencyID" DataSourceID="dsCurrencyID" HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            DataType="System.String" Visible="false" />
                                        <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount#" HeaderText="Amount"
                                            DataType="System.Decimal" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn DataField="BaseAmount" UniqueName="BaseAmount#" HeaderText="Base Amount"
                                            DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn DataField="Hidden_Amount" UniqueName="Hidden_Amount" HeaderText="Hidden_Amount"
                                            DataType="System.Decimal" Visible="false" />
                                        <telerik:GridNumericColumn DataField="Hidden_BaseAmount" UniqueName="Hidden_BaseAmount"
                                            HeaderText="Hidden_BaseAmount" DataType="System.Decimal" Visible="false" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="125px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="125px"
                                            HeaderStyle-Font-Italic="true" />
                                         <telerik:GridNumericColumn DataField="statusID" UniqueName="statusID" HeaderText="statusID"
                                            DataType="System.Decimal" Visible="false" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
                <table border="0">
                    <asp:Panel ID="pnlAccountAmount" runat="server">
                        <tr>
                            <td class="TD1" colspan="3">
                                <asp:Label ID="lblAccountsAmountCap" runat="server" Text="Debit And Credit Amounts Total"></asp:Label>
                            </td>
                            <td class="TD1">
                                <telerik:RadNumericTextBox ID="txtAccountsAmount" runat="server" SkinID="Pages_Text_ReadOnly_Min"
                                    EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td class="TD3">
                                &nbsp;
                            </td>
                            <td class="TD4">
                                &nbsp;
                            </td>
                        </tr>
                    </asp:Panel>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize"
                        OnClick="btnSaveAndAuthorize_Click" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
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
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <%--   <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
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
    </telerik:RadToolTip>--%>
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Create Initial Balances"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:SqlDataSource ID="dsCurrencyID" runat="server" OnInit="dsCurrencyID_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsCreditDebitID" runat="server" OnInit="dsCreditDebitID_Init">
    </asp:SqlDataSource>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager> 
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
