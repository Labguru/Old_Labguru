<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TCreateInvoice.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TCreateInvoice" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
    <form id="frmBulkdelivery" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="False">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCreateInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnProcess">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlBulkdelivery" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCreateInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlBulkdelivery" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCreateInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSelect">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlBulkdelivery" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCreateInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                     <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbDeliverymode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDefaultcourierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfDefaultcourier" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultcourierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDefaultcourierdiscription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDeliverBoyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfdeliveryboyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDeliverBoyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDeliveryboy" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlsearchcriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCreateInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnProcess" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCreateInvoice">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCreateInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                    Text="CREATE INVOICE (LX)"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlBulkdelivery" runat="server">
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
                        <td class="TD2">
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
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                TabIndex="1" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode__TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnitCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbNumberingType" runat="server" HighlightTemplatedItems="true"
                            Visible="false">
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
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblTransactionNumber" runat="server" Text="Last Invoice no." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDeliveryprifx" runat="server" SkinID="Pages_Text_Withoutwidth" Visible="false"
                                Text="LX-" AutoCompleteType="Disabled" Width="21%" TabIndex="3"  >
                            </telerik:RadTextBox>
                            <telerik:RadNumericTextBox ID="txtTransNo" Visible="false" runat="server" SkinID="Pages_Tiny_TextBox"
                                NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="" TabIndex="4" ReadOnly="true">
                            </telerik:RadNumericTextBox>
                            <telerik:RadTextBox ID="txtDeliverysfix" runat="server" Visible="false" SkinID="Pages_Text_Withoutwidth"
                                AutoCompleteType="Disabled" Width="21%" TabIndex="5" ReadOnly="true" Text="/INVOICE"
                                >
                            </telerik:RadTextBox>
                              <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTransactionnumber" runat="server" ReadOnly="true"
                                                            AutoCompleteType="Disabled" TabIndex="6">
                                                        </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblTransctiondate" runat="server" Text="Invoice date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpTransactiondate" runat="server"
                                TabIndex="6">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Default Criteria" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlsearchcriteria" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD2">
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
                            <asp:Label ID="lblDeliveryMode" runat="server" Text="Delivery mode"  SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDeliverymode" runat="server" TabIndex="7"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbDeliverymode_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="DeliveryBoy" runat="server" Text="Delivery person"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDeliverBoyCode" runat="server" SkinID="Pages_Text_Mid"
                                ReadOnly="true" AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="8"
                                OnTextChanged="txtDeliverBoyCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDeliveryboyCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnDeliveryboy_Click" Enabled="false" />
                            <asp:HiddenField ID="hdfdeliveryboyID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDeliveryboy" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lbldefaultcourier" runat="server" Text="Courier"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDefaultcourierCode" runat="server" SkinID="Pages_Text_Mid"
                                OnTextChanged="txtDefaultcourierCode_TextChanged" AutoCompleteType="Disabled"
                                ReadOnly="true" AutoPostBack="true" TabIndex="9">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDefaultcourier" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnDefaultcourier_Click" TabIndex="-1" Enabled="false" />
                            <asp:HiddenField ID="hdfDefaultcourier" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDefaultcourierdiscription" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lbldefaulttracknum" runat="server" Text="Tracking no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtdefaulttrack" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                ReadOnly="true" TabIndex="10">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2" style="padding-right: 5%;" align="right">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="GetValidation" CommandName="GetDetail" OnClick="btnGetDetail_Click"
                                TabIndex="11" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblPrinter" runat="server" Text="Printer" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbPrinter" runat="server" TabIndex="8" Visible="false">
                          
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label3" runat="server" Text="Detail Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdCreateInvoice" runat="server" SkinID="Pages_Grid_NoAddRow"
                            GridLines="None" AllowMultiRowEdit="true" OnItemDataBound="grdCreateInvoice_ItemDataBound"
                            OnItemCreated="grdCreateInvoice_ItemCreated" OnGroupsChanging="grdCreateInvoice_GroupsChanging"
                            Height="200px" OnPreRender="grdCreateInvoice_PreRender">
                            <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                CommandItemDisplay="None">
                                <GroupByExpressions>
                                    <telerik:GridGroupByExpression>
                                        <SelectFields>
                                          <telerik:GridGroupByField FieldName="CustomerCode" HeaderText="Customer Code" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                            <telerik:GridGroupByField FieldName="CustomerBranchCode" HeaderText="Office Code" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                           <%-- <telerik:GridGroupByField FieldName="DeliveryMode" HeaderText="Delivery Mode" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                            <telerik:GridGroupByField FieldName="CourierCode" HeaderText="Courier" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                            <telerik:GridGroupByField FieldName="DeliveryBoyEmployeeCode" HeaderText="Delivery Person"
                                                HeaderValueSeparator=" : " FormatString="<strong>{0}</strong>" />--%>
                                        </SelectFields>
                                        <GroupByFields>
                                            <telerik:GridGroupByField FieldName="CustomerBranchCode" />
                                        </GroupByFields>
                                    </telerik:GridGroupByExpression>
                                </GroupByExpressions>
                                <Columns>
                                    <telerik:GridCheckBoxColumn DataField="Select" UniqueName="Select" HeaderStyle-Width="50px"
                                        ItemStyle-HorizontalAlign="Center" DataType="System.Boolean" />
                                    <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode" HeaderText="Customer Code"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" ReadOnly="true" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="Impression No."
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        ReadOnly="true" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                        Visible="false" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridDropDownColumn DataField="DeliveryModeID" UniqueName="DeliveryModeID"
                                        HeaderText="Delivery Mode" HeaderStyle-Width="200px" DataType="System.Byte" DataSourceID="dsDeliveryMode"
                                        ListTextField="Description" ListValueField="IssuingReceivingModeID" Visible="true">
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="DeliveryMode" UniqueName="DeliveryMode" HeaderText="Delivery Mode"
                                        ReadOnly="true" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="DeliveryBoyEmployeeID" UniqueName="DeliveryBoyEmployeeID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="DeliveryBoyEmployeeCode" UniqueName="DeliveryBoyEmployeeCode"
                                        HeaderText="Delivery Person Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        Visible="false" ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="DeliveryBoyEmployee" UniqueName="DeliveryBoyEmployee"
                                        HeaderText="Delivery Person" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="CourierID" UniqueName="CourierID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="CourierCode" UniqueName="CourierCode" HeaderText="Courier Code"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Courier" UniqueName="Courier" HeaderText="Courier"
                                        HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" Visible="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="TrackingNo" UniqueName="TrackingNo" HeaderText="Tracking No"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" Visible="true" />
                                    <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Product Code"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                        ReadOnly="true" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" ReadOnly="true" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign$" HeaderText="Job Design"
                                        Visible="false" ReadOnly="true" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        DataType="System.String" HeaderStyle-Width="500px" />
                                         <telerik:GridBoundColumn DataField="UnitRate" UniqueName="UnitRate" HeaderText="Rate"
                                        DataType="System.String" HeaderStyle-Width="500px" />
                                    <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.lang)"
                                        DataType="System.String" HeaderStyle-Width="500px" Visible="false" />
                                </Columns>
                            </MasterTableView>
                            <GroupingSettings GroupByFieldsSeparator="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" />
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnProcess" runat="server" Text="Process" CssClass="Operation_Button"
                        OnClick="btnProcess_Click" Width="45px" ValidationGroup="SavingValidation" CommandName="Save"
                        TabIndex="11" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="12" />
                    <asp:Button ID="btnSelect" runat="server" Text="Select All" CssClass="Operation_Button"
                        TabIndex="13" OnClick="btnSelect_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel">
                </asp:Label>
            </a>
        </h3>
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
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:SqlDataSource ID="dsDeliveryMode" runat="server" OnInit="dsDeliveryMode_Init">
    </asp:SqlDataSource>
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfOrg" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqftxtnumber" Visible="false" runat="server" ControlToValidate="txtTransNo"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvdtpTransactiondate" runat="server" ControlToValidate="dtpTransactiondate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
          <asp:RequiredFieldValidator ID="rqfvcmbDeliverymode" runat="server" ControlToValidate="cmbDeliverymode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="GetValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body> 
</html>
