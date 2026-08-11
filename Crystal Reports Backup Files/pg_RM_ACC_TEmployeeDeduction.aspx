<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_RM_ACC_TEmployeeDeduction.aspx.cs"
    Inherits="DentaSoft.Account.pg_RM_ACC_TEmployeeDeduction" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
    <form id="frmTEmployeeDeduction" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeDeductionNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEmployeeDeductionNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblEmployeeDeductionNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblEmployeeDeductionNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblEmployeeDeductionNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblBankCash" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDeductionAmount">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDeductionAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOpeningAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtInstallmentAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNetReceipt" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtNumberOfInstallment">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtNumberOfInstallment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtInstallmentAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReceiptRoute">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbReceiptRoute" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCash" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbReceiptMode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReceiptMode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbReceiptMode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBankCashCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCash" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBankCashCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCash" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEmployeeDeductionAccountDefinationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccountDefinationCode"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccountDefination" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeDeductionAccountDefinationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningAccountDefinationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnEmployeeEarningNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblEmployeeEarningNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeDeductionAccountDefinationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccountDefinationCode"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccountDefination" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeDeductionAccountDefinationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningAccountDefinationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnEmployeeEarningNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblEmployeeEarningNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEmployeeEarningNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEarningAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEarningBalanceAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeEarningNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEarningAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEarningBalanceAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProcessedReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReversalNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceiptInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReverseInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE DEDUCTION" CssClass="Screen_HeaderInformation"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlEmployeeDeductionInformation" runat="server">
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
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                OnTextChanged="txtOrganizationUnitCode_TextChanged" AutoPostBack="true" TabIndex="1"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingSystem" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingSystem" runat="server" SkinID="HR_Combo" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged"
                                HighlightTemplatedItems="true" AutoPostBack="true" TabIndex="2">
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                    Visible="false"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingSystem" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfNumberingTypeID" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEmployeeDeductionNumber" runat="server" Text="Invoice no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtEmployeeDeductionNumber" runat="server" SkinID="HR_Text_Mid"
                                TabIndex="3">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeDeductionNumber" runat="server"
                                OnClick="imgbtnEmployeeDeductionNumber_Click" ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td>
                            <asp:Label ID="lblDeductionDate" runat="server" Text="Invoice date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td class="calendar">
<%--                            <asp:TextBox ID="txtDeductionDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                TabIndex="4" />
                            <asp:Calendar ID="calDeductionDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                OnSelectionChanged="calDeductionDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceDeductionDate" runat="server" TargetControlID="txtDeductionDate"
                                PopupControlID="calDeductionDate" BehaviorID="DeductionDate" />--%>
                               <telerik:RadDatePicker SkinID="HR_DTP" ID="DtpDeductionDate" runat="server" TabIndex="4">
                                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="HR_Combo" TabIndex="5"
                                OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" AutoPostBack="true">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="HR_Text_Mid"
                                TabIndex="6">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td class="calendar">
                           <%-- <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                TabIndex="7" />
                            <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                PopupControlID="calEntryDate" BehaviorID="EntryDate" />--%>
                            <telerik:RadDatePicker SkinID="HR_DTP" ID="DtpEntryDate" runat="server" TabIndex="7">
                                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="HR_Text_Remark_SingleLine"
                                Width="92.5%" TabIndex="8">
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
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Receipt Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReceiptInformation" runat="server">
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
                            <asp:Label ID="lblEmployeeCode" runat="server" Text="Employee" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtEmployeeCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtEmployeeCode_TextChanged" AutoCompleteType="Disabled" TabIndex="9">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnEmployeeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnEmployeeCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblEmployeeDeductionAccountDefinationCode" runat="server" Text="Employee deduction a/c"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtEmployeeDeductionAccountDefinationCode" runat="server"
                                SkinID="HR_Text_Mid" AutoPostBack="true" OnTextChanged="txtEmployeeDeductionAccountDefinationCode_TextChanged"
                                AutoCompleteType="Disabled" TabIndex="10">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnEmployeeDeductionAccountDefinationCode" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnEmployeeDeductionAccountDefinationCode_Click"
                                TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployeeDeductionAccountDefination" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEmployeeDeductionAccountDefinationID" runat="server" />
                            <asp:HiddenField ID="hdfEmployeeEarningAccountDefinationID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEmployeeEarningNumber" runat="server" Text="Employee earning no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtEmployeeEarningNumber" runat="server" SkinID="HR_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtEmployeeEarning_TextChanged" TabIndex="11">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeEarningNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnEmployeeEarning_Click" />
                        </td>
                        <td>
                            <asp:Label ID="lblEmployeeEarningDate" runat="server" Text="Employee earning date"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtEmployeeEarningDate" runat="server" SkinID="HR_TextBox_For_Date"
                                ReadOnly="true" TabIndex="-1" />
                            <asp:HiddenField ID="hdfEmployeeEarningID" runat="server" />
                            <asp:HiddenField ID="hdfEmployeeEarningReferenceID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblEarningAmount" runat="server" Text="Earning amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtEarningAmount" runat="server" SkinID="HR_Text_ReadOnly_Without_Width"
                                Width="80%" EnabledStyle-HorizontalAlign="Right" MinValue="0" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEarningBalanceAmount" runat="server" Text="Earning bal. amt."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtEarningBalanceAmount" runat="server" SkinID="HR_Text_ReadOnly_Without_Width"
                                Width="80%" EnabledStyle-HorizontalAlign="Right" MinValue="0" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDeductionAmount" runat="server" Text="Deduction amount" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDeductionAmount" runat="server" SkinID="HR_Text_Mid" OnTextChanged="txtDeductionAmount_TextChanged"
                                EnabledStyle-HorizontalAlign="Right" MinValue="0" TabIndex="13" AutoPostBack="true">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOpeningAmount" runat="server" Text="Opening (bal)amount" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOpeningAmount" runat="server" SkinID="HR_Text_Mid" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0" TabIndex="15">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblNumberOfInstallments" runat="server" Text="No. of installment"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNumberOfInstallments" runat="server" SkinID="HR_Text_For_Byte"
                                OnTextChanged="txtNumberOfInstallments_TextChanged" EnabledStyle-HorizontalAlign="Right"
                                TabIndex="14" AutoPostBack="true" MaxValue="255" DataType="System.Byte">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblInstallmentAmount" runat="server" Text="Installment amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtInstallmentAmount" runat="server" SkinID="HR_Text_ReadOnly_Without_Width"
                                Width="80%" EnabledStyle-HorizontalAlign="Right" MinValue="0" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblBalanceAmount" runat="server" Text="Balance amount" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBalanceAmount" runat="server" SkinID="HR_Text_ReadOnly_Without_Width"
                                Visible="false" TabIndex="-1" Width="80%" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReceiptRoute" runat="server" Text="Receipt route" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbReceiptRoute" runat="server" SkinID="HR_Combo" AutoPostBack="True"
                                OnSelectedIndexChanged="cmbReceiptRoute_SelectedIndexChanged" TabIndex="15">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblBankCash" runat="server" Text="Bank / Cash "></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBankCashCode" runat="server" SkinID="HR_Text_Mid" OnTextChanged="txtBankCashCode_TextChanged"
                                AutoCompleteType="Disabled" AutoPostBack="True" TabIndex="16">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnBankCashCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnBankCashCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBankCash" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfBankID" runat="server" />
                            <asp:HiddenField ID="hdfCashID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblBankDate" runat="server" Text="Bank date"></asp:Label>
                        </td>
                        <%--<td>
                            <asp:TextBox ID="txtBankDate" runat="server" SkinID="HR_TextBox_For_Date" ReadOnly="true"
                                TabIndex="-1" />
                        </td>--%>
                        <td>
                                <telerik:RadDatePicker ID="txtBankDate" Enabled="false" runat="server" SkinID="Finance_DTP" TabIndex="-1">
                                </telerik:RadDatePicker>
                            </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPayMode" runat="server" Text="Receipt mode" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbReceiptMode" runat="server" SkinID="HR_Combo" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbReceiptMode_SelectedIndexChanged" TabIndex="17">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblReceiptDueDate" runat="server" Text="Receipt due date"></asp:Label>
                        </td>
                        <td class="calendar">
<%--                            <asp:TextBox ID="txtReceiptDueDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                TabIndex="18" />
                            <asp:Calendar ID="calReceiptDueDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                OnSelectionChanged="calReceiptDueDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceReceiptDueDate" runat="server" TargetControlID="txtReceiptDueDate"
                                PopupControlID="calReceiptDueDate" BehaviorID="ReceiptDueDate" />--%>
                            <telerik:RadDatePicker SkinID="HR_DTP" ID="DTPReceiptDueDate" runat="server" TabIndex="18">
                                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblInstrumentNumber" runat="server" Text="Instrument number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtInstrumentNumber" runat="server" SkinID="HR_Text_Mid"
                                TabIndex="19" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblInstrumentDate" runat="server" Text="Instrument date"></asp:Label>
                        </td>
                        <td class="calendar">
<%--                            <asp:TextBox ID="txtInstrumentDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                TabIndex="20" />
                            <asp:Calendar ID="calInstrumentDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                OnSelectionChanged="calInstrumentDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceInstrumentDate" runat="server" TargetControlID="txtInstrumentDate"
                                PopupControlID="calInstrumentDate" BehaviorID="InstrumentDate" />--%>
                            <telerik:RadDatePicker SkinID="HR_DTP" ID="DTPInstrumentDate" runat="server" TabIndex="20">
                                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblNetReceipt" runat="server" Text="Net receipt"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNetReceipt" runat="server" SkinID="HR_Text_ReadOnly_Without_Width"
                                EnabledStyle-HorizontalAlign="Right" Width="80%" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblBankCharges" runat="server" Text="Bank charges" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBankCharges" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtBankCharges_TextChanged" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                                AutoCompleteType="Disabled" TabIndex="21" Visible="false">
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
                <asp:Label ID="lblSectionHeader4" runat="server" Text="Reversal Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReverseInformation" runat="server">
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
                            <asp:Label ID="lblReversal" runat="server" Text="Reversal number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReversalNumber" runat="server" SkinID="HR_Text_Mid" OnTextChanged="txtReversalNumber_TextChanged"
                                AutoCompleteType="Disabled" AutoPostBack="True" TabIndex="22">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnReversalNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnReversalNumber_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfReversalID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                        </td>
                        <td class="calendar">
<%--                            <asp:TextBox ID="txtReversalDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                TabIndex="23" />
                            <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                PopupControlID="calReversalDate" BehaviorID="ReversalDate" />--%>
                            <telerik:RadDatePicker SkinID="HR_DTP" ID="DTPReversalDate" runat="server" TabIndex="23">
                                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="HR_Text_Remark_SingleLine"
                                AutoCompleteType="Disabled" Width="95.5%" TabIndex="24">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head" visible="false">
        <h3>
            <a>
                <asp:Label ID="lblSectionHeader5" runat="server" Text="Processed Reversal Information"
                    Visible="false"></asp:Label></a></h3>
        <div class="Control_Holder" visible="false">
            <asp:Panel ID="pnlProcessedReverseInformation" runat="server" Visible="false">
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
                            <asp:Label ID="lblProcessedReversal" runat="server" Text="Processed reversal number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtProcessedReversalNumber" runat="server" SkinID="HR_Text_Mid"
                                OnTextChanged="txtProcessedReversalNumber_TextChanged" AutoCompleteType="Disabled"
                                AutoPostBack="True" TabIndex="24">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnProcessedReversal" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnProcessedReversal_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfProcessedReversalID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblProcessedReversalDate" runat="server" Text="Processed reversal date"></asp:Label>
                        </td>
                        <td class="calendar">
                           <%-- <asp:TextBox ID="txtProcessedReversalDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                TabIndex="25" />
                            <asp:Calendar ID="calProcessedReversalDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                OnSelectionChanged="calProcessedReversalDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceProcessedReversalDate" runat="server" TargetControlID="txtProcessedReversalDate"
                                PopupControlID="calProcessedReversalDate" BehaviorID="ProcessedReversalDate" />--%>
                            <telerik:RadDatePicker SkinID="HR_DTP" ID="DtpProcessedReversalDate" runat="server" TabIndex="25">
                                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblProcessedReversalRemark" runat="server" Text="Processed reversal remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtProcessedReversalRemark" runat="server" SkinID="HR_Text_Remark_SingleLine"
                                AutoCompleteType="Disabled" Width="92.5%" TabIndex="26">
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
                <asp:Label ID="Label2" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlAdditionalInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 20%">
                            <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                TabIndex="25" CssClass="Operation_Button"></asp:LinkButton>
                        </td>
                        <td style="width: 20%">
                            <asp:LinkButton ID="lnkbtnCostCenterDetail" runat="server" Text="Define Cost Center"
                                TabIndex="26" CssClass="Operation_Button" OnClick="lnkbtnCostCenterDetail_Click"></asp:LinkButton>
                        </td>
                        <td style="width: 20%">
                        </td>
                        <td style="width: 20%">
                        </td>
                        <td style="width: 20%">
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                        OnClick="lnkbtnPrevious_Click" CommandName="Previous" TabIndex="34"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="35">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                        OnClick="lnkbtnNext_Click" CommandName="Next" TabIndex="36"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                        OnClick="lnkbtnGo_Click" CommandName="GoToRecord" TabIndex="37"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" SkinID="HR_Operation_Button" OnClick="btnPrint_Click" CommandName="Print"
                        TabIndex="27" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        OnClick="btnSave_Click" SkinID="HR_Operation_Button" ValidationGroup="SavingValidation"
                        CommandName="Save" TabIndex="28" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        OnClick="btnSearch_Click" Width="50px" SkinID="HR_Operation_Button" CommandName="Search"
                        TabIndex="29" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" SkinID="HR_Operation_Button" CommandName="Clear"
                        TabIndex="30" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        OnClick="btnRefresh_Click" Width="55px" SkinID="HR_Operation_Button" CommandName="Refresh"
                        TabIndex="31" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        OnClick="btnSaveAndAuthorize_Click" Width="87px" SkinID="HR_Operation_Button"
                        CommandName="SaveAndAuthorize" ValidationGroup="SavingValidation" TabIndex="32" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        OnClick="btnLanguage_Click" Width="60px" CommandName="Language" TabIndex="33" />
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
            <tr>
                <td align="right">
                    <asp:Label ID="lblAuthorizedByCap" runat="server" Text="Authorized by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblAuthorizedBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblAuthorizationDateCap" runat="server" Text="Authorization date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblAuthorizationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblReversedByCap" runat="server" Text="Reversed by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblReversedBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblReversedDateCap" runat="server" Text="Reversal date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblReversedDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblProcessedReversedByCap" runat="server" Text="Process reversed by : "
                        Visible="false"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblProcessedReversedBy" runat="server" Visible="false"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblProcessedReversedDateCap" runat="server" Text="Process reversal dt. : "
                        Visible="false"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblProcessedReversedDate" runat="server" Visible="false"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNumberingSystem" runat="server" ControlToValidate="cmbNumberingSystem"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEmployeeDeductionNumber" runat="server" ControlToValidate="txtEmployeeDeductionNumber"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDeductionDate" runat="server" ControlToValidate="dtpDeductionDate"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeCode"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEmployeeDeductionAccountDefinationCode" runat="server"
            ControlToValidate="txtEmployeeDeductionAccountDefinationCode" Display="None"
            ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEmployeeEarningNumber" runat="server" ControlToValidate="txtEmployeeEarningNumber"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReceiptAmount" runat="server" ControlToValidate="txtDeductionAmount"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOpeningAmount" runat="server" ControlToValidate="txtOpeningAmount"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNumberOfInstallments" runat="server" ControlToValidate="txtNumberOfInstallments"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReceiptRoute" runat="server" ControlToValidate="cmbReceiptRoute"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvBankCash" runat="server" ControlToValidate="txtBankCashCode"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReceiptMode" runat="server" ControlToValidate="cmbReceiptMode"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvInstrumentNumber" runat="server" ControlToValidate="txtInstrumentNumber"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvInstrumentDate" runat="server" ControlToValidate="dtpInstrumentDate"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReversalDate" runat="server" ControlToValidate="dtpReversalDate"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvProcessReversalDate" runat="server" ControlToValidate="dtpProcessedReversalDate"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
