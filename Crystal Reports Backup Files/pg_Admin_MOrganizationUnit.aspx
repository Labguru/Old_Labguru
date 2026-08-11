<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MOrganizationUnit.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_MOrganizationUnit" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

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
    <form id="frmMOrganizationUnit" runat="server" defaultbutton="btnrdwinClose">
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
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbWorkState" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="cmbDocument">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOrganizationUnitInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpageDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rbimgCompanyLogo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rbimgCompanyLogo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="ORGANIZATION UNIT"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlOrganizationUnitInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblCompanyCode" runat="server" Text="Company" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="Pages_Text_Mid" TabIndex="1"
                                    AutoCompleteType="Disabled" OnTextChanged="txtCompanyCode_TextChanged" AutoPostBack="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCompanyCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCompanyCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCompanyDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCompanyID" runat="server" />
                            </td>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="false"
                                    OnTextChanged="txtCode_TextChanged" AutoCompleteType="Disabled" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIsDeactivate" runat="server" Text="Deactivate" TabIndex="3"></asp:CheckBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Pages_Text_Withoutwidth" AutoCompleteType="Disabled"
                                    TabIndex="4" Width="645px">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblLegacyCode" runat="server" Text="Legacy Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtLegacyCode" runat="server" SkinID="Pages_Text_Withoutwidth" AutoCompleteType="Disabled"
                                    TabIndex="5" Width="645px">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnitGroupName" runat="server" Text="OU Group Name" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="1">
                                <telerik:RadTextBox ID="txtOrganizationUnit_GroupName" runat="server" SkinID="Pages_Text_Withoutwidth" AutoCompleteType="Disabled"
                                    TabIndex="6" Width="244px">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblWorkstate" runat="server" Text="State" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbWorkState" runat="server" TabIndex="7">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblOperationstartedinfinancialyear" runat="server" Text="Establishment year"
                                    SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCalendar" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbCalendar_SelectedIndexChanged" HighlightTemplatedItems="true"
                                    TabIndex="8">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' />
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCalendar" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblRegionalLanguageID" runat="server" Text="Regional language" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbRegionalLanguageID" runat="server" SkinID="Pages_Combo"
                                    TabIndex="9">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationunittype" runat="server" Text="Org. unit type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOrganizationunittype" runat="server" SkinID="Pages_Combo_WithoutWidth" Width="205px"
                                    TabIndex="10">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkMntainindependentstandardcost" runat="server" Text="Maintain independent standard cost"
                                    TextAlign="Right" Visible="false" />
                            </td>

                        </tr>
                        <tr>
                             <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblGstName" runat="server" Text="GST Name"></asp:Label>
                            </td>
                            <td colspan="1">
                                <telerik:RadTextBox ID="txtGSTName" runat="server" SkinID="Pages_Text_Withoutwidth" AutoCompleteType="Disabled"
                                    TabIndex="11" Width="244px">
                                </telerik:RadTextBox>
                            </td>
                            <td>                                <asp:Label ID="lblShortCode" runat="server"  SkinID="Pages_Text_Withoutwidth" Text="Short Code"></asp:Label>                            </td>                             <td colspan="1">                                <telerik:RadTextBox ID="txtShortCode" runat="server" SkinID="Pages_Text_Withoutwidth" AutoCompleteType="Disabled"                                    MaxLength="3" Width="200px">                                </telerik:RadTextBox>                            </td>
                            
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Detail Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
                    <tr>
                        <td>
                            <telerik:RadTabStrip ID="rdtabDetailInformation" runat="server" MultiPageID="rdmulpageDetailInformation"
                                SkinID="Pages_RadTabStrip">
                                <Tabs>
                                    <telerik:RadTab Text="Address Information" PageViewID="pgvAddressClass" Selected="True"
                                        TabIndex="7">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Contact Information" PageViewID="pgvContactClass" TabIndex="12">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Tax Information" PageViewID="pgvTaxClass" TabIndex="17">
                                    </telerik:RadTab>
                                    <%--<telerik:RadTab Text="Document Information" PageViewID="pgvDocumentClass" TabIndex="22">
                                </telerik:RadTab>--%>
                                    <%--Added By VivEk--%>
                                    <telerik:RadTab Text="Upload Image" PageViewID="pgvUploadImage" TabIndex="17">
                                    </telerik:RadTab>
                                </Tabs>
                            </telerik:RadTabStrip>
                            <telerik:RadMultiPage ID="rdmulpageDetailInformation" runat="server" SelectedIndex="0"
                                Height="250px" SkinID="Pages_MultiPage">
                                <telerik:RadPageView ID="pgvAddressClass" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAddressclass" runat="server" Text="Address template"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                                    TabIndex="10" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="700px">
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                    <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                                                                    <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblAddressclassDescription" runat="server" Text="Description"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtAddressClassDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnAddressClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                    OnClick="imgbtnAddressClassCancel_OnClick" TabIndex="11" />
                                                <asp:ImageButton ID="imgbtnAddressClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                                    OnClick="imgbtnAddressClassConfirm_OnClick" TabIndex="12" />
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdAddressInformation" runat="server" OnNeedDataSource="grdAddressInformation_NeedDataSource"
                                        OnPreRender="grdAddressInformation_PreRender" OnItemDataBound="grdAddressInformation_ItemDataBound"
                                        AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="207px" TabIndex="13">
                                        <MasterTableView>
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                    HeaderStyle-Width="250px" DataType="System.String">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                        <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                            runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                            Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                            Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                            IncrementSettings-InterceptMouseWheel="false">
                                                        </telerik:RadNumericTextBox>
                                                        <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadDatePicker>
                                                        <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadComboBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                                    HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                    Visible="false" />
                                                <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                    UniqueName="AttributeFormatTypeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                                    UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                    UniqueName="AttributeValidRangeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                    UniqueName="ClassDetailInformationID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                    UniqueName="ClassManagementID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                    UniqueName="ClassAttributeID" Visible="false" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgvContactClass" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblContactClassCode" runat="server" Text="Contact template"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox ID="cmbContact" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbContact_SelectedIndexChanged"
                                                    SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="700px" TabIndex="14">
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                    <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblContactClassDescription" runat="server" Text="Description"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtContactClassDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnContactClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                    OnClick="imgbtnContactClassCancel_OnClick " TabIndex="16" />
                                                <asp:ImageButton ID="imgbtnContactClassConfirm" runat="server" ImageUrl="../Image/AddRecord.gif"
                                                    OnClick="imgbtnContactClassConfirm_OnClick" TabIndex="17" />
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdContactInformation" runat="server" OnNeedDataSource="grdContactInformation_NeedDataSource"
                                        OnPreRender="grdContactInformation_PreRender" OnItemDataBound="grdContactInformation_ItemDataBound"
                                        AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="207px" TabIndex="18">
                                        <MasterTableView>
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                    HeaderStyle-Width="250px" DataType="System.String">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadTextBox>
                                                        <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                            runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                            Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                            SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="false">
                                                        </telerik:RadNumericTextBox>
                                                        <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadDatePicker>
                                                        <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadComboBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                                    HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadTextBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                    Visible="false" />
                                                <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                    UniqueName="AttributeFormatTypeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                                    UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                    UniqueName="AttributeValidRangeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                    UniqueName="ClassDetailInformationID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                    UniqueName="ClassManagementID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                    UniqueName="ClassAttributeID" Visible="false" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgvTaxClass" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTaxclass" runat="server" Text="Tax template"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox ID="cmbTax" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbTax_SelectedIndexChanged"
                                                    SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="700px" TabIndex="19">
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 60px; text-align: center;">
                                                                    <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                                </td>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td style="width: 250px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                    <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                                                                    <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTaxclassDescription" runat="server" Text="Description"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtTaxClassDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnTaxClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                    OnClick="imgbtnTaxClassCancel_OnClick" TabIndex="21" />
                                                <asp:ImageButton ID="imgbtnTaxClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                                    OnClick="imgbtnTaxClassConfirm_OnClick" TabIndex="22" />
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdTaxInformation" runat="server" OnNeedDataSource="grdTaxInformation_NeedDataSource"
                                        OnPreRender="grdTaxInformation_PreRender" OnItemDataBound="grdTaxInformation_ItemDataBound"
                                        AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="207px" TabIndex="23">
                                        <MasterTableView>
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                    HeaderStyle-Width="250px" DataType="System.String">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                        <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                            runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                            Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                            Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                            IncrementSettings-InterceptMouseWheel="false">
                                                        </telerik:RadNumericTextBox>
                                                        <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadDatePicker>
                                                        <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadComboBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                                    HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                    Visible="false" />
                                                <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                    UniqueName="AttributeFormatTypeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                                    UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                    UniqueName="AttributeValidRangeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                    UniqueName="ClassDetailInformationID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                    UniqueName="ClassManagementID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                    UniqueName="ClassAttributeID" Visible="false" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgvUploadImage" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnUpload" runat="server" Text="Upload Logo" Height="20px" CssClass="btn_TurGreen" />
                                                &nbsp;&nbsp;
                                                <td>
                                                    <asp:CheckBox ID="chkRemoveLogo" runat="server" Text="Remove logo" Enabled="false" />
                                                </td>
                                            </td>
                                            <td>
                                                <telerik:RadBinaryImage ID="rbimgCompanyLogo" runat="server" Width="85%" Height="150px"
                                                    AutoAdjustImageControlSize="false" Visible="false" />
                                            </td>
                                        </tr>
                                    </table>

                                </telerik:RadPageView>
                                <%--<telerik:RadPageView ID="pgvDocumentClass" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td class="TD1">
                                        </td>
                                        <td class="TD2">
                                        </td>
                                        <td class="TD4">
                                        </td>
                                        <td class="TD3">
                                        </td>
                                        <td class="TD5">
                                        </td>
                                        <td class="TD6">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDocumentclass" runat="server" Text="Document template"></asp:Label>
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadComboBox ID="cmbDocument" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbDocument_SelectedIndexChanged"
                                                SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                DropDownWidth="700px" TabIndex="22">
                                                <HeaderTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 60px; text-align: center;">
                                                                <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                            </td>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                            </td>
                                                            <td style="width: 250px; text-align: left;">
                                                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr>
                                                            <td style="width: 60px; text-align: center;">
                                                                <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                            </td>
                                                            <td style="width: 100px; text-align: left;">
                                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                            </td>
                                                            <td style="width: 250px; text-align: left;">
                                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'>
                                                                </asp:HiddenField>
                                                                <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'>
                                                                </asp:HiddenField>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblDocumentclassDescription" runat="server" Text="Description"></asp:Label>
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtDocumentClassDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                                TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnDocumentClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                OnClick="imgbtnDocumentClassCancel_OnClick" TabIndex="24" />
                                            <asp:ImageButton ID="imgbtnDocumentClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                                OnClick="imgbtnDocumentClassConfirm_OnClick" TabIndex="23" />
                                        </td>
                                    </tr>
                                </table>
                                <telerik:RadGrid ID="grdDocumentInformation" runat="server" OnNeedDataSource="grdDocumentInformation_NeedDataSource"
                                    OnPreRender="grdDocumentInformation_PreRender" OnItemDataBound="grdDocumentInformation_ItemDataBound"
                                    AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    Height="207px" TabIndex="25">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">                                   
                                        <Columns>                                          
                                            <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                HeaderStyle-Width="250px" DataType="System.String">
                                                <EditItemTemplate>
                                                    <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                        EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                    </telerik:RadTextBox>
                                                    <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                        runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                        Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                        Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                        IncrementSettings-InterceptMouseWheel="false">
                                                    </telerik:RadNumericTextBox>
                                                    <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                        EnableEmbeddedSkins="false" Width="100%">
                                                    </telerik:RadDatePicker>
                                                    <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                        EnableEmbeddedSkins="false" Width="100%">
                                                    </telerik:RadComboBox>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                                HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                <EditItemTemplate>
                                                    <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                DataType="System.String" HeaderStyle-Width="250px">
                                                <EditItemTemplate>
                                                    <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                        EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                    </telerik:RadTextBox>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                Visible="false" />
                                            <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                Visible="false" />
                                            <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                UniqueName="AttributeFormatTypeID" Visible="false" />
                                            <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                Visible="false" />
                                            <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                                UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                UniqueName="AttributeValidRangeID" Visible="false" />
                                            <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                UniqueName="ClassDetailInformationID" Visible="false" />
                                            <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                UniqueName="ClassManagementID" Visible="false" />
                                            <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                UniqueName="ClassAttributeID" Visible="false" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </telerik:RadPageView>--%>
                            </telerik:RadMultiPage>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="32"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            AutoPostBack="true" DataType="System.Int32" NumberFormat-DecimalDigits="0" TabIndex="33">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="33"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="34"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="26" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="27" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="28" />
                        <%-- <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="29" />--%>
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="30" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="31" />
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
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
                    <td class="TD1" align="right"></td>
                    <td class="TD2"></td>
                    <td class="TD3" align="right"></td>
                    <td class="TD4"></td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td>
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
                        <asp:Label ID="lblUserInformation" runat="server" Text=" An organization unit represents any type of organizational entity found within a company, for example, subsidiaries, divisions, departments, or special project teams. Organizational units are one of the objects that make up organizational plans. "></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>--%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCompanyCode" runat="server" ControlToValidate="txtCompanyCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCalendar" runat="server" ControlToValidate="cmbCalendar"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRegionalLanguageID" runat="server" ControlToValidate="cmbRegionalLanguageID"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOrganizationunittype" runat="server" ControlToValidate="cmbOrganizationunittype"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvLegacyCode" runat="server" ControlToValidate="txtLegacyCode"
                Display="None" ErrorMessage="Please Provide Legacy Code." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnit_GroupName" runat="server" ControlToValidate="txtOrganizationUnit_GroupName"
                Display="None" ErrorMessage="Please Provide OU Group Name." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvState" runat="server" ControlToValidate="cmbWorkState"
                Display="None" ErrorMessage="Please Provide State." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
          <%--  <asp:RequiredFieldValidator ID="rqfvShortCode" runat="server" ControlToValidate="txtShortCode"
                Display="None" ErrorMessage="Please Provide Short Code" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
