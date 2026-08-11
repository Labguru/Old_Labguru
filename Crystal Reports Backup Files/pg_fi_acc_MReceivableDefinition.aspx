<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_MReceivableDefinition.aspx.cs"
    Inherits="DentaSoft.Finance.pg_fi_acc_MReceivableDefinition" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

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
    <form id="frmMRecivableAccountDefinition" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdAccountDefinationInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkOneTimeCustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountDefination" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignNumberingRangeAndOnetimeCustomer" />
                    <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER GROUP ACCOUNT DEFINTION"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlAccountDefination" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="true"
                                AutoCompleteType="Disabled" OnTextChanged="txtCode_TextChanged" TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCode_Click" TabIndex="-1" />
                            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            <asp:HiddenField ID="hdfCustomerGroupAccountDefinationID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Pages_Text" TabIndex="2"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Assign Numbering Range " SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlAssignNumberingRangeAndOnetimeCustomer" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingtype" runat="server" Text="Numbering system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingtype" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbNumberingtype_SelectedIndexChanged" HighlightTemplatedItems="true"
                                TabIndex="3">
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvNumberingtype" runat="server" ControlToValidate="cmbNumberingtype"
                                ErrorMessage="*" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingType" runat="server" SkinID="Pages_Text_ReadOnly">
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
                            &nbsp;
                        </td>
                        <td>
                            <asp:CheckBox ID="chkOneTimeCustomer" AutoPostBack="true" runat="server" Text="One time customer"
                                OnCheckedChanged="chkOneTimeCustomer_CheckedChanged" TabIndex="4" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Detail Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdAccountDefinationInformation" runat="server" SkinID="Pages_Grid_Without_Height"
                            Height="280px" OnPreRender="grdAccountDefinationInformation_PreRender" OnNeedDataSource="grdAccountDefinationInformation_NeedDataSource"
                            OnItemCreated="grdAccountDefinationInformation_ItemCreated" OnItemDataBound="grdAccountDefinationInformation_ItemDataBound"
                            OnItemCommand="grdAccountDefinationInformation_ItemCommand">
                            <MasterTableView CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="LinkButton2" runat="server" CommandName="InitInsert" Text="Add new record"
                                        onkeydown="AddNewRow(grdAccountDefinationInformation)" TabIndex="5">
                                    </asp:LinkButton>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Account: " runat="server" SkinID="No_Skin"></asp:Label>
                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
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
                                    <telerik:GridNumericColumn DataField="customerAccountDefinationDetailID" UniqueName="customerAccountDefinationDetailID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="customerAccountDefinationID" UniqueName="customerAccountDefinationID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridDropDownColumn DataField="AccountDefinationUsageTypeID" UniqueName="AccountDefinationUsageTypeID#"
                                        HeaderText="Usage" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true" DataType="System.Byte"
                                        ListTextField="Description" ListValueField="AccountDefinationUsageTypeID" DataSourceID="dsControlAccountType">
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="AccountDefinationUsageType" UniqueName="AccountDefinationUsageType"
                                        HeaderStyle-Font-Bold="true" HeaderStyle-Width="250px" DataType="System.String"
                                        Visible="false" />
                                    <telerik:GridNumericColumn DataField="ChartOfAccountID" UniqueName="ChartOfAccountID#"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="ChartOfAccountCode" UniqueName="ChartOfAccountCode@"
                                        HeaderText="Chart Of Account Code" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="ChartOfAccount" UniqueName="ChartOfAccount$"
                                        HeaderText="Chart Of Account" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currrency"
                                        HeaderStyle-Width="150px" DataType="System.Byte" DataSourceID="dsCurrency" ListValueField="CurrencyID"
                                        ListTextField="Description" HeaderStyle-Font-Bold="true">
                                    </telerik:GridDropDownColumn>
                                    <%--<telerik:GridTemplateColumn DataField="CurrencyID" HeaderText="Currency" UniqueName="CurrencyID#" HeaderStyle-Width="200px" Visible="true" > 
                                            <EditItemTemplate>
                                                <telerik:RadComboBox ID="cmbCurrency" runat="server" DataSourceID="dsCurrency" Width="200px" HighlightTemplatedItems="true"
                                                EnableEmbeddedSkins="false" Skin="PagesSkin" DataValueField="CurrencyID" DataTextField="ISOCode" SelectedValue='<%#Eval("CurrencyID") %>' > 
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblISOCodeCap" runat="server" Text="Code"></asp:Label>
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
                                                                <td style="width: 150px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>--%>
                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" Visible="false" />
                                    <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID#"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" UniqueName="GeneralLedgerAccountCode"
                                        HeaderText="Account Code" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount"
                                        HeaderText="Account" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom#"
                                        HeaderText="Effective From" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Bold="true">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" HeaderText="Effective To"
                                        DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px">
                                    </telerik:GridDateTimeColumn>
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                        CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="20"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="21">
                        <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                            AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                        CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="22"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="23"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="14" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="15" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="16" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="17" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="18" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="55px" CommandName="Language" TabIndex="19" />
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
    <asp:SqlDataSource ID="dsCurrency" runat="server" OnInit="dsCurrency_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsControlAccountType" runat="server" OnInit="dsControlAccountType_Init">
    </asp:SqlDataSource>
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
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="A Customer Group Account account is an account to which the transactions pertaining to the payments received / receivable from customers are posted. A customer group is a consolidation of customers which is normally based on their business activities. The “Maintain Receivable Account Definition” screen allows you to define customer group code for specific customer(s). You can also specify the financial period during which these defined accounts are effective. The receivables account code - customer group combination is unique for a financial period. The created customer groups are used in the “Maintain Customer” activity of the Customer component."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true" DestroyOnClose="true"
        VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    </form>
</body>
</html>
