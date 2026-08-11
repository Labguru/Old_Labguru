<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_TYearEndProcess.aspx.cs"
    Inherits="DentaSoft.Finance.pg_fi_TYearEndProcess" Theme="DentaSoftSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmYearEndProcess" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        EnablePageHeadUpdate="False">
        <ajaxsettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                        LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCompanyInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlClosingFinancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlStartingFiancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlClosingFinancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlStartingFiancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
               <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlClosingFinancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlStartingFiancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlClosingFinancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlStartingFiancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtClosingFinancialYearcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlClosingFinancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnClosingFinancialYear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlClosingFinancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnStartingFinancialYear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlStartingFiancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtStartingFinancialYearcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlStartingFiancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnNewPayrollCalendar">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlStartingFiancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtNewPayrollCalendarCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlStartingFiancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCompanyInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlClosingFinancialYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </ajaxsettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="YEAR END PROCESS" SkinID="ScreenInformation"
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
            <asp:Panel ID="pnlClosingFinancialYear" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblClosingFinancialYear" runat="server" Text="Closing F.Y." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtClosingFinancialYearcode" runat="server"
                                AutoPostBack="true" OnTextChanged="txtClosingFinancialYearcode_TextChanged" TabIndex="4"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnClosingFinancialYear" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnClosingFinancialYear_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtClosingFinancialYear" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfClosingFinancialYearID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCFYStartdate" runat="server" Text="Start date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpCFYStartdate" runat="server" SkinID="Finance_DTP" DateInput-ReadOnly="true"
                                DatePopupButton-Enabled="false" TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblCFYEnddate" runat="server" Text="End date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpCFYEnddate" runat="server" SkinID="Finance_DTP" TabIndex="-1"
                                DateInput-ReadOnly="true" DatePopupButton-Enabled="false">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            &nbsp;
                        </td>
                        <td colspan="2" style="padding-right: 3.5%;" align="right">
                            <asp:Button ID="btnGetDetail" OnClick="btnGetDetail_Click" runat="server" Text="Get detail"
                                CssClass="Button" TabIndex="28" ValidationGroup="GetDetailValidation" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" CssClass="" SkinID="" Text="Company Information"
                    TabIndex="-1"></asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlCompanyInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdCompanyInformation" runat="server" SkinID="Finance_Grid_Without_Height_NoAddRow"
                                Height="300px" AllowMultiRowEdit="true" OnPreRender="grdCompanyInformation_PreRender"
                                OnItemCreated="grdCompanyInformation_ItemCreated" OnItemDataBound="grdCompanyInformation_ItemDataBound">
                                <mastertableview editmode="InPlace" headerstyle-horizontalalign="Center" headerstyle-verticalalign="Middle">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdCompanyInformation_ToggleRowSelection"
                                                    AutoPostBack="True" TabIndex="3" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdCompanyInformation_ToggleSelectedState"
                                                    AutoPostBack="True" TabIndex="2" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="YearEndProcessID" UniqueName="YearEndProcessID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                         <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="FinancialYearID" HeaderText="FinancialYearID"
                                            ItemStyle-Width="400px" UniqueName="FinancialYearID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="FinancialYearCode" HeaderText="Financial Year Code"
                                            HeaderStyle-Width="150px" DataType="System.String" ReadOnly="true" UniqueName="FinancialYearCode@"
                                            HeaderStyle-Font-Italic="true" Visible="false" />
                                        <telerik:GridBoundColumn DataField="FinancialYear" HeaderText="Financial Year" HeaderStyle-Width="150px"
                                            DataType="System.String" ReadOnly="true" UniqueName="FinancialYear" HeaderStyle-Font-Italic="true"
                                            Visible="false" />
                                        <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" ItemStyle-Width="400px"
                                            UniqueName="CompanyID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" HeaderStyle-Width="150px"
                                            DataType="System.String" ReadOnly="true" UniqueName="CompanyCode@" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Company" HeaderText="Company" HeaderStyle-Width="250px"
                                            DataType="System.String" ReadOnly="true" UniqueName="Company" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridDropDownColumn DataField="NatureOfBusinessID" UniqueName="NatureOfBusinessID"
                                            HeaderText="Nature Of Business" DataSourceID="dsNatureOfBusiness" ListTextField="Description"
                                            ListValueField="NatureOfBusinessID" ReadOnly="true" DataType="System.Byte" HeaderStyle-Width="100px">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="NatureOfBusiness" UniqueName="NatureOfBusiness"
                                            HeaderText="NatureOfBusiness" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridCheckBoxColumn DataField="Yearend" HeaderText="Year End" HeaderStyle-Width="75px"
                                            UniqueName="Yearend" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridCheckBoxColumn DataField="Accountclose" HeaderText="Confirm Year End"
                                            HeaderStyle-Width="75px" UniqueName="Accountclose" ItemStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridNumericColumn DataField="NewFinancialYearID" HeaderText="NewFinancialYearID"
                                            ItemStyle-Width="400px" UniqueName="NewFinancialYearID" NumericType="Number" Visible="false" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="NewFinancialYearCode" HeaderText="New Financial Year Code"
                                            HeaderStyle-Width="150px" DataType="System.String" ReadOnly="true" UniqueName="NewFinancialYearCode@"
                                            HeaderStyle-Font-Italic="true" Visible="false" />
                                        <telerik:GridBoundColumn DataField="NewFinancialYear" HeaderText="New Financial Year"
                                            HeaderStyle-Width="150px" DataType="System.String" ReadOnly="true" UniqueName="NewFinancialYear"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </mastertableview>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlStartingFiancialYear" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblStartingFinacialYear" runat="server" Text="New F.Y." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtStartingFinancialYearcode" runat="server"
                                AutoPostBack="true" OnTextChanged="txtStartingFinancialYearcode_TextChanged"
                                TabIndex="4" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnStartingFinancialYear" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnStartingFinancialYear_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtStartingFinancialYear" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfStartingFinancialYearID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblSFYStartdate" runat="server" Text="Start date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpSFYStartdate" runat="server" SkinID="Finance_DTP" TabIndex="-1"
                                DateInput-ReadOnly="true" DatePopupButton-Enabled="false">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblSFYEnddate" runat="server" Text="End date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpSFYEnddate" runat="server" SkinID="Finance_DTP" TabIndex="-1"
                                DateInput-ReadOnly="true" DatePopupButton-Enabled="false">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblNewPayrollCalendar" runat="server" Text="New payroll calendar" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtNewPayrollCalendarCode" runat="server"
                                AutoPostBack="true" OnTextChanged="txtNewPayrollCalendarCode_TextChanged"
                                TabIndex="5" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnNewPayrollCalendar" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnNewPayrollCalendar_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNewPayrollCalendar" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfNewPayrollCalendarID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNewPayrollCalendarStartDate" runat="server" Text="Start date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpNewPayrollCalendarStartDate" runat="server" SkinID="Finance_DTP" TabIndex="-1"
                                DateInput-ReadOnly="true" DatePopupButton-Enabled="false">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblNewPayrollCalendarEndDate" runat="server" Text="End date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpNewPayrollCalendarEndDate" runat="server" SkinID="Finance_DTP" TabIndex="-1"
                                DateInput-ReadOnly="true" DatePopupButton-Enabled="false">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 175px; table-layout: fixed" valign="middle">
                &nbsp;
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="3" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" TabIndex="4" Visible="false" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" TabIndex="5" Visible="false" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" TabIndex="6" Visible="false" />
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
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:SqlDataSource ID="dsNatureOfBusiness" runat="server" OnInit="dsNatureOfBusiness_Init">
    </asp:SqlDataSource>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvClosingFinancialYear" runat="server" ControlToValidate="txtClosingFinancialYearcode"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStartingFinancialYear" runat="server" ControlToValidate="txtStartingFinancialYearcode"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNewPayrollCalendar" runat="server" ControlToValidate="txtNewPayrollCalendarCode"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
