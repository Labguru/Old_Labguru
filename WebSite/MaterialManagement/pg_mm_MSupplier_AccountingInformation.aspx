<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MSupplier_AccountingInformation.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MSupplier_AccountingInformation"
    Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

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
    <form id="frmMSupplier_AccountInformation" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompany">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompany">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierAccountingInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDunningData" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReconciliationAccount">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtReconciliationAccount" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReconciliationAccountDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReconciliationAccount">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtReconciliationAccount" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReconciliationAccountDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnReconciliationAccount" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtAuthorization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtAuthorization" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAuthorizationDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfAuthorizationDescriptionID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSearchAuthorization" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSearchAuthorization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSearchAuthorization" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAuthorization" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAuthorizationDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfAuthorizationDescriptionID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCashManagementGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCashManagementGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCashManagementGroupDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashManagementGroupID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSearchCashManagementGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSearchCashManagementGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSearchCashManagementGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCashManagementGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCashManagementGroupDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashManagementGroupID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReleaseGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtReleaseGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReleaseGroupDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReleaseGroupID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSearchReleaseGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSearchReleaseGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSearchReleaseGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReleaseGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtReleaseGroupDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReleaseGroupID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDunningProcedure">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDunningProcedure" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDunningDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDunningID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDunningProcedure" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAccountStatement" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblAccountStatement" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDunningProcedure">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDunningProcedure" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDunningProcedure" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDunningDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDunningID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAccountStatement" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblAccountStatement" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtToleranceGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtToleranceGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtToleranceGroupDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfToleranceGroupID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnToleranceGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnToleranceGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnToleranceGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtToleranceGroup" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtToleranceGroupDescription" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfToleranceGroupID" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPaymentBlockReasonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPaymentBlockReasonCode" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtLatePaymentBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfLatePaymentBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkBlockPayment" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBlockReason">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPaymentBlockReasonCode" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtLatePaymentBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfLatePaymentBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkBlockPayment" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkBlockPayment">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="chkBlockPayment" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblLatePaymentBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPaymentBlockReasonCode" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtLatePaymentBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfLatePaymentBlockReason" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="SUPPLIER ACCOUNT INFORMATION"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <%---------------------------top navigation--------------------------------%>
    <%------------------------general info------------------------------%>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlSupplierAccountingInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCompanyCap" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCompany" runat="server" OnTextChanged="txtCompany_TextChanged"
                                AutoPostBack="true" TabIndex="1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCompany" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCompany_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompanyDesc" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblCodeCap" runat="server" Text="Supplier" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Logistic_Text_Mid" OnTextChanged="txtCode_TextChanged"
                                AutoPostBack="true" TabIndex="2" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCode" runat="server" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" SkinID="CheckBox_NotAvalilableSearchFieldIndicator" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Accounting Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <%--------------------------------pnlaccounting info-----------------------------%>
            <asp:Panel ID="pnlAccountingInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td colspan="1">
                            <asp:Label ID="lblReconciliationAccount" runat="server" Text="Reconciliation a/c."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtReconciliationAccount" runat="server"
                                OnTextChanged="txtReconciliationAccount_TextChanged" AutoPostBack="true" TabIndex="3"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnReconciliationAccount" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnReconciliationAccount_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtReconciliationAccountDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfGeneralLedgerAccountID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblAuthorization" runat="server" Text="Authorization group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtAuthorization" runat="server"
                                OnTextChanged="txtAuthorization_TextChanged" AutoPostBack="true" TabIndex="4"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSearchAuthorization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSearchAuthorization_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtAuthorizationDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfAuthorizationDescriptionID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td colspan="1">
                            <asp:Label ID="lblCashManagementGroup" runat="server" Text="Cash management grp." Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCashManagementGroup" runat="server"
                                OnTextChanged="txtCashManagementGroup_TextChanged" AutoPostBack="true" TabIndex="5"  Visible="false"
                                AutoCompleteType="Disabled" Enabled="false">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSearchCashManagementGroup" runat="server" ImageUrl="../Image/Component_Search.png"  Visible="false"
                                OnClick="imgbtnSearchCashManagementGroup_Click" TabIndex="-1" Enabled="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCashManagementGroupDescription" runat="server" SkinID="Logistic_Text_ReadOnly"  Visible="false"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCashManagementGroupID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblReleaseGroup" runat="server" Text="Release group"  Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtReleaseGroup" runat="server"  Visible="false"
                                OnTextChanged="txtReleaseGroup_TextChanged" AutoPostBack="true" TabIndex="6"
                                AutoCompleteType="Disabled" Enabled="false">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSearchReleaseGroup" runat="server" ImageUrl="../Image/Component_Search.png"  Visible="false"
                                OnClick="imgbtnSearchReleaseGroup_Click" TabIndex="-1" Enabled="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtReleaseGroupDescription" runat="server" SkinID="Logistic_Text_ReadOnly"  Visible="false"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfReleaseGroupID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%-----------------------------Dunning Data -----------------------------%>
    <div class="Control_Holder_Head" runat="server" visible="false">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Dunning Data" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlDunningData" runat="server">
                <table class="PanelTable">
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
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblDunningProcedure" runat="server" Text="Dunning procedure"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtDunningProcedure" runat="server"
                                OnTextChanged="txtDunningProcedure_TextChanged" AutoPostBack="true" TabIndex="7"
                                AutoCompleteType="Disabled" Enabled="false">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDunningProcedure" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDunningProcedure_Click" TabIndex="-1" Enabled="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDunningDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDunningID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lstLastDunnedCap" runat="server" Text="Last dunned"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtLastDunned" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDunningLevelCap" runat="server" Text="Dunning level"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDunningLevel" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblAccountStatement" runat="server" Text="Account statement"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtAccountStatement" runat="server" SkinID="Logistic_Tiny_TextBox"
                                EnabledStyle-HorizontalAlign="Right" TabIndex="8" MinValue="0" MaxValue="32767">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                            <telerik:RadComboBox ID="cmbDuration" runat="server" SkinID="Logistic_Combo_Mid"
                                TabIndex="9">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%---------------------new added payment control payment control information------------------------------%>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Payment Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlPaymentInformation" runat="server">
                <table class="PanelTable">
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
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblToleranceGroup" runat="server" Text="Payment tolerance grp."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtToleranceGroup" runat="server"
                                OnTextChanged="txtToleranceGroup_TextChanged" AutoPostBack="true" TabIndex="10"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnToleranceGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnToleranceGroup_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtToleranceGroupDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfToleranceGroupID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkIndividualPayment" runat="server" Text="Individual payment"
                                TabIndex="11" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkBlockPayment" runat="server" Text="Block payment" AutoPostBack="true"
                                OnCheckedChanged="chkBlockPayment_CheckedChanged" TabIndex="12" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblLatePaymentBlockReason" runat="server" Text="Payment block reason"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPaymentBlockReasonCode" runat="server"
                                OnTextChanged="txtPaymentBlockReason_TextChanged" AutoPostBack="true" TabIndex="13"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnBlockReason" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnBlockReason_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtLatePaymentBlockReason" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfLatePaymentBlockReason" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%--
        --------------%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <%--<td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="19"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord1" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="20">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="21"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        TabIndex="22" CommandName="GoToRecord"></asp:LinkButton>
                </asp:Panel>
            </td>--%>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        SkinID="Logistic_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                        CommandName="Save_Granted" TabIndex="14" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" SkinID="Logistic_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                        TabIndex="16" />
                    <%--<asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="Logistic_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete_Granted"
                        TabIndex="17" />--%>
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="Logistic_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="18" />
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
                        <asp:ValidationSummary ID="vSummary" runat="server" SkinID="MetaCube_vSummary" ValidationGroup="SavingValidation" />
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
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCompany" runat="server" ControlToValidate="txtCompany"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <%--<asp:RequiredFieldValidator ID="rqfvReconciliationAccount" runat="server" ControlToValidate="txtReconciliationAccount"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        <asp:RequiredFieldValidator ID="rqfvAccountStatementFrequency" runat="server" ControlToValidate="txtAccountStatement"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvAccountStatementDuration" runat="server" ControlToValidate="cmbDuration"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvPaymentBlockReason" runat="server" ControlToValidate="txtPaymentBlockReasonCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
</body>
</html>
