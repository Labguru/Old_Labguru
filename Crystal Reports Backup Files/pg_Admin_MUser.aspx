<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MUser.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_MUser" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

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


            function Open_CityMap_Window(varRowIndex, varTerritoryID, varUserID, varTerritory, varTerritoryCode) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_TCity_Mapping.aspx?RowIndex=" + varRowIndex + "&TerritoryID=" + varTerritoryID + "&UserID=" + varUserID + "&Territory=" + varTerritory + "&TerritoryCode=" + varTerritoryCode, "rdWinDoctor");
                ClientShow(oWnd);
            }

            //rupesh
            function Open_Common_AddAdditionalInformationUser(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_pp_MUser_AddAdditionalInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
                ClientShow(oWnd);
            }
            function Open_Admin_Muser_ProcessMapping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_pp_Admin_Muser_ProcessMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
                ClientShow(oWnd);
            }
            function Open_Admin_MUser_IPADDRESSMapping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_pp_Admin_MUser_IPADDRESSMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
                ClientShow(oWnd);
            }

            function Open_Common_MapOffice(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_pp_MUser_MapOffice.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
                ClientShow(oWnd);
            }

            //rupesh userConfig
            function Open_Admin_muser_UserConfigration(varUserID, varUserCode, varUserDescription) {
                var oWnd = GetRadWindow().get_windowManager().open("Admin/pg_Admin_muser_UserConfigration.aspx?UserID=" + varUserID + "&UserCode=" + varUserCode + "&UserDescription=" + varUserDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }

            function blockSpecialChar(e) {
                debugger;
                //k == 32 //For space
                //var k;
                //document.all ? k = e.keyCode : k = e.which;
                //return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57) );

                var text = e.key;
                if (text.match(/^[a-zA-Z0-9]+$/)) {
                    return true;
                }
                else {
                    return false;
                }
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMUser" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkUserLoginstatus" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdMulPageUserMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdLoginUserStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLoginUserStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpLoginUserStatus" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkUserLoginstatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpLoginUserStatus" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkUserLoginstatus" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkUserLoginstatus" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdCustomerArea" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkUserLoginstatus" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkUserLoginstatus" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkUserLoginstatus" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkUserLoginstatus" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkOrganizationUnitInfo">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkCompanyUser">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDescription" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDescription" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkDeactivate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdOrganizationUnitInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOrganizationUnitInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCompanyUserInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdCompanyUserInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSalesOrganizationUser">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdSalesOrganizationUser" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdPurchasingOrganizationUser">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdPurchasingOrganizationUser" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkTerritoryUser">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdCustomerArea" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbState">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCity">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="cmbArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerArea" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlUserInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdMulPageUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdTabUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbState" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbCity" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbStation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdCustomerArea" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkCustomerArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlLinkButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbState" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmailID">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmailID" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="USER" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlUserInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD2"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="false" OnTextChanged="txtCode_TextChanged" TabIndex="1" onkeypress="return blockSpecialChar(event)" onpaste="return false;" ondrop="return false;">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCode_Click" TabIndex="-1" />
                            </td>
                            <td>
                                <asp:Label ID="lblUserName" runat="server" Text="User name" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtDescription" runat="server"
                                    SkinID="Pages_Text_Mid" TabIndex="2">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPassword" runat="server" SkinID="Pages_Text_Mid"
                                    MaxLength="15" TextMode="Password" TabIndex="4" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfPassword" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm password"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtConfirmPassword" runat="server"
                                    MaxLength="15" SkinID="Pages_Text_Mid" TextMode="Password" TabIndex="5" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:CompareValidator ID="comvConfirmPassword" runat="server" ControlToCompare="txtPassword"
                                    ControlToValidate="txtConfirmPassword" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                    Display="None"></asp:CompareValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblemailid" runat="server" Text="Email Address" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtEmailID" runat="server"
                                    SkinID="Pages_Text_Mid" TabIndex="2" AutoPostBack="true" OnTextChanged="txtEmailID_TextChanged">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblMobileNo" runat="server" Text="Mobile No" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox TabIndex="25" ID="txtPhoneNo" runat="server" SkinID="Pages_Text_Mid"
                                    NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0" MaxLength="10"
                                    EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                                </telerik:RadNumericTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblLoginType" runat="server" Text="Login Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbLoginType" runat="server">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIsFixedUser" runat="server" Enabled="false" TabIndex="3" />
                                <asp:Label ID="lblIsFixedUser" runat="server" Text="Is fixed" Font-Italic="true"></asp:Label>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" AutoPostBack="true"
                                    OnCheckedChanged="chkDeactivate_CheckedChanged" SkinID="Pages_CheckBox_NotAvalilableSearchFieldIndicator"
                                    TabIndex="6" />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td style="display: none;">
                                <asp:Label ID="lblLanguage" runat="server" Text="Language" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadComboBox ID="cmbLanguage" runat="server" SkinID="Pages_Combo"
                                    TabIndex="5">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIsGroupUser" runat="server" Text="Is Group User" />
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIPAddress" runat="server" Text="Allow Only IP Address Based Access" />
                            </td>
                            <td>
                                <asp:CheckBox ID="ChkAllowCaseDiscard" runat="server" Text="Allow Case Discard" />
                            </td>

                            <td>
                                <asp:CheckBox ID="chkIsNotEmployee" runat="server" Text="Not an Employee"
                                    TabIndex="26" />
                            </td>
                            <td>
                                <asp:CheckBox ID="chkChangePrice" runat="server" Text="Allow Price Change"
                                    TabIndex="6" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" Text="User Mapping" runat="server"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadTabStrip ID="rdTabUserMapping" runat="server" MultiPageID="rdMulPageUserMapping"
                                SkinID="Pages_RadTabStrip" SelectedIndex="0">
                                <Tabs>
                                    <telerik:RadTab Text="Organization Unit User" PageViewID="pgvOrganizationUnitUser"
                                        TabIndex="7">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Company User" PageViewID="pgvCompanyUser" TabIndex="10">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Territory User" PageViewID="pgTerritoryUser" TabIndex="11" Visible="false">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Area User" PageViewID="pgCustomerAreaUser" TabIndex="19">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Sales Organization User" PageViewID="pgvSalesOrganizationUser" TabIndex="15">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Purchasing Organization User" PageViewID="pgvPurchasingOrganizationUser" TabIndex="18">
                                    </telerik:RadTab>
                                </Tabs>
                            </telerik:RadTabStrip>
                            <telerik:RadMultiPage ID="rdMulPageUserMapping" runat="server" SkinID="Pages_MultiPage"
                                SelectedIndex="0" Height="340px">
                                <telerik:RadPageView ID="pgvOrganizationUnitUser" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD3"></td>
                                            <td class="TD4"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                            <td colspan="2">
                                                <asp:CheckBox AutoPostBack="true" ID="chkOrganizationUnitInfo" runat="server" OnCheckedChanged="chkOrganizationUnitInfo_CheckedChanged"
                                                    TabIndex="7" />
                                                <asp:Label ID="lblOrganizationUnitInfo" runat="server" Text="Organization unit user role"
                                                    Font-Italic="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdOrganizationUnitInfo" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        AllowMultiRowEdit="true" OnPreRender="grdOrganizationUnitInfo_PreRender" OnNeedDataSource="grdOrganizationUnitInfo_NeedDataSource"
                                        OnItemCreated="grdOrganizationUnitInfo_ItemCreated" OnItemDataBound="grdOrganizationUnitInfo_ItemDataBound"
                                        Height="300px" TabIndex="8">
                                        <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                            <Columns>
                                                <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                    ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" UniqueName="Select" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="OrganizationUnit" HeaderText="Organization Unit"
                                                    HeaderStyle-Width="250px" ReadOnly="true" UniqueName="OrganizationUnit" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                                    HeaderStyle-Width="250px" ReadOnly="true" UniqueName="Company" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="RoleCode" HeaderText="Role Code" HeaderStyle-Width="150px"
                                                    UniqueName="RoleCode@" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                                    HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="Role" HeaderText="Role" HeaderStyle-Width="250px"
                                                    UniqueName="Role$" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridNumericColumn DataField="UserID" HeaderText="User Organization Unit Company ID"
                                                    ReadOnly="true" UniqueName="UserID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="OrganizationUnitID" HeaderText="Organization Unit ID"
                                                    UniqueName="OrganizationUnitID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="RoleID" HeaderText="RoleID" UniqueName="RoleID#"
                                                    Visible="false" ItemStyle-HorizontalAlign="Right" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>



                                <telerik:RadPageView ID="pgvCompanyUser" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD3"></td>
                                            <td class="TD4"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                            <td>
                                                <asp:CheckBox AutoPostBack="true" ID="chkCompanyUser" runat="server" OnCheckedChanged="chkCompanyUser_CheckedChanged"
                                                    TabIndex="10" />
                                                <asp:Label ID="lblCompanyUser" runat="server" Text="Company user role" Font-Italic="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdCompanyUserInfo" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        OnPreRender="grdCompanyUserInfo_PreRender" OnNeedDataSource="grdCompanyUserInfo_NeedDataSource"
                                        OnItemCreated="grdCompanyUserInfo_ItemCreated" OnItemDataBound="grdCompanyUserInfo_ItemDataBound"
                                        AllowMultiRowEdit="true" Height="300px" TabIndex="11">
                                        <MasterTableView EditMode="InPlace">
                                            <Columns>
                                                <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                    ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" UniqueName="Select" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="Company" HeaderText="Company" HeaderStyle-Width="250px"
                                                    UniqueName="Company" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="RoleCode" HeaderText="Role Code" HeaderStyle-Width="150px"
                                                    UniqueName="RoleCode@" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                                    HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="Role" HeaderText="Role" HeaderStyle-Width="250px"
                                                    UniqueName="Role$" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridNumericColumn DataField="UserID" HeaderText="User Organization Unit Company ID"
                                                    ReadOnly="true" UniqueName="UserID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="RoleID" HeaderText="RoleID" UniqueName="RoleID#"
                                                    Visible="false" ItemStyle-HorizontalAlign="Right" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgTerritoryUser" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD3"></td>
                                            <td class="TD4"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                            <td>
                                                <asp:CheckBox AutoPostBack="true" ID="chkTerritoryUser" runat="server" OnCheckedChanged="chkTerritoryUser_CheckedChanged"
                                                    TabIndex="10" />
                                                <asp:Label ID="lblTerritoryUser" runat="server" Text="Territory User Assign" Font-Italic="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdTerritory" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        OnPreRender="grdTerritory_PreRender" OnNeedDataSource="grdTerritory_NeedDataSource"
                                        OnItemDataBound="grdTerritory_ItemDataBound"
                                        AllowMultiRowEdit="true" Height="300px" TabIndex="11">
                                        <MasterTableView EditMode="InPlace">
                                            <Columns>
                                                <%-- <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                    ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" UniqueName="Select" HeaderStyle-Font-Bold="true" />--%>
                                                <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdTerritory_ToggleRowSelection"
                                                            AutoPostBack="True" />
                                                    </ItemTemplate>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="headerChkbox" runat="server" TabIndex="21" OnCheckedChanged="grdTerritory_ToggleSelectedState"
                                                            AutoPostBack="True" />
                                                    </HeaderTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="TerritoryCode" HeaderText="Code" HeaderStyle-Width="100px" ReadOnly="true"
                                                    UniqueName="Code" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridBoundColumn DataField="Territory" HeaderText="Territory" HeaderStyle-Width="150px" ReadOnly="true"
                                                    UniqueName="Territory" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridNumericColumn DataField="TerritoryID" HeaderText="TerritoryID" UniqueName="TerritoryID"
                                                    Visible="false" ItemStyle-HorizontalAlign="Right" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridTemplateColumn UniqueName="Map_Cities" HeaderStyle-Width="100px" HeaderText="Map Cities"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="true">
                                                    <EditItemTemplate>
                                                        <asp:LinkButton ID="lnkbtnMap_Cities" CssClass="LinkEffect" runat="server" Text="....." OnClick="lnkbtnMap_Cities_Click"></asp:LinkButton>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>

                                <telerik:RadPageView ID="pgCustomerAreaUser" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1_1"></td>
                                            <td class="TD1_3"></td>
                                            <td class="TD1_2"></td>
                                            <td class="TD1_5"></td>
                                            <td class="TD1_4"></td>
                                            <td class="TD1_7"></td>
                                            <td class="TD1_6"></td>
                                            <td class="TD1_8"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox AutoPostBack="true" ID="chkCustomerArea" runat="server" OnCheckedChanged="chkCustomerArea_CheckedChanged"
                                                    TabIndex="10" />
                                                <asp:Label ID="Label3" runat="server" Text="Assign Area"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblState" runat="server" Text="State"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbState" runat="server" TabIndex="11" AutoPostBack="true" Filter="Contains" MarkFirstMatch="true"
                                                    OnSelectedIndexChanged="cmbState_SelectedIndexChanged">
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCity" runat="server" Text="City"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCity" runat="server" TabIndex="12" AutoPostBack="true" Filter="Contains" MarkFirstMatch="true"
                                                    OnSelectedIndexChanged="cmbCity_SelectedIndexChanged">
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblStation" runat="server" Text="Station"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbStation" runat="server" SkinID="Pages_Combo_WithoutWidth" Filter="Contains" MarkFirstMatch="true"
                                                    Width="160px" TabIndex="13">
                                                </telerik:RadComboBox>
                                            </td>
                                            <%--    </tr>
                                        <tr>--%>
                                            <td align="right">
                                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="14" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblArea" runat="server" Text="Area" Visible="false"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbArea" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                                    Width="160px" TabIndex="6" Visible="false">
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdCustomerArea" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        OnPreRender="grdCustomerArea_PreRender" OnNeedDataSource="grdCustomerArea_NeedDataSource"
                                        OnItemDataBound="grdCustomerArea_ItemDataBound"
                                        AllowMultiRowEdit="true" Height="270px" TabIndex="16">
                                        <MasterTableView EditMode="InPlace">
                                            <Columns>
                                                <%-- <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                    ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" UniqueName="Select" HeaderStyle-Font-Bold="true" />--%>
                                                <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdCustomerArea_ToggleRowSelection"
                                                            AutoPostBack="True" />
                                                    </ItemTemplate>
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="headerChkbox" runat="server" TabIndex="21" OnCheckedChanged="grdCustomerArea_ToggleSelectedState"
                                                            AutoPostBack="True" />
                                                    </HeaderTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="CustomerAreaCode" HeaderText="Code" HeaderStyle-Width="100px" ReadOnly="true"
                                                    UniqueName="CustomerAreaCode" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridBoundColumn DataField="CustomerArea" HeaderText="CustomerArea" HeaderStyle-Width="150px" ReadOnly="true"
                                                    UniqueName="CustomerArea" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridNumericColumn DataField="CustomerAreaID" HeaderText="CustomerAreaID" UniqueName="CustomerAreaID"
                                                    Visible="false" ItemStyle-HorizontalAlign="Right" NumericType="Number" DataType="System.Int32" />
                                                <%--<telerik:GridTemplateColumn UniqueName="Map_Cities" HeaderStyle-Width="100px" HeaderText="Map Cities"
                                                      ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="true">
                                                 <EditItemTemplate>
                                                 <asp:LinkButton ID="lnkbtnMap_Cities" CssClass="LinkEffect"  runat="server" Text="....." OnClick="lnkbtnMap_Cities_Click"></asp:LinkButton>
                                                </EditItemTemplate> 
                                                </telerik:GridTemplateColumn>--%>
                                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>

                                <%--sudhir--%>

                                <telerik:RadPageView ID="pgvSalesOrganizationUser" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <%-- <table class="PanelTable">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD3"></td>
                                            <td class="TD4"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                            <td colspan="2">
                                                
                                               <asp:CheckBox AutoPostBack="true" ID="chkSalesOrganizationUser" runat="server" OnCheckedChanged="chkSalesOrganizationUser_CheckedChanged"
                                                    TabIndex="15"  />
                                               <asp:Label ID="lblSalesOrganizationUser" runat="server" Text="Sales Organization User role"
                                                    Font-Italic="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>--%>
                                    <telerik:RadGrid ID="grdSalesOrganizationUser" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        AllowMultiRowEdit="true" OnPreRender="grdSalesOrganizationUser_PreRender" OnNeedDataSource="grdSalesOrganizationUser_NeedDataSource"
                                        OnItemCreated="grdSalesOrganizationUser_ItemCreated" OnItemDataBound="grdSalesOrganizationUser_ItemDataBound"
                                        Height="300px" TabIndex="8">
                                        <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                            <Columns>
                                                <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                    ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" UniqueName="Select" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="SalesOrganization" HeaderText="Sales Organization"
                                                    HeaderStyle-Width="250px" ReadOnly="true" UniqueName="SalesOrganization" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                                    HeaderStyle-Width="250px" ReadOnly="true" UniqueName="Company" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="RoleCode" HeaderText="Role Code" HeaderStyle-Width="150px"
                                                    UniqueName="RoleCode@" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                                    HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="Role" HeaderText="Role" HeaderStyle-Width="250px"
                                                    UniqueName="Role$" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridNumericColumn DataField="UserID" HeaderText="Sales Organization User Company ID"
                                                    ReadOnly="true" UniqueName="UserID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="SalesOrganizationID" HeaderText="Sales Organization ID"
                                                    UniqueName="SalesOrganizationID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="RoleID" HeaderText="RoleID" UniqueName="RoleID#"
                                                    Visible="false" ItemStyle-HorizontalAlign="Right" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>

                                <%--sudhir--%>
                                <%--sudhir--%>

                                <telerik:RadPageView ID="pgvPurchasingOrganizationUser" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <%--<table class="PanelTable">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD3"></td>
                                            <td class="TD4"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                            <td colspan="2">
                                                
                                               <asp:CheckBox AutoPostBack="true" ID="chkPurchasingOrganizationUser" runat="server" OnCheckedChanged="chkPurchasingOrganizationUser_CheckedChanged"
                                                TabIndex="18"/>
                                               <asp:Label ID="lblPurchasingOrganizationUser" runat="server" Text="Purchasing Organization User role"
                                                    Font-Italic="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>--%>
                                    <telerik:RadGrid ID="grdPurchasingOrganizationUser" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        AllowMultiRowEdit="true" OnPreRender="grdPurchasingOrganizationUser_PreRender" OnNeedDataSource="grdPurchasingOrganizationUser_NeedDataSource"
                                        OnItemCreated="grdPurchasingOrganizationUser_ItemCreated" OnItemDataBound="grdPurchasingOrganizationUser_ItemDataBound"
                                        Height="300px" TabIndex="8">
                                        <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                            <Columns>
                                                <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                    ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" UniqueName="Select" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="PurchasingOrganization" HeaderText="Purchasing Organization"
                                                    HeaderStyle-Width="250px" ReadOnly="true" UniqueName="PurchasingOrganization" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                                    HeaderStyle-Width="250px" ReadOnly="true" UniqueName="Company" ItemStyle-HorizontalAlign="Left"
                                                    ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="RoleCode" HeaderText="Role Code" HeaderStyle-Width="150px"
                                                    UniqueName="RoleCode@" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                                    HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="Role" HeaderText="Role" HeaderStyle-Width="250px"
                                                    UniqueName="Role$" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                                <telerik:GridNumericColumn DataField="UserID" HeaderText="Purchasing Organization User Company ID"
                                                    ReadOnly="true" UniqueName="UserID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="PurchasingOrganizationID" HeaderText="Purchasing Organization ID"
                                                    UniqueName="PurchasingOrganizationID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridNumericColumn DataField="RoleID" HeaderText="RoleID" UniqueName="RoleID#"
                                                    Visible="false" ItemStyle-HorizontalAlign="Right" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>

                                <%--sudhir--%>
                            </telerik:RadMultiPage>
                        </td>
                    </tr>
                </table>
            </div>
        </div>

        <br />
        <asp:LinkButton ID="lnkbtnSalesAreaMapping" runat="server" Text="Mapp Sales Area"
            CssClass="Operation_Button" TabIndex="0" Visible="false" />

        <%----------------------------------------------Add Additional Remark Link---------------------------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label4" runat="server" Text="User Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlLinkButton" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnAddAdditionalInformation" runat="server" Text="Add Additional Remark"
                                    CssClass="Operation_Button" TabIndex="48" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnIPADDRESSMapping" runat="server" Text="IP Address Mapping"
                                    CssClass="Operation_Button" TabIndex="49" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnUserConfigration" runat="server" Text="User Configration"
                                    CssClass="Operation_Button" TabIndex="50" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkUserLoginstatus" runat="server" Text="User Login Status"
                                    CssClass="Operation_Button" TabIndex="51" OnClick="lnkUserLoginstatus_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkMappOffice" runat="server" Text="Map Office"
                                    CssClass="Operation_Button" TabIndex="51"  />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnProcessMapping" runat="server" Text="Process Mapping"
                                    CssClass="Operation_Button" TabIndex="51"  />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <%-----------------------------------------------------------------operation panel --------------------------------------------------%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="21"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="22">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="15" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="16" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="17" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="18" Visible="false" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="19" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="20" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%-------------------pnlmessage-------------------------------------------------%>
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
        <%------------------------------------------tool tip------------------------------%>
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
                <tr>
                    <td align="right">
                        <asp:Label ID="lblPass" runat="server" Text="Password : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblPassWord1" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpLoginUserStatus" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1200px" Height="200px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label5" runat="server" Text="Login User Details:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>

            <table class="PanelTable" border="0">

                <tr>
                    <td colspan="8">
                        <telerik:RadGrid ID="grdLoginUserStatus" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Reports"
                            TabIndex="-1" AllowMultiRowEdit="false" Height="160px">
                            <MasterTableView CommandItemDisplay="None">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="UserID" UniqueName="UserID" HeaderText="Type" ReadOnly="true"
                                        DataType="System.String" Visible="false" />
                                    <telerik:GridBoundColumn DataField="LogInTime" UniqueName="LogInTime" HeaderText="LogIn Time" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="LogOutTime" UniqueName="LogOut Time" HeaderText="LogOutTime Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="IsAvailable" UniqueName="IsAvailable" HeaderText="IsAvailable" ReadOnly="true"
                                        DataType="System.Boolean" HeaderStyle-Width="10px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="LastLoginDateTime" UniqueName="LastLogin DateTime" HeaderText="LastLogin DateTime" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Source" UniqueName="Source" HeaderText="Source" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="IPAddress" UniqueName="IPAddress" HeaderText="IPAddress" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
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
                    <asp:Label ID="lblUserInformation" runat="server" Text="The security of the information stored on the computer is as strong as the method used to identify the users who log on to it. Organizations need to consider the protection of their corporate resources by improving the mechanisms for user authentication at the time of login. User can be map to required organization unit, warehouse, Sales organization or purchasing organization with appropriate privileges via role."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
        <%--------------------------------------tool tip ends here-----------------------------------------%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" SetFocusOnError="True" ControlToValidate="txtCode"
                Display="None" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                SetFocusOnError="True" ValidationGroup="SavingValidation" Display="None"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEmailID" runat="server" ControlToValidate="txtEmailID"
                SetFocusOnError="True" ValidationGroup="SavingValidation" Display="None" ErrorMessage="Please Provide EmailID" Text="*"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvLanguage" runat="server" ControlToValidate="cmbLanguage"
                SetFocusOnError="True" ValidationGroup="SavingValidation" Display="None" ErrorMessage="Please Select Language" Text="*"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvMobileNo" runat="server" ControlToValidate="txtPhoneNo"
                SetFocusOnError="True" ValidationGroup="SavingValidation" Display="None" ErrorMessage="Please Provide Mobile No." Text="*"></asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvLoginType" runat="server" ControlToValidate="cmbLoginType"
                SetFocusOnError="True" ValidationGroup="SavingValidation" Display="None" ErrorMessage="Please Select Login Type." Text="*"></asp:RequiredFieldValidator>

            <%--<asp:RequiredFieldValidator ID="rqfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                SetFocusOnError="True" ValidationGroup="SavingValidation" Display="None"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
