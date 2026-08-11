<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MProcessPlan.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MProcessPlan" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    
    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
    
</head>
<body>
    <form id="frmMProcessplan" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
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
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProcessPlanInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceProcessPlanCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceProcessPlan" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceProcessPlanID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceProcessPlanCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceProcessPlan" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceProcessPlanID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessplanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReferenceProcessPlanCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceProcessPlanCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceProcessPlan" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceProcessPlanID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnReferenceProcessPlan">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceProcessPlanCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferenceProcessPlan" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceProcessPlanID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PROCESS PLAN" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlProcessplanInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1">&nbsp;
                            </td>
                            <td class="TD3">
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td class="TD4">
                                <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCode_Click" TabIndex="-1" />
                            </td>
                            <td class="TD6">&nbsp;
                            </td>
                            <td class="TD5">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Pages_Text" AutoCompleteType="Disabled"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                            </td>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr id="TROU" runat="server" visible="false">
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnitID" runat="server" SkinID="RequiredField"
                                    Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="3" AutoPostBack="True" OnTextChanged="txtOrganizationUnitCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnOrganizationUnit_Click" />
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <div class="Control_Holder_Head">
                    <h3 class="trigger">
                        <a>
                            <asp:Label ID="Label2" runat="server" Text="Copy From Old Process Plan" SkinID="SectionHeaderLabel"
                                CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                    <div class="Control_Holder">
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1"></td>
                                <td class="TD3"></td>
                                <td class="TD4"></td>
                                <td class="TD5"></td>
                                <td class="TD6"></td>
                                <td class="TD2"></td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                                <td>
                                    <asp:Label ID="lblReferenceProcessPlan" runat="server" Text="Reference Process Plan"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtReferenceProcessPlanCode" runat="server" SkinID="Pages_Text_Mid"
                                        TabIndex="14" AutoPostBack="True" OnTextChanged="txtReferenceProcessPlan_TextChanged">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnReferenceProcessPlan" runat="server" ImageUrl="../Image/Component_Search.png"
                                        TabIndex="-1" OnClick="imgbtnReferenceProcessPlan_click" />
                                    <asp:HiddenField ID="hdfReferenceProcessPlanID" runat="server" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtReferenceProcessPlan" runat="server" SkinID="Pages_Text_ReadOnly"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                        TabIndex="17" OnClick="btnGetDetail_SearchCriteria_Click" ValidationGroup="GetDetailValidation" />
                                </td>
                            </tr>
                        </table>
                        <table class="PanelTable">
                            <tr>
                                <td>
                                    <telerik:RadGrid ID="grdProcessPlanInformation" runat="server" SkinID="Pages_Grid_Without_Height"
                                        OnPreRender="grdProcessPlanInformation_PreRender" OnNeedDataSource="grdProcessPlanInformation_NeedDataSource"
                                        OnItemCreated="grdProcessPlanInformation_ItemCreated" OnItemDataBound="grdProcessPlanInformation_ItemDataBound"
                                        OnItemCommand="grdProcessPlanInformation_ItemCommand" Height="350px">
                                        <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="ProcessPlan">
                                            <Excel FileExtension="xls" />
                                            <Pdf PageTitle="Report" Title="Report" />
                                        </ExportSettings>
                                        <MasterTableView CommandItemDisplay="Top" AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false">
                                            <CommandItemTemplate>
                                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                    Text="Export to Excel" />

                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    onkeydown="AddNewRow(grdProcessPlanInformation)" TabIndex="3">
                                                </asp:LinkButton>

                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                                            <asp:Label ID="lblFixedColumnText" Text="Selected Process : " runat="server" SkinID="No_Skin"></asp:Label>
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
                                                <telerik:GridNumericColumn DataField="ProcessPlanDetailID" UniqueName="ProcessPlanDetailID"
                                                    HeaderText="ProcessPlanDetailID" DataType="System.Int32" HeaderStyle-Width="150px"
                                                    NumericType="Number" Visible="false" ReadOnly="true" />
                                                <telerik:GridNumericColumn DataField="ProcessPlanID" UniqueName="ProcessPlanID" Visible="false"
                                                    NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="SequenceNo" UniqueName="SequenceNo#" NumericType="Number"
                                                    HeaderText="Sequence No." HeaderStyle-Width="65px" HeaderStyle-Font-Bold="true"
                                                    DataType="System.Int16" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Bottom" />
                                                <telerik:GridNumericColumn DataField="JobStageID" UniqueName="JobStageID#" Visible="false"
                                                    NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="JobStageCode" UniqueName="JobStageCode@" HeaderText="Job Stage Code"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="JobStage" UniqueName="JobStage$" HeaderText="Job Stage"
                                                    HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String" />
                                                <telerik:GridNumericColumn DataField="ProcessID" UniqueName="ProcessID#" Visible="false"
                                                    NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="ProcessCode" UniqueName="ProcessCode@" HeaderText="Process Code"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process$" HeaderText="Process"
                                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String" />

                                                <telerik:GridCheckBoxColumn DataField="IsMandatory" UniqueName="IsMandatory"
                                                    HeaderText="Is Mandatory" HeaderStyle-Width="60px"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />

                                                <telerik:GridNumericColumn DataField="DepartmentID" UniqueName="DepartmentID" Visible="false"
                                                    NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="DepartmentCode" UniqueName="DepartmentCode@"
                                                    HeaderText="Department Code" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                                                    DataType="System.String" />
                                                <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department"
                                                    HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" DataType="System.String" />
                                                <telerik:GridDateTimeColumn DataField="ProcessTime" UniqueName="ProcessTime#" HeaderText="Process Time"
                                                    DataType="System.DateTime" HeaderStyle-Width="80px" PickerType="TimePicker"
                                                    DataFormatString="{0:HH:mm:ss}" HeaderStyle-Font-Bold="true">
                                                </telerik:GridDateTimeColumn>
                                                <telerik:GridNumericColumn DataField="PercentageProcessTime" UniqueName="PercentageProcessTime#" NumericType="Number"
                                                    HeaderText="Process Time(%)" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true"
                                                    DataType="System.Decimal" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Bottom" />
                                                <telerik:GridDateTimeColumn DataField="EmergencyProcessTime" UniqueName="EmergencyProcessTime#"
                                                    HeaderText="Emergency Process Time" DataType="System.DateTime" HeaderStyle-Width="90px"
                                                    DataFormatString="{0:HH:mm:ss}" PickerType="TimePicker" HeaderStyle-Font-Bold="true">
                                                </telerik:GridDateTimeColumn>
                                                <telerik:GridNumericColumn DataField="PerformancePoints" UniqueName="PerformancePoints"
                                                    Visible="true" NumericType="Number" DataType="System.Decimal" ItemStyle-HorizontalAlign="Right"
                                                    HeaderStyle-Width="70px" HeaderText="Performance Points" DataFormatString="{0:0.00}" />
                                                <telerik:GridNumericColumn DataField="Performance_BP_A" UniqueName="Performance_BP_A"
                                                    Visible="true" NumericType="Number" DataType="System.Decimal" ItemStyle-HorizontalAlign="Right"
                                                    HeaderStyle-Width="95px" HeaderText="Performance Bonus Point (A)" DataFormatString="{0:0.00}" />
                                                <telerik:GridNumericColumn DataField="Performance_BP_P" UniqueName="Performance_BP_P"
                                                    Visible="true" NumericType="Number" DataType="System.Decimal" ItemStyle-HorizontalAlign="Right"
                                                    HeaderStyle-Width="95px" HeaderText="Performance Point (P)" DataFormatString="{0:0.00}" />
                                                <telerik:GridBoundColumn DataField="Remarks" UniqueName="Remarks" HeaderText="Remarks"
                                                    DataType="System.String" HeaderStyle-Width="250px" />
                                                <telerik:GridBoundColumn DataField="Remarks1" UniqueName="Remarks1" HeaderText="Remarks(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="500px" />
                                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                    ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                                    HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="10"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="11">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="12"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="13"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="4" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="5" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="6" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="7" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="8" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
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
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="DentaSoft_vSummary" />
                            <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetDetailValidation"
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
                    <asp:Label ID="lblUserInformation" runat="server" Text="Process Plan Information"></asp:Label>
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
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
                ErrorMessage="Please provide org. unit" Display="None" SetFocusOnError="True" Visible="false"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvtxtReferenceProcessPlanCode" runat="server" ControlToValidate="txtReferenceProcessPlanCode"
                Display="None" SetFocusOnError="True" ErrorMessage="Please provide Reference Process Plan"
                ValidationGroup="GetDetailValidation">
            </asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
