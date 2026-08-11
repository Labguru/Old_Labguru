<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MEligibilityAndRecoveryRule.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MEligibilityAndRecoveryRule" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
    <form id="frmMEligibilityAndRecoveryRule" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="centerLoadingPanel"
        EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabdetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpagedetails" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndActivate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbVersionno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtRuleCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnRuleCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityandRecoveryRulesInformation" />
                    <telerik:AjaxUpdatedControl ControlID="grdExceptionEmployee" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="ELIGIBILITY AND RECOVERY RULES"
                    SkinID="ScreenInformation" class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <%--<table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true" TabIndex="-1">                            
                    </telerik:RadNumericTextBox>                    
                    <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                        Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="-1"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                        CssClass="Operation_Button" CommandName="GoToRecord" TabIndex="-1"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton_Top" runat="server">
                    <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" />
                    <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                    <%--<asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" CommandName="SaveAndAuthorize" OnClick="btnSaveAndAuthorize_Click"
                        ValidationGroup="SavingValidation" />
                    <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                </asp:Panel>
            </td>
        </tr>
    </table>--%>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlEligibilityandRecoveryRulesInformation" runat="server">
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
                            <asp:Label ID="lblRuleFor" runat="server" Text="Rule for" SkinID="RequiredField">
                            </asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbRuleFor" runat="server" SkinID="HR_Combo" TabIndex="1">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvRuleFor" runat="server" ControlToValidate="cmbRuleFor"
                                TabIndex="1" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField">
                            </asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="HR_Combo" TabIndex="2">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblVersionno" runat="server" Text="Version no.">
                            </asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbVersionno" runat="server" SkinID="HR_Combo" AutoPostBack="true"
                                TabIndex="3" OnSelectedIndexChanged="cmbVersionno_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRuleCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField">
                            </asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtRuleCode" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnRuleCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnRuleCode_Click" />
                            <asp:RequiredFieldValidator ID="rqfvRuleCode" runat="server" ControlToValidate="txtRuleCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            <asp:HiddenField ID="hdfRuleID" runat="server" />
                            <asp:HiddenField ID="hdfParentRuleID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRuleDescription" Text="Description" runat="server" SkinID="RequiredAndUniqueField">
                            </asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtRule" runat="server" SkinID="HR_Text" AutoCompleteType="Disabled"
                                TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvRule" runat="server" ControlToValidate="txtRule"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEffectiveFrom" runat="server" Text="Effective from"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpEffectiveFrom" runat="server" SkinID="HR_DTP" Enabled="false"
                                TabIndex="-1">
                            </telerik:RadDatePicker>
                            <%--<asp:RequiredFieldValidator ID="rqfvEffectiveFrom" runat="server" ControlToValidate="dtpEffectiveFrom"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                        </td>
                        <td>
                            <asp:Label ID="lblNewEffectiveFrom" runat="server" Text="New effective from" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpNewEffectiveFrom" runat="server" SkinID="HR_DTP" TabIndex="7">
                            </telerik:RadDatePicker>
                            <asp:RequiredFieldValidator ID="rqfvNewEffectiveFrom" runat="server" ControlToValidate="dtpNewEffectiveFrom"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" TabIndex="8" />
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:Label ID="lblRemark" Text="Remark" runat="server">
                            </asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="HR_Text_Remark" TabIndex="9">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <telerik:RadTabStrip ID="rdtabdetails" runat="server" MultiPageID="rdmulpagedetails"
                SkinID="HR_RadTabStrip" SelectedIndex="0">
                <Tabs>
                    <telerik:RadTab Text="Salary Head Information" PageViewID="pgvSalaryHeadInformation"
                        TabIndex="11">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Eligibility Rules" PageViewID="pgvEligibilityRules" TabIndex="13">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Exception Employee Information" PageViewID="pgvExceptionEmployee"
                        TabIndex="24">
                    </telerik:RadTab>
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rdmulpagedetails" runat="server" SelectedIndex="0" Height="262px"
                SkinID="HR_MultiPage">
                <telerik:RadPageView ID="pgvSalaryHeadInformation" runat="server" SkinID="HR_RadPageView_Without_Border">
                    <telerik:RadGrid SkinID="HR_Grid_Without_Height_Max_Width" ID="grdSalaryHeadInformation"
                        runat="server" OnPreRender="grdSalaryHeadInformation_PreRender" OnNeedDataSource="grdSalaryHeadInformation_NeedDataSource"
                        OnItemCreated="grdSalaryHeadInformation_ItemCreated" OnItemDataBound="grdSalaryHeadInformation_ItemDataBound"
                        ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdSalaryHeadInformation_ItemCommand"
                        Height="260px">
                        <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdSalaryHeadInformation)" TabIndex="12">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnText" Text="Selected Salary Head: " runat="server" SkinID="No_Skin"></asp:Label>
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
                                <telerik:GridNumericColumn DataField="EligibilityAndRecoveryRuleSalaryHeadID" UniqueName="EligibilityAndRecoveryRuleSalaryHeadID"
                                    Visible="false" ReadOnly="true" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="EligibilityAndRecoveryRuleID" UniqueName="EligibilityAndRecoveryRuleID"
                                    Visible="false" ReadOnly="true" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="SalaryHeadID" UniqueName="SalaryHeadID#" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="SalaryHeadCode" HeaderText="Salary Head Code"
                                    UniqueName="SalaryHeadCode@" DataType="System.String" HeaderStyle-Font-Bold="true"
                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="SalaryHead" HeaderText="Salary Head" UniqueName="SalaryHead$"
                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                    HeaderStyle-Width="150px" />
                                <telerik:GridDropDownColumn DataField="RelationalOperationID" UniqueName="RelationalOperationID#"
                                    HeaderText="Relational Operation" HeaderStyle-Width="150px" DataType="System.Byte"
                                    ListTextField="Description" ListValueField="RelationalOperationID" DataSourceID="dsRelationalOperationID"
                                    HeaderStyle-Font-Bold="true">
                                </telerik:GridDropDownColumn>
                                <telerik:GridBoundColumn DataField="RelationalOperation" UniqueName="RelationalOperation"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridNumericColumn DataField="PercentageOfSalaryHeadValue" HeaderText="Percentage Of Salary Head Value"
                                    ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                                    HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Language)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridTemplateColumn DataField="Language" UniqueName="Language" HeaderText="Lang.."
                                    HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvEligibilityRules" runat="server" SkinID="HR_RadPageView_Without_Border">
                    <div class="Control_Holder_Head">
                        <div class="Control_Holder">
                            <asp:Panel ID="pnlEligibilityRules" runat="server">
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
                                            <asp:Label ID="lblPositionCode" runat="server" Text="Position">
                                            </asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtPositionCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                OnTextChanged="txtPositionCode_TextChanged" TabIndex="14">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnPositionCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnPositionCode_Click" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtPosition" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfParentPositionID" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDepartmentCode" runat="server" Text="Department">
                                            </asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtDepartmentCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                OnTextChanged="txtDepartmentCode_TextChanged" TabIndex="15">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnDepartmentCode_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtDepartment" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblProbationPeriod" runat="server" Text="Probation period" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtProbationPeriodUnit" runat="server" SkinID="HR_Tiny_TextBox"
                                                TabIndex="16" EnabledStyle-HorizontalAlign="Right" MinValue="0" MaxValue="922337203685476.5807"
                                                IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="true"
                                                NumberFormat-DecimalDigits="0" NumberFormat-AllowRounding="true">
                                            </telerik:RadNumericTextBox>
                                            <telerik:RadComboBox ID="cmbDurationTypeID" runat="server" SkinID="HR_Combo_Mid"
                                                TabIndex="17">
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblJobCode" runat="server" Text="Job">
                                            </asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtJobCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                OnTextChanged="txtJobCode_TextChanged" TabIndex="18">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnJobCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnJobCode_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtJob" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfJobID" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblRemainingYearsOfService" runat="server" Text="Remaining years of service"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtRemainingYearsOfService" runat="server" SkinID="HR_Text_Mid"
                                                EnabledStyle-HorizontalAlign="Right" TabIndex="19" MinValue="0" MaxValue="922337203685476.5807"
                                                IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="true"
                                                NumberFormat-DecimalDigits="0" NumberFormat-AllowRounding="true">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblGradeCode" runat="server" Text="Grade">
                                            </asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtGradeCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                TabIndex="20" OnTextChanged="txtGradeCode_TextChanged">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnGradeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnGradeCode_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtGrade" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfGradeID" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblMinimumAmount" Text="Minimum amount" runat="server" SkinID="NotAvalilableSearchFieldIndicator">
                                            </asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtMinimumAmount" runat="server" SkinID="HR_Text_Mid"
                                                EnabledStyle-HorizontalAlign="Right" TabIndex="21" MinValue="0" MaxValue="922337203685476.5807"
                                                IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="true"
                                                NumberFormat-DecimalDigits="2" NumberFormat-AllowRounding="false">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblReasonforChangeCode" runat="server" Text="Reason for change"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtReasonforChangeCode" runat="server" SkinID="HR_Text_Mid"
                                                AutoPostBack="true" OnTextChanged="txtReasonforChangeCode_TextChanged" TabIndex="22">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnReasonforChangeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnReasonforChangeCode_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtReasonforChange" runat="server" SkinID="HR_Text_ReadOnly"
                                                TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfReasonforChangeUserDefineTypeID" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblMaximumAmount" Text="Maximum amount" runat="server" SkinID="NotAvalilableSearchFieldIndicator">
                                            </asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtMaximumAmount" runat="server" SkinID="HR_Text_Mid"
                                                EnabledStyle-HorizontalAlign="Right" TabIndex="23" MinValue="0" MaxValue="922337203685476.5807"
                                                IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="true"
                                                NumberFormat-DecimalDigits="2" NumberFormat-AllowRounding="false">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </div>
                    </div>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvExceptionEmployee" runat="server" SkinID="HR_RadPageView_Without_Border">
                    <telerik:RadGrid ID="grdExceptionEmployee" runat="server" SkinID="HR_Grid_Without_Height_Max_Width"
                        OnPreRender="grdExceptionEmployee_PreRender" OnNeedDataSource="grdExceptionEmployee_NeedDataSource"
                        OnItemCreated="grdExceptionEmployee_ItemCreated" OnItemDataBound="grdExceptionEmployee_ItemDataBound"
                        OnItemCommand="grdExceptionEmployee_ItemCommand" Height="260px">
                        <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdExceptionEmployee)" TabIndex="25">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnText" Text="Selected Employee: " runat="server" SkinID="No_Skin"></asp:Label>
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
                                <telerik:GridNumericColumn DataField="EligibilityAndRecoveryRuleEmployeeID" UniqueName="EligibilityAndRecoveryRuleEmployeeID"
                                    Visible="false" ReadOnly="true" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="EligibilityAndRecoveryRuleID" UniqueName="EligibilityAndRecoveryRuleID"
                                    Visible="false" ReadOnly="true" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID#" Visible="false"
                                    NumericType="Number" />
                                <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode@" HeaderText="Employee Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee$" HeaderText="Employee Name"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <%--<telerik:GridCheckBoxColumn DataField="Exception" UniqueName="Exception" HeaderText="Exception"
                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />--%>
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Language)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridTemplateColumn DataField="Language" UniqueName="Language" HeaderText="Lang.."
                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
            </telerik:RadMultiPage>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="33"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="34">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="lblRecord1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="35"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="36"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSaveAndActivate" runat="server" Text="Save & Activate" CssClass="Operation_Button"
                        Width="87px" CommandName="SaveAndActivate" OnClick="btnSaveAndActivate_Click"
                        TabIndex="26" ValidationGroup="SavingValidation" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        TabIndex="27" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="28" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        TabIndex="29" Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        TabIndex="30" Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        TabIndex="31" Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        TabIndex="32" Width="60px" CommandName="Language" />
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
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfModuleID" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:SqlDataSource ID="dsRelationalOperationID" runat="server" OnInit="dsRelationalOperationID_Init">
    </asp:SqlDataSource>
    </form>
</body>
</html>
