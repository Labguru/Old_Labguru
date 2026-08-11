<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MLoanSetUp.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MLoanSetUp" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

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
    <form id="frmMLoanSetup" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAmendmentNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtLoanCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnLoanCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDisbursementElementCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPrincipalRecoveryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtInterestRecoveryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPenalInterestRecoveryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlLoanInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEligibilityRule" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIntrestSection" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlInstallmentDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalaryHeadMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOtherDetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="LOAN SETUP"
                    class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlLoanInformation" runat="server">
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
                            <asp:Label ID="lblLoanCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtLoanCode" runat="server" SkinID="HR_Text_Mid"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfLoanID" runat="server" />
                            <asp:HiddenField ID="hdfParentLoanId" runat="server" />
                            <asp:ImageButton ID="imgbtnLoanCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnLoanCode_click" TabIndex="-1" />
                            <asp:RequiredFieldValidator ID="rqfvLoanCode" runat="server" ControlToValidate="txtLoanCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtDescription" runat="server"
                                SkinID="HR_Text_Mid" TabIndex="2">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="HR_Combo" TabIndex="3">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvStatusID" runat="server" ControlToValidate="cmbStatus"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" TabIndex="4" />
                        </td>
                        <td>
                            <%--                                <telerik:RadDatePicker SkinID="HR_DTP"    ID="dtpEffectiveFrom" runat="server" ></telerik:RadDatePicker>--%>
                        </td>
                        <td>
                            <%--                                <asp:Label ID="lblEffectiveTo" runat="server" Text="Effective to" ></asp:Label>--%>
                        </td>
                        <td>
                            <%--                                <telerik:RadDatePicker SkinID="HR_DTP"    ID="dtpEffectiveTo" runat="server" ></telerik:RadDatePicker>--%>
                        </td>
                        <td>
                            <asp:Label ID="lblAmendmentNo" runat="server" Text="Amendment no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbAmendmentNo" runat="server" SkinID="HR_Combo" OnSelectedIndexChanged="cmbAmendmentNo_SelectedIndexChanged"
                                AutoPostBack="true" TabIndex="5">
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
                <asp:Label ID="lblEligibilityRule" runat="server" Text="Eligibility Rule" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlEligibilityRule" runat="server">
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
                            <asp:Label ID="lblEligibiltyRule" runat="server" Text="Eligibilty rule"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_Mid" ID="txtEligibiltyRuleCode"
                                runat="server" AutoPostBack="true" OnTextChanged="txtEligibiltyRuleCode_TextChanged"
                                TabIndex="6">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbntEligibiltyRuleCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbntEligibiltyRuleCode_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_ReadOnly" ID="txtEligibiltyRuleDescription"
                                runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEligibiltyRuleID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblIntrestSection" runat="server" Text="Intrest Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlIntrestSection" runat="server">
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
                            <asp:Label ID="lblIntrestRate" runat="server" Text="Intrest rate" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtIntrestRate" runat="server"
                                SkinID="HR_Text_Mid" TabIndex="7">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvIntrestRate" runat="server" ControlToValidate="txtIntrestRate"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblFrequency" runat="server" Text="Frequency" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbFrequency" runat="server" SkinID="HR_Combo" TabIndex="8">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvFrequency" runat="server" ControlToValidate="cmbFrequency"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblInstallmentDetails" runat="server" Text="Installment Details" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlInstallmentDetails" runat="server">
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
                            <asp:Label ID="lblMinimumNoOfPrincipalInstallments" runat="server" Text="Min prin. installments"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox SkinID="HR_Text_Mid" ID="txtMinimumNoOfPrincipalInstallments"
                                runat="server" MinValue="0" NumberFormat-DecimalDigits="0" TabIndex="9">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblMaximumNoOfPrincipalInstallments" runat="server" Text="Max prin. installments"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox SkinID="HR_Text_Mid" ID="txtMaximumNoOfPrincipalInstallments"
                                runat="server" MinValue="0" NumberFormat-DecimalDigits="0" TabIndex="10">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblMinimumNoOfInterestInstallments" runat="server" Text="Min int. installments"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox SkinID="HR_Text_Mid" ID="txtMinimumNoOfInterestInstallments"
                                runat="server" MinValue="0" NumberFormat-DecimalDigits="0" TabIndex="11">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblMaximumNoOfInterestInstallments" runat="server" Text="Max int. installments"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox SkinID="HR_Text_Mid" ID="txtMaximumNoOfInterestInstallments"
                                runat="server" MinValue="0" NumberFormat-DecimalDigits="0" TabIndex="12">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSalaryHeadMapping" runat="server" Text="Salary Head Mapping" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSalaryHeadMapping" runat="server">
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
                            <asp:Label ID="lblDisbursementElement" runat="server" Text="Disbursement" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_Mid" ID="txtDisbursementElementCode"
                                runat="server" AutoPostBack="true" OnTextChanged="txtDisbursementElementCode_TextChanged"
                                TabIndex="13">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDisbursementElement" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDisbursementElement_click" TabIndex="-1" />
                            <asp:RequiredFieldValidator ID="rqfvDisbursementElement" runat="server" ControlToValidate="txtDisbursementElementCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_ReadOnly" ID="txtDisbursementElementDescription"
                                runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDisbursementElementID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPrincipalRecovery" runat="server" Text="Principal recovery" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_Mid" ID="txtPrincipalRecoveryCode"
                                runat="server" AutoPostBack="true" OnTextChanged="txtPrincipalRecoveryCode_TextChanged"
                                TabIndex="14">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPrincipalRecovery" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPrincipalRecovery_click" TabIndex="-1" />
                            <asp:RequiredFieldValidator ID="rqfvPrincipalRecovery" runat="server" ControlToValidate="txtPrincipalRecoveryCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_ReadOnly" ID="txtPrincipalRecoveryDescription"
                                runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPrincipalRecoveryID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblInterestRecovery" runat="server" Text="Interest recovery" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_Mid" ID="txtInterestRecoveryCode"
                                runat="server" AutoPostBack="true" OnTextChanged="txtInterestRecoveryCode_TextChanged"
                                TabIndex="15">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnInterestRecovery" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnInterestRecovery_click" TabIndex="-1" />
                            <asp:RequiredFieldValidator ID="rqfvInterestRecovery" runat="server" ControlToValidate="txtInterestRecoveryCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_ReadOnly" ID="txtInterestRecoveryDescription"
                                runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfInterestRecoveryID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPenalInterestRecovery" runat="server" Text="Penal int. recovery"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_Mid" ID="txtPenalInterestRecoveryCode"
                                runat="server" AutoPostBack="true" OnTextChanged="txtPenalInterestRecoveryCode_TextChanged"
                                TabIndex="16">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPenalInterestRecovery" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPenalInterestRecovery_click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="HR_Text_ReadOnly" ID="txtPenalInterestRecoveryDescription"
                                runat="server" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPenalInterestRecoveryID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblOtherDetails" runat="server" Text="Other Details" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlOtherDetails" runat="server">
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
                        <td valign="top">
                            <asp:Label ID="lblComments" runat="server" Text="Comments"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtComments" runat="server" SkinID="HR_Text_Remark"
                                TabIndex="17">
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
                <asp:Label ID="lblAdditionalInformation" runat="server" Text="Additional Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlAdditionalInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 20%">
                            <asp:LinkButton ID="lnkbtnSupportingDocumentDetail" TabIndex="18" runat="server"
                                Text="Supporting Document Details" CssClass="Operation_Button" Enabled="false"></asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%--    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSupportingDocumentDetail" runat="server" Text="Supporting Document Detail"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlSupportingDocumentDetail" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdSupportingDocument" runat="server" SkinID="HR_Grid_Without_Height"
                            OnPreRender="grdSupportingDocument_PreRender" OnNeedDataSource="grdSupportingDocument_NeedDataSource"
                            OnItemDataBound="grdSupportingDocument_ItemDataBound"
                            AllowMultiRowEdit="true" Height="200px" AutoGenerateColumns="false">
                            <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace">
                                <Columns>
                                    <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                        ItemStyle-Width="45px" HeaderStyle-Width="40px" UniqueName="Select" ItemStyle-HorizontalAlign="Center" />
                                    <telerik:GridNumericColumn DataField="LoanSetupID" UniqueName="LoanSetupID" Visible="false"
                                        ReadOnly="true" NumericType="Number" />
                                    <telerik:GridNumericColumn DataField="SupportedDocumentUserDefineTypeID" UniqueName="SupportedDocumentUserDefineTypeID"
                                        Visible="false" ReadOnly="true" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="SupportedDocumentUserDefineTypeCode" UniqueName="SupportedDocumentUserDefineTypeCode"
                                        HeaderText="Supporting Document Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true"
                                        ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="SupportedDocumentUserDefineType" UniqueName="SupportedDocumentUserDefineType"
                                        HeaderText="Supported Document Description" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true"
                                        ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="SupportedDocumentUserDefineType1" UniqueName="SupportedDocumentUserDefineType1"
                                        HeaderText="Supported Document Description(Org.Lang.)" HeaderStyle-Width="250px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                    <telerik:GridCheckBoxColumn DataField="IsMandatory" UniqueName="IsMandatory" HeaderText="IsMandatory"
                                        DataType="System.Boolean" HeaderStyle-Width="140px" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>--%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="25"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" AutoPostBack="true" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="26">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="27"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="28"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="19" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="20" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="21" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="22" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize"
                        TabIndex="23" OnClick="btnSaveAndAuthorize_Click" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="24" />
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
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto" IsClientID="true">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="LOAN SETUP..."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfModuleID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
