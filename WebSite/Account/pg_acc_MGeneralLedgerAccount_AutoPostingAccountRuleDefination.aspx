<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_acc_MGeneralLedgerAccount_AutoPostingAccountRuleDefination.aspx.cs"
    Inherits="DentaSoft.Account.pg_acc_MGeneralLedgerAccount_AutoPostingAccountRuleDefination"
    Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
    <form id="frmPostingaccountdefination" runat="server" defaultbutton="Button1">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        EnablePageHeadUpdate="False">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                        LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="Button1">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="Button1" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountRuleDefinationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountlDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountRuleDefinationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountlDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountRuleDefinationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountlDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountRuleDefinationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountlDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optControlaccounttype">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountRuleDefinationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountlDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optAutopostingaccounttype">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountRuleDefinationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountlDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAutopostingaccounttype">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountRuleDefinationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountlDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbControlaccounttype">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountRuleDefinationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountlDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdAccountDetailInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="POSTING ACCOUNT RULE DEFINATION"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" visible="false" src="../Image/history2.png" id="imgDataHistory" runat="server"
                    class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Finance_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlAccountRuleDefinationInformation" runat="server">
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
                            <td class="TD5">
                            </td>
                        </tr>
                        <%--<tr visible="false">
                            <td>
                                &nbsp;
                            </td>
                            <td colspan="2" align="right">--%>
                        <asp:RadioButton ID="optControlaccounttype" runat="server" AutoPostBack="true" GroupName="option1"
                            Visible="false" TextAlign="Right" OnCheckedChanged="optOption_CheckedChanged" />
                        <asp:Label ID="lblControlaccounttype" runat="server" Text="Control account type"
                            Visible="false"></asp:Label>
                        <%--</td>
                            <td colspan="3">--%>
                        <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbControlaccounttype" TabIndex="1"
                            runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbControlaccounttype_SelectedIndexChanged"
                            Visible="false">
                        </telerik:RadComboBox>
                        <%--/td>
                        </tr>--%>
                        <tr>
                            <%--<td>
                                &nbsp;
                            </td>--%>
                            <td colspan="2" align="right">
                                <asp:RadioButton ID="optAutopostingaccounttype" runat="server" AutoPostBack="true"
                                    Visible="false" GroupName="option1" TextAlign="Right" OnCheckedChanged="optOption_CheckedChanged"
                                    Checked="true" TabIndex="2" />
                                <asp:Label ID="lblAutopostingaccounttype" runat="server" Text="Auto. posting a\c. type"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbAutopostingaccounttype" TabIndex="3"
                                    runat="server" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="cmbAutopostingaccounttype_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader2" runat="server" SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"
                            Text="Detail Information" TabIndex="-1"></asp:Label>
                    </a>
                </h3>
                <div class="Control_Holder">
                    <asp:Panel ID="pnlAccountlDetailInformation" runat="server">
                        <table class="PanelTable">
                            <tr>
                                <td>
                                    <telerik:RadGrid ID="grdAccountDetailInformation" runat="server" SkinID="Finance_Grid_Without_Height"
                                        OnPreRender="grdAccountDetailInformation_PreRender" OnNeedDataSource="grdAccountDetailInformation_NeedDataSource"
                                        OnItemCreated="grdAccountDetailInformation_ItemCreated" OnItemDataBound="grdAccountDetailInformation_ItemDataBound"
                                        ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdAccountDetailInformation_ItemCommand"
                                        Height="350px">
                                        <MasterTableView Width="100%" CommandItemDisplay="Top">
                                            <%--<CommandItemTemplate>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                <asp:LinkButton ID="LinkButton2" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    onkeydown="AddNewRow(grdAccountDetailInformation)" TabIndex="4">
                                                </asp:LinkButton>
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="lblFixedColumnText" Text="Selected Account : " runat="server" SkinID="NoSkin"></asp:Label>
                                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin"></asp:Label>
                                            </CommandItemTemplate>--%>
                                            <CommandItemTemplate>
                                                <table id="tblCommandItem" runat="server">
                                                    <tr>
                                                        <td>
                                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                                onkeydown="AddNewRow(grdAccountDetailInformation)" TabIndex="4">
                                                            </asp:LinkButton>
                                                        </td>
                                                        <td>
                                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                            <asp:Label ID="lblFixedColumnText" Text="Selected Account : " runat="server" Font-Bold="true"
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
                                                <telerik:GridNumericColumn DataField="PostingAccountDefinationID" UniqueName="PostingAccountDefinationID"
                                                    HeaderText="PostingAccountDefinationID" Visible="false" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="ChartOfAccountID" UniqueName="ChartOfAccountID#"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="ChartOfAccountCode" UniqueName="ChartOfAccountCode@"
                                                    HeaderText="Chart Of Account Code" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                                <telerik:GridBoundColumn DataField="ChartOfAccount" UniqueName="ChartOfAccount$"
                                                    HeaderText="Chart Of Account" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                                <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID#"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" UniqueName="GeneralLedgerAccountCode"
                                                    HeaderText="Account Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount"
                                                    HeaderText="Account" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridNumericColumn DataField="AccountGroupID" UniqueName="AccountGroupID"
                                                    Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="AccountGroupCode" UniqueName="AccountGroupCode"
                                                    Visible="false" ReadOnly="true" HeaderText="Account Group Code" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AccountGroup" UniqueName="AccountGroup" HeaderText="Account Group"
                                                    Visible="false" ReadOnly="true" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currency"
                                                    DataType="System.Int16" HeaderStyle-Width="150px" DataSourceID="dsCurrency" ListTextField="ISOCode"
                                                    ListValueField="CurrencyID" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" ItemStyle-HorizontalAlign="Left"
                                                    HeaderText="Currency" HeaderStyle-Width="250px" DataType="System.String" Visible="false" />
                                                <%--<telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom#"
                                                    HeaderText="Effective From" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Bold="true" ItemStyle-VerticalAlign="Middle"
                                                     DataFormatString="{0:dd-MM-yyyy}" >
                                                </telerik:GridDateTimeColumn>
                                                <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" HeaderText="Effective To"
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle"  DataFormatString="{0:dd-MM-yyyy}" >
                                                </telerik:GridDateTimeColumn>--%>
                                              <%--  <telerik:GridTemplateColumn HeaderText="Effective From" DataField="EffectiveFrom"
                                                    UniqueName="EffectiveFrom#" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtEffectiveFrom" runat="server" SkinID="Finance_TextBox_For_Date"
                                                            ReadOnly="true" Style="border: none;" Text='<%# Eval("EffectiveFrom")%>'>
                                                        </asp:TextBox>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:PopupControlExtender ID="pceEffectiveFrom" runat="server" PopupControlID="pnlEffectiveFrom"
                                                            TargetControlID="txtEffectiveFrom" BehaviorID="EffectiveFrom">
                                                        </asp:PopupControlExtender>
                                                        <asp:TextBox ID="txtEffectiveFrom" runat="server" MaxLength="10" SkinID="Finance_TextBox_For_Date"
                                                            Text='<%# Eval("EffectiveFrom")%>' OnTextChanged="txtEffectiveFrom_TextChanged"
                                                            AutoPostBack="true">
                                                        </asp:TextBox>
                                                        <asp:Panel ID="pnlEffectiveFrom" runat="server" Style="display: none">
                                                            <table>
                                                                <tr>
                                                                    <td class="calendar">
                                                                        <asp:Calendar ID="calEffectiveFrom" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                                                            OnSelectionChanged="calEffectiveFrom_SelectionChanged" OnVisibleMonthChanged="calEffectiveFrom_VisibleMonthChanged"></asp:Calendar>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Effective To" DataField="EffectiveTo" UniqueName="EffectiveTo"
                                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.DateTime">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtEffectiveTo" runat="server" SkinID="Finance_TextBox_For_Date"
                                                            ReadOnly="true" Style="border: none;" Text='<%# Eval("EffectiveTo")%>'>
                                                        </asp:TextBox>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:PopupControlExtender ID="pceEffectiveTo" runat="server" PopupControlID="pnlEffectiveTo"
                                                            TargetControlID="txtEffectiveTo" BehaviorID="EffectiveTo">
                                                        </asp:PopupControlExtender>
                                                        <asp:TextBox ID="txtEffectiveTo" runat="server" MaxLength="10" SkinID="Finance_TextBox_For_Date"
                                                            Text='<%# Eval("EffectiveTo")%>' OnTextChanged="txtEffectiveTo_TextChanged" AutoPostBack="true">
                                                        </asp:TextBox>
                                                        <asp:Panel ID="pnlEffectiveTo" runat="server" Style="display: none">
                                                            <table>
                                                                <tr>
                                                                    <td class="calendar">
                                                                        <asp:Calendar ID="calEffectiveTo" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                                                            OnSelectionChanged="calEffectiveTo_SelectionChanged" OnVisibleMonthChanged="calEffectiveTo_VisibleMonthChanged"></asp:Calendar>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>--%>
                                                 <telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom#"
                                            HeaderText="Effective From" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Bold="true">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" HeaderText="Effective To"
                                            DataType="System.DateTime" HeaderStyle-Width="150px" DataFormatString="{0:dd-MM-yyyy}">
                                        </telerik:GridDateTimeColumn>
                                                <telerik:GridDateTimeColumn DataField="EffectiveFrom_Old" UniqueName="EffectiveFrom_Old"
                                                    HeaderText="Effective From Old" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Bold="true" ItemStyle-VerticalAlign="Middle"
                                                     DataFormatString="{0:dd-MM-yyyy}"  Visible="false">
                                                </telerik:GridDateTimeColumn>
                                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                                    HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" ReadOnly="true"/>
                                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"
                                                     HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
    <table class="OperationButton_Table">
        <tr>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                </asp:Panel>
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        SkinID="SalesDistribution_Operation_Button" ValidationGroup="SavingValidation"
                        OnClick="btnSave_Click" CommandName="Save" TabIndex="5" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" SkinID="SalesDistribution_Operation_Button" OnClick="btnClear_Click"
                        CommandName="Clear" TabIndex="6" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="Finance_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                        TabIndex="7" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="SalesDistribution_Operation_Button" CommandName="Refresh"
                        OnClick="btnRefresh_Click" TabIndex="8" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button" Visible="false"
                        Width="60px" CommandName="Language" TabIndex="9" />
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
                        <asp:ValidationSummary ID="vSummary" runat="server" SkinID="MetaCube_vSummary" ValidationGroup="SavingValidation" />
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
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" />
    <asp:Button runat="server" ID="Button1" Style="display: none;" />
    <asp:SqlDataSource ID="dsCurrency" runat="server" OnInit="dsCurrency_Init"></asp:SqlDataSource>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvControlaccounttype" runat="server" ControlToValidate="cmbControlaccounttype"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvAutopostingaccounttype" runat="server" ControlToValidate="cmbAutopostingaccounttype"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
