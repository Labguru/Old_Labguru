<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_TOpeningBalanceDocument.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_TOpeningBalanceDocument" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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

    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmOpeningBalanceDocument" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" OnAjaxRequest="ajxmngr_AjaxRequest" runat="server"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="false" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl ControlID="grdOpeningBalanceDocumentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtModuleCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOpeningBalanceDocumentInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <%--
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />--%>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDebitBaseamount" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditbaseamount" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOpeningBalanceDocumentInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <%--<telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />--%>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOpeningBalanceDocumentInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDebitBaseamount" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditbaseamount" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOpeningBalanceDocumentInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDisplayAmount" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdOpeningBalanceDocumentInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOpeningBalanceDocumentInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDebitBaseamount" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCreditbaseamount" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="OPENING BALANCE DOCUMENT INFORMATION"
                        SkinID="ScreenInformation" class="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <asp:Panel ID="pnlHeader" runat="server">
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
                            <asp:Label ID="lblSupplierCode" runat="server" Text="Supplier" SkinID="RequiredField"
                                Visible="false"></asp:Label>
                            <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"
                                Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtModuleCode" runat="server"
                                SkinID="Logistic_Text_Mid" AutoPostBack="true" OnTextChanged="txtModuleCode_TextChanged"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgSupplierCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgSupplierCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfModuleID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" TabIndex="-1" ID="txtModuleDescription"
                                runat="server" SkinID="Logistic_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Opening Balance Document Detail Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <%-- <asp:Panel ID="pnlDetail" runat="server">--%>
                <br />
                <telerik:RadGrid ID="grdOpeningBalanceDocumentInformation" runat="server" SkinID="Logistic_Grid_Without_Height"
                    Height="300px" OnPreRender="grdOpeningBalanceDocumentInformation_PreRender" OnNeedDataSource="grdOpeningBalanceDocumentInformation_NeedDataSource"
                    OnItemCreated="grdOpeningBalanceDocumentInformation_ItemCreated" OnItemDataBound="grdOpeningBalanceDocumentInformation_ItemDataBound"
                    ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdOpeningBalanceDocumentInformation_ItemCommand"
                    OnCustomAggregate="grdOpeningBalanceDocumentInformation_CustomAggregate" Width="600%">
                    <MasterTableView CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <table id="tblCommandItem" runat="server">
                                <tr>
                                    <td>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdOpeningBalanceDocumentInformation)" TabIndex="2">
                                        </asp:LinkButton>
                                    </td>
                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Ref. Doc. Type : " runat="server"
                                        Font-Bold="true" SkinID="NoSkin"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </CommandItemTemplate>
                        <%--<CommandItemTemplate>
                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                            onkeydown="AddNewRow(grdOpeningBalanceDocumentInformation)" TabIndex="2">
                        </asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lblFixedColumnText" Text="Selected Ref. Doc. Type : " runat="server"
                            SkinID="No_Skin"></asp:Label>
                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                    </CommandItemTemplate>--%>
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
                            <telerik:GridNumericColumn DataField="OpeningBalanceDocumentID" UniqueName="OpeningBalanceDocumentID"
                                HeaderText="OpeningBalanceDocumentID" HeaderStyle-Width="150px" Visible="false"
                                DataType="System.Int32">
                            </telerik:GridNumericColumn>
                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" HeaderText="ReferenceID"
                                HeaderStyle-Width="150px" Visible="false" DataType="System.Int32">
                            </telerik:GridNumericColumn>
                            <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="150px" Visible="false"
                                DataType="System.Int32">
                            </telerik:GridNumericColumn>
                            <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                HeaderStyle-Width="150px" Visible="false" DataType="System.Int32">
                            </telerik:GridNumericColumn>
                            <telerik:GridDropDownColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID#"
                                HeaderText="Ref. Doc. Type" HeaderStyle-Width="150px" DataType="System.Int32"
                                DataSourceID="dsRefDocSoftwareSubComponentID" ListValueField="SoftwaresubcomponentID"
                                ListTextField="Description" HeaderStyle-Font-Bold="true">
                            </telerik:GridDropDownColumn>
                            <telerik:GridBoundColumn DataField="RefDocSoftwareSubComponent" UniqueName="RefDocSoftwareSubComponent"
                                HeaderText="RefDocSoftwareSubComponent" HeaderStyle-Width="150px" Visible="false"
                                DataType="System.String">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="RefDocNumber" UniqueName="RefDocNumber#" HeaderText="Ref. Doc. No."
                                DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridDateTimeColumn DataField="ReferenceDocDate" UniqueName="ReferenceDocDate#" HeaderText="Ref. Doc. Date"
                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                DataFormatString="{0:dd-MM-yyyy}">
                            </telerik:GridDateTimeColumn>
                            <%-- <telerik:GridTemplateColumn HeaderText="Ref. Doc. Date" DataField="ReferenceDocDate"
                            UniqueName="ReferenceDocDate#" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" HeaderStyle-Font-Bold="true">
                            <ItemTemplate>
                                <asp:TextBox ID="txtRefDocDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                    ReadOnly="true" Style="border: none;" Text='<%# Eval("ReferenceDocDate")%>'>
                                </asp:TextBox>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:PopupControlExtender ID="pceRefDocDate" runat="server" PopupControlID="pnlRefDocDate"
                                    TargetControlID="txtRefDocDate" BehaviorID="RefDocDate">
                                </asp:PopupControlExtender>
                                <asp:TextBox ID="txtRefDocDate" runat="server" MaxLength="10" SkinID="Finance_TextBox_For_Date"
                                    Text='<%# Eval("ReferenceDocDate")%>' OnTextChanged="txtRefDocDate_TextChanged"
                                    AutoPostBack="true">
                                </asp:TextBox>
                                <asp:Panel ID="pnlRefDocDate" runat="server" Style="display: none">
                                    <table>
                                        <tr>
                                            <td class="calendar">
                                                <asp:Calendar ID="calRefDocDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                                    OnSelectionChanged="calRefDocDate_SelectionChanged" OnVisibleMonthChanged="calRefDocDate_VisibleMonthChanged">
                                                </asp:Calendar>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </EditItemTemplate>
                        </telerik:GridTemplateColumn>--%>
                            <telerik:GridDateTimeColumn DataField="RefDocDueDate" UniqueName="RefDocDueDate" PickerType="DatePicker"
                                HeaderText="Ref. Doc. Due Date" DataType="System.DateTime" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Bold="true" DataFormatString="{0:dd-MM-yyyy}" Visible="false">
                            </telerik:GridDateTimeColumn>
                            <%--<telerik:GridTemplateColumn HeaderText="Ref. Doc. Due Date" DataField="RefDocDueDate"
                            UniqueName="RefDocDueDate#" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" HeaderStyle-Font-Bold="true">
                            <ItemTemplate>
                                <asp:TextBox ID="txtRefDocDueDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                    ReadOnly="true" Style="border: none;" Text='<%# Eval("RefDocDueDate")%>'>
                                </asp:TextBox>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:PopupControlExtender ID="pceRefDocDueDate" runat="server" PopupControlID="pnlRefDocDueDate"
                                    TargetControlID="txtRefDocDueDate" BehaviorID="RefDocDueDate">
                                </asp:PopupControlExtender>
                                <asp:TextBox ID="txtRefDocDueDate" runat="server" MaxLength="10" SkinID="Finance_TextBox_For_Date"
                                    Text='<%# Eval("RefDocDueDate")%>' OnTextChanged="txtRefDocDueDate_TextChanged"
                                    AutoPostBack="true">
                                </asp:TextBox>
                                <asp:Panel ID="pnlRefDocDueDate" runat="server" Style="display: none">
                                    <table>
                                        <tr>
                                            <td class="calendar">
                                                <asp:Calendar ID="calRefDocDueDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                                    OnSelectionChanged="calRefDocDueDate_SelectionChanged" OnVisibleMonthChanged="calRefDocDueDate_VisibleMonthChanged">
                                                </asp:Calendar>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </EditItemTemplate>
                        </telerik:GridTemplateColumn>--%>
                            <telerik:GridBoundColumn DataField="RefDocEntryNumber" UniqueName="RefDocEntryNumber"
                                HeaderText="Ref. Doc. Entry No." DataType="System.String" HeaderStyle-Width="150px"
                                ItemStyle-HorizontalAlign="Left" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="RefDocEntryNumber1" UniqueName="RefDocEntryNumber1"
                                HeaderText="Doc. No." DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currency"
                                HeaderStyle-Width="150px" DataType="System.Byte" DataSourceID="dtsCurrency" ListValueField="currencyid"
                                ListTextField="ISOCode" HeaderStyle-Font-Bold="true" Visible="false">
                            </telerik:GridDropDownColumn>
                            <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                DataType="System.String" HeaderStyle-Width="150px" Visible="false">
                            </telerik:GridBoundColumn>
                            <%--<telerik:GridNumericColumn DataField="ExchangeRate" UniqueName="ExchangeRate#" HeaderText="Exchange Rate"
                            HeaderStyle-Width="150px" DataType="System.Decimal" HeaderStyle-Font-Bold="true">
                        </telerik:GridNumericColumn>--%>
                            <telerik:GridBoundColumn DataField="ExchangeRate" UniqueName="ExchangeRate#" HeaderText="Ex. Rate"
                                DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                HeaderStyle-Width="60px" Visible="false" />
                            <%--<telerik:GridNumericColumn DataField="RefDocAmount" UniqueName="RefDocAmount#" HeaderText="Ref. Doc. Amount"
                            HeaderStyle-Width="150px" DataType="System.Decimal" HeaderStyle-Font-Bold="true">
                        </telerik:GridNumericColumn>--%>
                            <telerik:GridBoundColumn DataField="RefDocAmount" UniqueName="RefDocAmount#" HeaderText="Invoice Amount"
                                DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true"
                                HeaderStyle-Width="110px" />
                            <%--<telerik:GridNumericColumn DataField="RefDocBalanceAmount" UniqueName="RefDocBalanceAmount#"
                            HeaderText="Ref. Doc. Balance Amount" Aggregate="Custom" FooterText="Total. Bal.Amt. (Local) "
                            DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right" HeaderStyle-Font-Bold="true">
                        </telerik:GridNumericColumn>--%>
                            <telerik:GridBoundColumn DataField="RefDocBalanceAmount" UniqueName="RefDocBalanceAmount"
                                HeaderText="Balance Amount" DataType="System.Decimal" HeaderStyle-Width="100px"
                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                Aggregate="Custom" FooterText="Total. Bal.Amt. (Local) " FooterStyle-HorizontalAlign="Right"
                                FooterStyle-Width="250px" FooterStyle-VerticalAlign="Top" />
                            <telerik:GridDropDownColumn DataField="CreditDebitID" UniqueName="CreditDebitID"
                                HeaderText="Dr./Cr." DataType="System.Byte" HeaderStyle-Width="80px" ItemStyle-Width="80px"
                                DataSourceID="dtsCreditDebit" ListValueField="CreditDebitID" ListTextField="description"
                                HeaderStyle-Font-Italic="true">
                            </telerik:GridDropDownColumn>
                            <telerik:GridBoundColumn DataField="CreditDebit" UniqueName="CreditDebit" HeaderText="CreditDebit"
                                DataType="System.String" HeaderStyle-Width="150px" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID#" HeaderText="Company ID"
                                DataType="System.Int32" HeaderStyle-Width="150px" Visible="false">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="CompanyCode" UniqueName="CompanyCode@" HeaderText="Company Code"
                                DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Company" UniqueName="Company$" HeaderText="Company"  Visible="false"
                                DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn DataField="PurchasingOrganizationID" UniqueName="PurchasingOrganizationID"
                                HeaderText="PurchasingOrganizationID" DataType="System.Int32" HeaderStyle-Width="150px"
                                Visible="false">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="PurchasingOrganizationCode" UniqueName="PurchasingOrganizationCode@"
                                HeaderText="Purchasing Org. Code" DataType="System.String" HeaderStyle-Width="150px" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="PurchasingOrganization" UniqueName="PurchasingOrganization$$"
                                HeaderText="PurchasingOrganization" DataType="System.String" HeaderStyle-Width="250px"
                                HeaderStyle-Font-Italic="true" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                HeaderText="OU ID" DataType="System.Int32" HeaderStyle-Width="150px" Visible="false">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                                HeaderText="Org. Unit Code" DataType="System.String" HeaderStyle-Width="150px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit$$"  Visible="false"
                                HeaderText="Org. Unit" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn DataField="SalePersonEmployeeID" UniqueName="SalePersonEmployeeID"
                                HeaderText="OU ID" DataType="System.Int32" HeaderStyle-Width="150px" Visible="false">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="SalePersonEmployeeCode" UniqueName="SalePersonEmployeeCode@"  Visible="false"
                                HeaderText="Sales Person Employee Code" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="SalePersonEmployee" UniqueName="SalePersonEmployee$$"  Visible="false"
                                HeaderText="Sales Person Employee" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn DataField="CustomerSupplierBranchID" UniqueName="CustomerSupplierBranchID"
                                HeaderText="OU ID" DataType="System.Int32" HeaderStyle-Width="150px" Visible="false">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="CustomerSupplierBranchCode" UniqueName="CustomerSupplierBranchCode@"
                                HeaderText="Cust./Supplier Branch Code" DataType="System.String" HeaderStyle-Width="150px">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CustomerSupplierBranch" UniqueName="CustomerSupplierBranch"
                                HeaderText="Cust./Supplier Branch" DataType="System.String" HeaderStyle-Width="250px"
                                HeaderStyle-Font-Italic="true" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn DataField="Hidden_RefDocBalanceAmount" UniqueName="Hidden_RefDocBalanceAmount"
                                HeaderText="Hidden_RefDocBalanceAmount" Aggregate="Custom" Visible="false" DataType="System.Decimal"
                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right">
                            </telerik:GridNumericColumn>
                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                DataType="System.String" HeaderStyle-Width="200px" ItemStyle-Width="200">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                                DataType="System.String" HeaderStyle-Width="500px" ItemStyle-Width="500">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                ItemStyle-HorizontalAlign="Left" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="true" />
                            <telerik:GridCheckBoxColumn DataField="FromYearEnd" HeaderText="FromYearEnd" HeaderStyle-Width="50px"
                                UniqueName="FromYearEnd" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                Visible="false" />
                            <telerik:GridBoundColumn DataField="Ref" HeaderStyle-Width="50px" DataType="System.Boolean"
                                UniqueName="Ref" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                Visible="false" />
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
                <%-- </asp:Panel>--%>
            </div>
        </div>
        <asp:Panel ID="pnlDisplayAmount" runat="server">
            <table class="PanelTable">
                <tr>
                    <td class="TD1_1"></td>
                    <td class="TD1_2"></td>
                    <td class="TD1_3"></td>
                    <td class="TD1_4"></td>
                    <td class="TD1_5"></td>
                    <td class="TD1_6"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_8"></td>
                </tr>
                <tr>
               
                    <td>
                        <asp:Label ID="lblDebitBaseAmount" runat="server" Text="Debit amount"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtDebitBaseamount" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                            AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblCreditBaseAmount" runat="server" Text="Credit amount"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtCreditbaseamount" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                            AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td colspan="4">
                        <asp:Label ID="lblAlert" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" TabIndex="3" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save_Granted" />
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
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage" CssClass="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" SkinID="MetaCube_vSummary" ValidationGroup="SavingValidation" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:SqlDataSource ID="dtsCreditDebit" runat="server" OnInit="dtsCreditDebit_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dtsCurrency" runat="server" OnInit="dtsCurrency_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsRefDocSoftwareSubComponentID" runat="server" OnInit="dsRefDocSoftwareSubComponentID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dtsPartyTransactiontypeID" runat="server" OnInit="dtsPartyTransactiontypeID_Init"></asp:SqlDataSource>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvModule" runat="server" ControlToValidate="txtModuleCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>

    <script type="text/javascript" src="../scripts/collapsible_div.js"></script>

</body>
</html>
