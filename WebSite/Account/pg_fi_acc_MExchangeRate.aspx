<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_MExchangeRate.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_acc_MExchangeRate" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMExchangeRate" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbFromCurrency">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbFromCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEffectiveFromDate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnEffectiveFromDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEffectiveFromDate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdExchangerate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbFromCurrency" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- <telerik:AjaxSetting AjaxControlID="calEffectiveFromDate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlheader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExchangerate" UpdatePanelRenderMode="Inline" />                    
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="EXCHANGE RATE"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Finance_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlheader" runat="server">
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
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblEffectiveFromDate" runat="server" Text="Effective from" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker ID="txtEffectiveFromDate" runat="server" AutoPostBack="True"
                                OnSelectedDateChanged="txtEffectiveFromDate_OnSelectedDateChanged" SkinID="Finance_DTP"
                                TabIndex="1">
                            </telerik:RadDatePicker>
                        </td>--%>
                        <td class="calendar">
                            <asp:TextBox ID="txtEffectiveFromDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="1" />
                            <asp:Calendar ID="calEffectiveFromDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calEffectiveFromDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEffectiveFromDate" runat="server" TargetControlID="txtEffectiveFromDate"
                                PopupControlID="calEffectiveFromDate" BehaviorID="EffectiveFromDate" />
                            <asp:ImageButton ID="imgbtnEffectiveFromDate" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnEffectiveFromDate_click" TabIndex="2" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder">
        <%--<asp:Panel ID="pnlExchangeRate" runat="server">--%>
        <table class="PanelTable">
            <tr>
                <td>
                    <telerik:RadGrid ID="grdExchangerate" runat="server" SkinID="Finance_Grid_Without_Height"
                        Height="360px" OnNeedDataSource="grdExchangerate_NeedDataSource" OnItemDataBound="grdExchangerate_ItemDataBound"
                        OnPreRender="grdExchangerate_PreRender" OnItemCommand="grdExchangerate_ItemCommand"
                        ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCreated="grdExchangerate_ItemCreated">
                        <MasterTableView CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdExchangerate)" TabIndex="3">
                                </asp:LinkButton>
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
                                <telerik:GridBoundColumn DataField="AsOnDate" UniqueName="AsOnDate" HeaderText="As On Date"
                                    ReadOnly="true" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" Visible="false" HeaderStyle-Width="150px">
                                </telerik:GridBoundColumn>
                                <telerik:GridDropDownColumn DataField="FromCurrency" UniqueName="FromCurrency#" HeaderText="From"
                                    HeaderStyle-Width="70px" DataType="System.Byte" ListTextField="ISOCode" ListValueField="CurrencyID"
                                    DataSourceID="dsCurrencyID" HeaderStyle-Font-Bold="true">
                                </telerik:GridDropDownColumn>
                                <%--<telerik:GridTemplateColumn DataField="FromCurrency" HeaderText="From" UniqueName="FromCurrency#"
                                        HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true">
                                        <EditItemTemplate>
                                            <telerik:RadComboBox ID="cmbFromCurrency" runat="server" DataTextField="ISOCode" DataValueField="CurrencyID" 
                                            SkinID="Finance_Combo" DataSourceID="dsCurrencyID" Height="150px" AutoPostBack="true" OnSelectedIndexChanged="cmbFromCurrency_SelectedIndexChanged">
                                                <HeaderTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblISOCodeCap" runat="server" Text="ISO code"></asp:Label>
                                                            </td>
                                                            <td style="width: 150px; text-align: left;">
                                                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblISOCode" runat="server" Text='<%# Eval("ISOCode")%>'></asp:Label>
                                                            </td>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                <telerik:GridBoundColumn DataField="FromCurrencyDesc" UniqueName="FromCurrencyDesc"
                                    HeaderText="From Currency" DataType="System.String" HeaderStyle-Width="160px" />
                                <telerik:GridDropDownColumn DataField="ToCurrency" UniqueName="ToCurrency#" HeaderText="To"
                                    HeaderStyle-Width="70px" DataType="System.Byte" ListTextField="ISOCode" ListValueField="CurrencyID"
                                    DataSourceID="dsCurrencyID" HeaderStyle-Font-Bold="true">
                                </telerik:GridDropDownColumn>
                                <%--<telerik:GridTemplateColumn DataField="ToCurrency" HeaderText="To" UniqueName="ToCurrency#"
                                        HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true">
                                        <EditItemTemplate>
                                            <telerik:RadComboBox ID="cmbToCurrency" runat="server" DataTextField="ISOCode" DataValueField="CurrencyID" 
                                            SkinID="Finance_Combo" DataSourceID="dsCurrencyID" Height="150px" AutoPostBack="true" OnSelectedIndexChanged="cmbToCurrency_SelectedIndexChanged">
                                                <HeaderTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblISOCodeCap" runat="server" Text="ISO code"></asp:Label>
                                                            </td>
                                                            <td style="width: 150px; text-align: left;">
                                                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblISOCode" runat="server" Text='<%# Eval("ISOCode")%>'></asp:Label>
                                                            </td>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                <telerik:GridBoundColumn DataField="ToCurrencyDesc" UniqueName="ToCurrencyDesc" HeaderText="To Currency"
                                    DataType="System.String" HeaderStyle-Width="160px" />
                                <telerik:GridBoundColumn DataField="ExchangeRate" UniqueName="ExchangeRate#" HeaderText="Exch. Rate"
                                    HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true" DataType="System.Decimal"
                                    ItemStyle-HorizontalAlign="Right" />
                                <%--<telerik:GridTemplateColumn DataField="CurrencyID" HeaderText="From" UniqueName="CurrencyID"
                                        HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <EditItemTemplate>
                                            <telerik:RadComboBox ID="cmbFromCurrency" runat="server" DataTextField="ISOCode" DataValueField="CurrencyID" 
                                            SkinID="Finance_Combo" DataSourceID="dsCurrencyID" Height="150px">
                                                <%--<HeaderTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblISOCodeCap" runat="server" Text="ISO code"></asp:Label>
                                                            </td>
                                                            <td style="width: 150px; text-align: left;">
                                                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblISOCode" runat="server" Text='<%# Eval("ISOCode")%>'></asp:Label>
                                                            </td>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                <%--<telerik:GridNumericColumn DataField="ExchangeRate" UniqueName="ExchangeRate#" HeaderText="Exchange Rate"
                                        HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" DataType="System.Decimal"
                                        ItemStyle-HorizontalAlign="Right" />--%>
                                <telerik:GridBoundColumn DataField="TolerencePercentage" HeaderText="Tolerance %"
                                    DataType="System.Decimal" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right" />
                                <telerik:GridBoundColumn DataField="TolerenceLimit" HeaderText="Tolerance Limit"
                                    DataType="System.Decimal" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right" />
                                <telerik:GridCheckBoxColumn DataField="Latest" HeaderText="Latest" DataType="System.Boolean"
                                    Visible="false" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" ReadOnly="true"  UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                   DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                     HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" ReadOnly="true"  />
                                <telerik:GridNumericColumn DataField="TolerencePercentage_Old" HeaderText="Tolerance%"
                                    DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                    Visible="false" />
                                <telerik:GridNumericColumn DataField="TolerenceLimit_Old" HeaderText="Tolerance Limit"
                                    DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                    Visible="false" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </td>
            </tr>
        </table>
        <%--</asp:Panel>--%>
    </div>
    <table>
        <tr>
            <td>
                <asp:Label ID="lblNote" runat="server" Text=" Note : Exchange Rate Represents the number of units of the 'To Currency' exchanged to get one unit of 'From Currency' ."
                    SkinID="No_Skin" Font-Size="13px" Font-Names="Tahoma" ForeColor="BlueViolet"></asp:Label>
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="4" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="5" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="6" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="7" />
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
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="The “Maintain Exchange Rate” screen allows you to maintain exchange rates for various currencies. In this screen, you can specify effective date from, currency from, currency to, exchange rate, tolerance percentage, and tolerance limit. On Submit, the details are saved. You can view the details of the exchange rate for various combinations by clicking the “Get Details “ button."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:SqlDataSource ID="dsCurrencyID" runat="server" OnInit="dsCurrencyID_Init" SelectCommandType="Text">
    </asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvEffectiveFromDate" runat="server" ControlToValidate="txtEffectiveFromDate"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
