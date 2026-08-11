<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MClassAttribute.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_MClassAttribute" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMClassAttribute" runat="server" defaultbutton="btnrdwinClose">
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
            <telerik:AjaxSetting AjaxControlID="grdAttributeInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAttributeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidRangeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDateRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNumberRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbInfoType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAttributeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidRangeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDateRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNumberRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnAddValidRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAttributeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidRangeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDateRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNumberRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAttributeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidRangeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDateRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNumberRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAttributeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdValidRangeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDateRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNumberRange" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="grdAttributeInformation">
                <UpdatedControls>                    
                    <telerik:AjaxUpdatedControl ControlID="grdValidRangeInformation" UpdatePanelRenderMode="Inline" />                    
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="INFO. TYPE ATTRIBUTE" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton_Top" runat="server">
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td class="TD1">
                    </td>
                    <td class="TD2">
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
                    </td>
                    <td>
                        <asp:Label ID="lblClassType" runat="server" Text="Info type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadComboBox ID="cmbInfoType" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                            OnSelectedIndexChanged="cmbInfoType_SelectedIndexChanged">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
            <table class="PanelTable" border="0">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdAttributeInformation" runat="server" OnNeedDataSource="grdAttributeInformation_NeedDataSource"
                            OnPreRender="grdAttributeInformation_PreRender" OnItemDataBound="grdAttributeInformation_ItemDataBound"
                            OnItemCommand="grdAttributeInformation_ItemCommand" OnItemCreated="grdAttributeInformation_ItemCreated"
                            SkinID="Pages_Grid">
                            <MasterTableView CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record">
                                    </asp:LinkButton>
                                    <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Attribute Code : " runat="server"
                                        SkinID="No_Skin" Visible="false"></asp:Label>
                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin" Visible="false"></asp:Label>--%>
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                        ButtonType="ImageButton" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg"
                                        UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                        HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                    </telerik:GridButtonColumn>
                                    <telerik:GridNumericColumn NumericType="Number" DataField="SerialNo" UniqueName="SerialNo"
                                        DataType="System.Int16" Visible="false">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code#" HeaderText="Code" DataType="System.String"
                                        HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description#" HeaderText="Description"
                                        DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                        DataType="System.String" HeaderStyle-Width="250px">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridCheckBoxColumn DataField="MultiSite" UniqueName="MultiSite" HeaderText="MultiSite"
                                        DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle" Visible="false">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridCheckBoxColumn DataField="Multipage" UniqueName="Multipage" HeaderText="Multipage"
                                        DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle" Visible="false">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridCheckBoxColumn DataField="ConsiderRecordInfo" UniqueName="ConsiderRecordInfo"
                                        HeaderText="Consider Record Info." DataType="System.Boolean" HeaderStyle-Width="75px"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridDropDownColumn DataField="AttributeFormatTypeID" UniqueName="AttributeFormatTypeID#"
                                        HeaderText="Attribute Format Type" HeaderStyle-Width="150px" ListTextField="Description"
                                        ListValueField="AttributeFormatTypeID" DataSourceID="dsFormattype" DataType="System.Byte"
                                        HeaderStyle-Font-Bold="true">
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridCheckBoxColumn DataField="ValidRange" UniqueName="ValidRange" HeaderText="Valid Range"
                                        HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridNumericColumn NumericType="Number" DataField="AttributeID" UniqueName="AttributeID"
                                        Visible="false" ReadOnly="true" DataType="System.Int32">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridBoundColumn DataField="InfoTypeID" UniqueName="InfoTypeID" HeaderText="Info Type ID"
                                        HeaderStyle-Width="250px" Visible="false" ReadOnly="true" DataType="System.Byte">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn DataField="AttributeFormatID" UniqueName="AttributeFormatID"
                                        Visible="false" NumericType="Number" DataType="System.Byte" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                        HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true"
                                        DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                        HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                        HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings EnablePostBackOnRowClick="true">
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Valid Range Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlDateRange" runat="server" Visible="false">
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
                            <asp:Label ID="lblFromDate" runat="server" Text="Starting date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblToDate" runat="server" Text="Ending date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP">
                            </telerik:RadDatePicker>
                            <asp:CompareValidator ID="cmpvFromToDate" runat="server" ErrorMessage="*" ControlToCompare="dtpFromDate"
                                ControlToValidate="dtpToDate" Operator="GreaterThan" SetFocusOnError="True" ValidationGroup="CompareValidation"
                                Display="None"></asp:CompareValidator>
                        </td>
                        <td>
                            <asp:Button ID="btnAddValidRange" runat="server" Text="Add" CssClass="Button" OnClick="btnAddValidRange_Click" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlNumberRange" runat="server" Visible="false">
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
                            <asp:Label ID="lblFromNumber" runat="server" Text="Staring number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtFromNumber" runat="server" SkinID="Pages_Text_Mid">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblToNumber" runat="server" Text="Ending number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtToNumber" runat="server" SkinID="Pages_Text_Mid">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                            <asp:CompareValidator ID="cmpvFromToNumber" runat="server" ErrorMessage="*" ControlToCompare="txtFromNumber"
                                ControlToValidate="txtToNumber" Operator="GreaterThan" SetFocusOnError="True"
                                Display="None" ValidationGroup="CompareValidation"></asp:CompareValidator>
                        </td>
                        <td>
                            <asp:Button ID="btnAddNumber" runat="server" Text="Add" CssClass="Button" OnClick="btnAddValidRange_Click" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdValidRangeInformation" ShowStatusBar="true" runat="server"
                            SkinID="Pages_Grid" OnNeedDataSource="grdValidRangeInformation_NeedDataSource"
                            OnPreRender="grdValidRangeInformation_PreRender" OnItemDataBound="grdValidRangeInformation_ItemDataBound"
                            OnItemCommand="grdValidRangeInformation_ItemCommand">
                            <MasterTableView CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                        onkeydown="AddNewRow(grdValidRangeInformation)">
                                    </asp:LinkButton>
                                    <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Valid Range : " runat="server"
                                        SkinID="No_Skin" Visible="false"></asp:Label>
                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin" Visible="false"></asp:Label>--%>
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                        ButtonType="ImageButton" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg"
                                        UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                        HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                    </telerik:GridButtonColumn>
                                    <telerik:GridBoundColumn DataField="AttributeValidRangeID" DataType="System.Int32"
                                        UniqueName="AttributeValidRangeID" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridNumericColumn NumericType="Number" DataField="AttributeID" DataType="System.Int32"
                                        UniqueName="AttributeID" Visible="false">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridTemplateColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                        HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadTextBox>
                                            <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="false">
                                            </telerik:RadNumericTextBox>
                                            <telerik:RadDatePicker Skin="PagesSkin" EnableEmbeddedSkins="false" Visible="false"
                                                ID="dtpDateTimeValue" runat="server">
                                            </telerik:RadDatePicker>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Value1" UniqueName="Value1" HeaderText="Value (Org. Lang.)"
                                        HeaderStyle-Width="250px">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadTextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn NumericType="Number" DataField="AttributeSerialNo" UniqueName="AttributeSerialNo"
                                        Visible="false" DataType="System.Int16">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                        HeaderStyle-Width="250px" />
                                    <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true"
                                        DataType="System.DateTime" HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                        HeaderStyle-Width="250px" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                        HeaderStyle-Width="150px" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        <asp:SqlDataSource ID="dsFormattype" runat="server"></asp:SqlDataSource>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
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
                        <asp:ValidationSummary ID="vSummary1" runat="server" ValidationGroup="CompareValidation"
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <%-------------------tooltip----------------------%>
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
        runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
        Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
        <telerik:RadToolTip ID="RadToolTip1" Position="BottomLeft" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="700px" Height="100px"
            ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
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
    </telerik:RadToolTip>
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="INFO TYPE ATTRIBUTE"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click"/>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvInfoType" runat="server" ControlToValidate="cmbInfoType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    <%--<asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />--%>
    </form>
</body>
</html>
