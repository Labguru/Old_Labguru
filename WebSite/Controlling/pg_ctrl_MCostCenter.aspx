<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ctrl_MCostCenter.aspx.cs"
    Inherits="DentaSoft.Controlling.pg_ctrl_MCostCenter" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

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

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmCostCenter" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
            ClientEvents-OnRequestStart="centerLoadingPanel" EnablePageHeadUpdate="false">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdEmployeeInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdEmployeeInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdEmployeeInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdEmployeeInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSearchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtControllingAreaCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtControllingAreaCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtControllingArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfControllingAreaID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnControllingArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtControllingAreaCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtControllingArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfControllingAreaID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtParentCostCenterCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfParentCostCenterID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtParentCostCenterCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtParentCostCenterDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnParentCostCenterCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnParentCostCenterCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnParentCostCenterCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtParentCostCenterCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtParentCostCenterDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfParentCostCenterID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCostCenterGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCostCenterGroupID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCostCenterGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCostCenterGroupDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCostCenterGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCostCenterGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCostCenterGroupID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCostCenterGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCostCenterGroupDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkIsPrimary">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="chkIsPrimary" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfParentCostCenterID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtParentCostCenterCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtParentCostCenterDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnParentCostCenterCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblParentCostCenter" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmployeeCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmployeeDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEmployeeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnEmployee" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmployeeCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtEmployeeDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEmployeeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnEmployee" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="txtCityGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCityGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCityGroupDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCityGroupID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCityGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCityGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCityGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCityGroupDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCityGroupID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCityGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdEmployeeInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>

        </telerik:RadAjaxManager>
        <%---------------ajax work over------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="COST CENTER" SkinID="ScreenInformation"
                        class="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%-----------------------------------------------------pnlCostCenter-------------------------------------%>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCostCenter" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Finance_Text_Mid" TabIndex="1"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSearchCode_Click" TabIndex="-1" />
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>&nbsp
                            </td>
                            <td>
                                <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="2" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIsPrimary" runat="server" Text="Is primary" AutoPostBack="true"
                                    OnCheckedChanged="chkIsPrimary_CheckedChanged" TabIndex="3"></asp:CheckBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIsDeactivate" runat="server" Text="Deactivate"
                                   TabIndex="4"></asp:CheckBox>
                            </td>
                        </tr>
                        <tr style="display: none">
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblControllingArea" runat="server" Text="Controlling area" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtControllingAreaCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="True" OnTextChanged="txtControllingAreaCode_TextChanged"
                                    TabIndex="5">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnControllingArea" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnControllingArea_click" />
                                <asp:HiddenField ID="hdfControllingAreaID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtControllingArea" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblParentCostCenter" runat="server" Text="Parent cost center"> </asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtParentCostCenterCode" runat="server" SkinID="Finance_Text_Mid"
                                    OnTextChanged="txtParentCostCenterCode_TextChanged" AutoPostBack="true" TabIndex="6"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnParentCostCenterCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnParentCostCenterCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtParentCostCenterDescription" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                                    TabIndex="-1" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfParentCostCenterID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblCostCenterGroup" Visible="false" runat="server" Text="Cost center group"
                                    SkinID="RequiredField"> </asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCostCenterGroupCode" Visible="false" runat="server" SkinID="Finance_Text_Mid"
                                    OnTextChanged="txtCostCenterGroupCode_TextChanged" AutoPostBack="true" TabIndex="4"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCostCenterGroupCode" Visible="false" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCostCenterGroupCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCostCenterGroupDescription" Visible="false" runat="server"
                                    SkinID="Finance_Text_ReadOnly_Mid" TabIndex="-1" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCostCenterGroupID" runat="server" />
                            </td>
                        </tr>

                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtEmployeeCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="True" OnTextChanged="txtEmployeeCode_TextChanged"
                                    TabIndex="7">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmployee" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnEmployee_Click" />
                                <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployeeDescription" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                         <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblCityGroup" runat="server" Text="City Group"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCityGroupCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="True" OnTextChanged="txtCityGroupCode_TextChanged"
                                    TabIndex="8">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCityGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCityGroup_Click" />
                                <asp:HiddenField ID="hdfCityGroupID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCityGroupDescription" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Employee Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdEmployeeInformation" runat="server" SkinID="Finance_Grid_Without_Height"
                                    Height="270px" OnPreRender="grdEmployeeInformation_PreRender" OnNeedDataSource="grdEmployeeInformation_NeedDataSource"
                                    OnItemCreated="grdEmployeeInformation_ItemCreated" OnItemDataBound="grdEmployeeInformation_ItemDataBound"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdEmployeeInformation_ItemCommand">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdEmployeeInformation)" TabIndex="10">
                                            </asp:LinkButton>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblFixedColumnText" Text="Selected Controlling Area : " runat="server" SkinID="No_Skin"></asp:Label>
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
                                            <telerik:GridNumericColumn DataField="CostCenterDetailID" UniqueName="CostCenterDetailID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ControllingAreaID" UniqueName="ControllingAreaID#" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ControllingAreaCode" runat="server" UniqueName="ControllingAreaCode@"
                                                HeaderStyle-Font-Bold="true" HeaderText="ControllingArea Code" HeaderStyle-Width="150px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="ControllingArea" UniqueName="ControllingArea$" HeaderText="Controlling Area"
                                                HeaderStyle-Width="200px" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                            <telerik:GridDateTimeColumn DataField="FromDate" UniqueName="FromDate#"
                                                HeaderText="From Date" HeaderStyle-Width="120px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridDateTimeColumn DataField="ToDate" UniqueName="ToDate" HeaderText="To Date"
                                                HeaderStyle-Width="120px" DataType="System.DateTime" DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridBoundColumn DataField="Remarks" UniqueName="Remarks" HeaderText="Remarks"
                                                DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="Modificationby" UniqueName="Modificationby" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />

                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>



        <%------------------------------------------------------operation buttons---------------------------------------------------%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="7"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="8">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="9"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="10"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="11" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="12" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="13" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="14" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="15" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" OnClick="btnLanguage_Click" TabIndex="16" />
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
                                SkinID="MetaCube_vSummary" />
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
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />

        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            InitialBehaviors="Maximize" Behaviors="None" Modal="true" VisibleStatusbar="false"
            DestroyOnClose="true" OnClientShow="ClientShow" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation" AutoCompleteType="Disabled">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvParentCostCenter" runat="server" ControlToValidate="txtParentCostCenterCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCostCenterGroup" Enabled="false" runat="server"
                ControlToValidate="txtCostCenterGroupCode" Display="None" SetFocusOnError="True"
                ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvControllingArea" runat="server" ControlToValidate="txtControllingAreaCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation" TabIndex="-1">
            </asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
